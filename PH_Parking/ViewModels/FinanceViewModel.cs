namespace PH_Parking.ViewModels
{
    public class FinanceViewModel
    {
        public string Email { get; set; }
        public string Name { get; set; }
        public string CarNumber { get; set; }
        public string Slot { get; set; }
        public string Phone { get; set; }

        public int SlotId { get; set; }
        public string ApplicationUserId { get; set; }

        public bool check { get; set; }
    }
}
