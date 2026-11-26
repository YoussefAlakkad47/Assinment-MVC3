using Assinment_MVC3.Models;

namespace Assinment_MVC3.Services
{
    public sealed class PlanEditResult
    {
        public bool NotFound { get; init; }

        public string? Error { get; init; }

        public UpdatePlanViewModel? Model { get; init; }

        public static PlanEditResult Missing() => new() { NotFound = true };

        public static PlanEditResult Fail(string error) => new() { Error = error };

        public static PlanEditResult Ok(UpdatePlanViewModel model) => new() { Model = model };
    }

    public sealed class PlanCommandResult
    {
        public bool NotFound { get; init; }

        public string? Error { get; init; }

        public string? Success { get; init; }

        public static PlanCommandResult Missing() => new() { NotFound = true };

        public static PlanCommandResult Fail(string error) => new() { Error = error };

        public static PlanCommandResult Ok(string success) => new() { Success = success };
    }
}
