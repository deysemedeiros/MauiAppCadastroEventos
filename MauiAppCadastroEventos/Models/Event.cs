namespace MauiAppCadastroEventos.Models
{
    public class Event
    {
        public string Name { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Participants { get; set; }
        public string Location { get; set; }
        public decimal CostPerParticipant { get; set; }

        public decimal TotalCost => Participants * CostPerParticipant;
    }
}
