namespace MVC.ViewModel.Sessions
{
    public class SessionViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; } = default!;
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string TrainerName { get; set; } = default!;
        public TimeSpan Duration => EndDate - StartDate;
        public string Status => StartDate > DateTime.Now ? "Upcoming"
                              : EndDate > DateTime.Now ? "Ongoing"
                              : "Completed";
        public string TimeRangeDisplay => $"{StartDate:hh:mm tt} - {EndDate:hh:mm tt}";
    }
}
