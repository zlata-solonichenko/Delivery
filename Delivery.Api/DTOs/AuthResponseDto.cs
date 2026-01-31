namespace Delivery.Domain.DTOs
{
    /// <summary>
    /// Сущность ответа аутентификации (проверка подлинности) пользователя
    /// </summary>
    public class AuthResponseDto
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
    }
}

