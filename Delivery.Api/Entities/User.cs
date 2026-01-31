namespace Delivery.Api.Entities;

/// <summary>
/// Сущность пользователя
/// </summary>
public class User
{
    /// <summary>
    /// Айди
    /// </summary>
    public Guid Id { get; set; }
    
    /// <summary>
    /// Наименование
    /// </summary>
    public string Username { get; set; }
    
    /// <summary>
    /// Почта
    /// </summary>
    public string Email { get; set; }
    
    /// <summary>
    /// Пароль
    /// </summary>
    public string Password { get; set; }
}

/// Роль
public enum Role
{
    Admin,
    User
}