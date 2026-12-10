namespace Assinment_MVC3.Models
{
    public class DashboardViewModel
    {
        public int TotalMembers { get; set; }

        public int ActiveMembers { get; set; }

        public int Trainers { get; set; }

        public int UpcomingSessions { get; set; }

        public int OngoingSessions { get; set; }

        public int CompletedSessions { get; set; }

        public int ActivePlans { get; set; }

        public int SessionTotal => UpcomingSessions + OngoingSessions + CompletedSessions;

        public int CoveragePercent => TotalMembers == 0
            ? 0
            : (int)Math.Round(ActiveMembers * 100.0 / TotalMembers);

        public int UpcomingShare => Share(UpcomingSessions);

        public int OngoingShare => Share(OngoingSessions);

        public int CompletedShare => SessionTotal == 0 ? 0 : Math.Max(0, 100 - UpcomingShare - OngoingShare);

        private int Share(int count)
        {
            return SessionTotal == 0 ? 0 : (int)Math.Round(count * 100.0 / SessionTotal);
        }
    }
}
