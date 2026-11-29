using System.ComponentModel.DataAnnotations;

namespace MusicJam.Studio.Requests.Auth;

public class RegisterRequest
{
    public string Username { get; set; }

    [Required]
    public string Email { get; set; }

    [Required]
    public string Password { get; set; }

    /// <summary>
    /// Пользователь согласен с политикой обработки персональных данных (самостоятельно поставил галочку)
    /// </summary>
    public bool IsPrivacyPolicyAccepted { get; set; }
}
