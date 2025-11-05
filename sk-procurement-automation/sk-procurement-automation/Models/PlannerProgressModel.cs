namespace sk_procurement_automation.Models
{
    public class PlannerProgressModel
    {
        public string Status { get; set; } = "Starting...";
        public int Step { get; set; } = 0;
        public PlannerResult? Result { get; set; }
    }
}
