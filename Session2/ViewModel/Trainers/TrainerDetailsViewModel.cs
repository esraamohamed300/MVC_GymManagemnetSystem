namespace MVC.ViewModel.Trainers
{
    public class TrainerDetailsViewModel: TrainerViewModel
    {

        public string Gender { get; set; } = default!;
        public string DateOfBirth { get; set; } = default!;
        public DateTime HireDate { get; set; }

    }
}
