namespace Assinment_MVC3.Services
{
    public sealed class MemberCommandResult
    {
        public bool NotFound { get; init; }

        public string? Error { get; init; }

        public string? Success { get; init; }

        public static MemberCommandResult Missing() => new() { NotFound = true };

        public static MemberCommandResult Fail(string error) => new() { Error = error };

        public static MemberCommandResult Ok(string success) => new() { Success = success };
    }
}
