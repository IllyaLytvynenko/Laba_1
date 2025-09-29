using Laba_1.Service;

namespace Laba_1.Model
{
    internal static class Program
    {
        /// <summary>
        /// Единственная точка входа для WinForms-приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new LoginForm());
        }

        /// <summary>
        /// Демонстрационный запуск (можно вызвать из тестов или отдельного режима).
        /// </summary>
        static void RunDemo()
        {
            // Создание преподавателя
            var teacher = new Teacher(1, "Іван Петрович", "Математика","ivanpetrovich82@gmail.com", "petrovich82","ivanpetrovich","0987289677");

            // Создание предмета
            var algebra = new Subject(101, "Алгебра", teacher);

            // Создание курса
            var mathCourse = new Course(1, "Курс математики", "Базові знання з алгебри та геометрії")
            {
                Subjects = { algebra }
            };

            // Создание классной комнаты
            var room101 = new Classroom(101, 30);

            // Создание расписания и добавление пары
            var schedule = new Schedule();
            schedule.AddEntry(algebra, room101, DateTime.Now.AddHours(2));

            // Сохранение курса в репозитории
            var courseRepo = new CourseRepository();
            courseRepo.AddCourse(mathCourse);

            // Вывод всех курсов
            Console.WriteLine("📚 Доступні курси:");
            foreach (var course in courseRepo.GetAllCourses())
            {
                Console.WriteLine($"ID: {course.Id} | Назва: {course.Title} | Опис: {course.Description}");
            }

            Console.WriteLine("\n🗓️ Розклад занять:");
            var scheduleService = new ScheduleSC(schedule);
            scheduleService.PrintSchedule();

            // Создание оценки
            var grade = new Grade(12, "Відмінно!");
            Console.WriteLine($"\n✅ Оцінка: {grade.Value}, Коментар: {grade.Comment}, Дата: {grade.Date}");
        }
    }
}