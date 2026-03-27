namespace back_end.Services
{
    public static class PasswordHasher
    {
        // Хэширование пароля с помощью BCrypt
        public static string HashPassword(string password)
        {
            // Генерируем соль (salt) и хэшируем пароль
            // Work factor = 12 - хороший баланс безопасности и производительности
            return BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);
        }

        // Проверка пароля
        public static bool VerifyPassword(string password, string hash)
        {
            // BCrypt сам извлекает соль из хэша и проверяет
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
    }
}