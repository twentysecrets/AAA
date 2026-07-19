using System;
using System.Collections.Generic;
using System.Linq;

namespace MY_APP
{
    // Классы для хранения данных
    public class Event
    {
        public string Title { get; set; }
        public string Location { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public string Description { get; set; }
    }

    public class Participant
    {
        public string FullName { get; set; }
        public string Email { get; set; }
    }

    class Program
    {
        // Хранилище данных в памяти (эмуляция БД)
        static List<Event> events = new List<Event>();
        static List<Participant> participants = new List<Participant>();
        static List<Tuple<Event, Participant>> registrations = new List<Tuple<Event, Participant>>();

        static void Main(string[] args)
        {
            
            SeedData();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== MY_APP Console Manager ===");
                Console.WriteLine("1. Создать новое событие");
                Console.WriteLine("2. Добавить пользователя");
                Console.WriteLine("3. Записать пользователя на событие");
                Console.WriteLine("4. Показать ближайшие события (след. 24 часа)");
                Console.WriteLine("5. Список участников события");
                Console.WriteLine("6. Сохранить изменения и выйти");
                Console.Write("Ваш выбор: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": CreateEvent(); break;
                    case "2": CreateParticipant(); break;
                    case "3": RegisterUserToEvent(); break;
                    case "4": ShowUpcomingEvents(); break;
                    case "5": ShowEventAttendees(); break;
                    case "6": 
                        Console.WriteLine("Данные сохранены. До свидания!");
                        return;
                    default: 
                        Console.WriteLine("Неверный пункт. Нажмите Enter...");
                        Console.ReadLine();
                        break;
                }
            }
        }

        
        static void SeedData()
        {
            // Даты указаны на текущий 2026 год (июль)
            events.Add(new Event { Title = "Научная конференция", Location = "Конгресс-холл", Start = new DateTime(2026, 07, 10, 10, 00, 0), End = new DateTime(2026, 07, 10, 18, 00, 0), Description = "Обсуждение новых технологий" });
            events.Add(new Event { Title = "Семинар по менеджменту", Location = "Офис 512", Start = new DateTime(2026, 07, 09, 15, 30, 0), End = new DateTime(2026, 07, 09, 18, 00, 0), Description = "Тайм-менеджмент" });
            events.Add(new Event { Title = "Презентация проекта", Location = "Москва, ул. Пушкина, д. 1", Start = new DateTime(2026, 07, 11, 14, 00, 0), End = new DateTime(2026, 07, 11, 16, 00, 0), Description = "Защита дипломных работ" });

            participants.Add(new Participant { FullName = "Сергей Петров", Email = "sergey.p@mail.com" });
            participants.Add(new Participant { FullName = "Мария Иванова", Email = "m.ivanova@yandex.ru" });
            participants.Add(new Participant { FullName = "Иван Сидоров", Email = "sidorov.ivan@work.com" });

            // Связка 
            registrations.Add(new Tuple<Event, Participant>(events[2], participants[0]));
        }

        static void CreateEvent()
        {
            Console.Write("Название события: ");
            string title = Console.ReadLine();
            Console.Write("Место проведения: ");
            string loc = Console.ReadLine();
            Console.Write("Начало (гггг-ММ-дд ЧЧ:мм): ");
            DateTime start = DateTime.Parse(Console.ReadLine());
            Console.Write("Конец (гггг-ММ-дд ЧЧ:мм): ");
            DateTime end = DateTime.Parse(Console.ReadLine());
            Console.Write("Краткое описание: ");
            string desc = Console.ReadLine();

            events.Add(new Event { Title = title, Location = loc, Start = start, End = end, Description = desc });
            Console.WriteLine("Мероприятие добавлено в систему.");
            Console.ReadLine();
        }

        static void CreateParticipant()
        {
            Console.Write("Введите ФИО: ");
            string name = Console.ReadLine();
            Console.Write("Введите Email: ");
            string email = Console.ReadLine();

            participants.Add(new Participant { FullName = name, Email = email });
            Console.WriteLine("Пользователь зарегистрирован.");
            Console.ReadLine();
        }

        static void RegisterUserToEvent()
        {
            if (events.Count == 0 || participants.Count == 0) { Console.WriteLine("Нет доступных событий или пользователей."); Console.ReadLine(); return; }

            Console.WriteLine("\nВыберите событие из списка:");
            for (int i = 0; i < events.Count; i++)
                Console.WriteLine($"{i + 1}. {events[i].Title} | {events[i].Start:dd.MM.yyyy HH:mm}-{events[i].End:HH:mm} | {events[i].Location}");
            
            Console.Write("Номер: ");
            int eIdx = int.Parse(Console.ReadLine()) - 1;

            Console.WriteLine("\nВыберите пользователя:");
            for (int i = 0; i < participants.Count; i++)
                Console.WriteLine($"{i + 1}. {participants[i].FullName} <{participants[i].Email}>");
            
            Console.Write("Номер: ");
            int pIdx = int.Parse(Console.ReadLine()) - 1;

            registrations.Add(new Tuple<Event, Participant>(events[eIdx], participants[pIdx]));
            Console.WriteLine("Регистрация успешно завершена!");
            Console.ReadLine();
        }

        static void ShowUpcomingEvents()
        {
            var upcoming = events.Where(e => e.Start > DateTime.Now && e.Start <= DateTime.Now.AddHours(24)).ToList();
            Console.WriteLine("\nСобытия в ближайшие 24 часа:");
            if (upcoming.Count == 0) Console.WriteLine("Ничего не запланировано.");
            else
            {
                foreach (var e in upcoming)
                    Console.WriteLine($"- {e.Title} в {e.Start:HH:mm} ({e.Location})");
            }
            Console.ReadLine();
        }

        static void ShowEventAttendees()
        {
            Console.WriteLine("\nВыберите событие:");
            for (int i = 0; i < events.Count; i++)
                Console.WriteLine($"{i + 1}. {events[i].Title}");

            Console.Write("Номер: ");
            int idx = int.Parse(Console.ReadLine()) - 1;
            var ev = events[idx];

            Console.WriteLine($"\nСписок участников на '{ev.Title}':");
            var regs = registrations.Where(r => r.Item1 == ev).ToList();
            if (regs.Count == 0) Console.WriteLine("Нет записанных людей.");
            else
            {
                foreach (var r in regs)
                    Console.WriteLine($"- {r.Item2.FullName} ({r.Item2.Email})");
            }
            Console.ReadLine();
        }
    }
}
