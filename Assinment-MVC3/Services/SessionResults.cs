namespace Assinment_MVC3.Services
{
    public sealed class SessionCommandResult
    {
        public bool NotFound { get; init; }

        public string? Error { get; init; }

        public string? Success { get; init; }

        public static SessionCommandResult Missing() => new() { NotFound = true };

        public static SessionCommandResult Fail(string error) => new() { Error = error };

        public static SessionCommandResult Ok(string success) => new() { Success = success };
    }
}
