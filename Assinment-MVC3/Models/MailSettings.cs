namespace Assinment_MVC3.Models
{
    public class MailSettings
    {
        public string Email { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string Host { get; set; } = "smtp.gmail.com";

        public int Port { get; set; } = 587;
    }
}
