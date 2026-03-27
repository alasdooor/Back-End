using back_end.Domain;

namespace back_end.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            context.Database.EnsureCreated();

            // Проверяем, есть ли уже пользователи
            if (context.Users.Any())
            {
                return; // База данных уже инициализирована
            }

            // Добавляем тестовых пользователей
            var users = new User[]
            {
                new User { Username = "john_doe", Email = "john@example.com", CreatedAt = DateTime.UtcNow, IsActive = true },
                new User { Username = "jane_doe", Email = "jane@example.com", CreatedAt = DateTime.UtcNow, IsActive = true }
            };

            foreach (var user in users)
            {
                context.Users.Add(user);
            }
            context.SaveChanges();
        }
    }
}