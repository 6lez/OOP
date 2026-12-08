using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using LapDistance.Data;
using LapDistance.Services;
using LapDistance.Services.Readers;

namespace LapDistance
{
    internal static class Program
    {
        /// <summary>Точка входа приложения.</summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Файл базы данных лежит рядом с exe-файлом программы (bin\Debug\net8.0-windows\workouts.db)
            string dbPath = Path.Combine(AppContext.BaseDirectory, "workouts.db");

            // ---------- Регистрация зависимостей (Dependency Injection) ----------
            var services = new ServiceCollection();

            // 1. DbContext (Entity Framework Core + SQLite)
            services.AddDbContext<WorkoutContext>(options =>
                options.UseSqlite($"Data Source={dbPath}"));

            // 2. Обобщённый сервис: одна регистрация открытого типа Service<> позволяет
            //    получать из контейнера Service<Workout>, Service<Lap> и любой другой Service<T>
            services.AddTransient(typeof(Service<>));

            // 3. Фабрика читателей файлов (ПР5): форма получает её через конструктор
            //    и не зависит от конкретных классов JsonReader / FitReader
            services.AddSingleton<WorkoutReaderFactory>();

            // 4. Форма, использующая сервисы (получает Service<Workout>, Service<Lap>
            //    и WorkoutReaderFactory через конструктор)
            services.AddTransient<MainForm>();

            using ServiceProvider serviceProvider = services.BuildServiceProvider();

            // Создаём базу данных и таблицы при первом запуске
            try
            {
                serviceProvider.GetRequiredService<WorkoutContext>().Database.EnsureCreated();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось создать или открыть базу данных:\n" + ex.Message,
                    "Ошибка базы данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Экземпляр формы создаёт контейнер DI, подставляя все зависимости
            MainForm form = serviceProvider.GetRequiredService<MainForm>();
            Application.Run(form);
        }
    }
}
