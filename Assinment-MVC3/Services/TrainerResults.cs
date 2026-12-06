namespace Assinment_MVC3.Services
{
    public sealed class TrainerCommandResult
    {
        public bool NotFound { get; init; }

        public string? Error { get; init; }

        public string? Success { get; init; }

        public static TrainerCommandResult Missing() => new() { NotFound = true };

        public static TrainerCommandResult Fail(string error) => new() { Error = error };

        public static TrainerCommandResult Ok(string success) => new() { Success = success };
    }
}
