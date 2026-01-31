namespace Delivery.Domain.DTOs
{
    /// <summary>
    /// Сущность запроса авторизации пользователя
    /// </summary>
    public class LoginRequestDto
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}

