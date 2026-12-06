namespace Assinment_MVC3.Services
{
    public sealed class MembershipCommandResult
    {
        public bool NotFound { get; init; }

        public string? Error { get; init; }

        public string? Success { get; init; }

        public static MembershipCommandResult Missing() => new() { NotFound = true };

        public static MembershipCommandResult Fail(string error) => new() { Error = error };

        public static MembershipCommandResult Ok(string success) => new() { Success = success };
    }
}
