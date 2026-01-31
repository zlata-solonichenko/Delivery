namespace Delivery.Domain.DTOs
{
    /// <summary>
    /// Сущность запроса регистрации нового пользователя
    /// </summary>
    public class RegisterRequestDto
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
}