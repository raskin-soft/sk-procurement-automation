namespace sk_procurement_automation.Models
{
    public class PlannerResult
    {
        public string Item { get; set; } = string.Empty;

        // Vendor proposals: key = vendor name, value = proposal text
        public Dictionary<string, string> Proposals { get; set; } = new();

        // Semantic scoring summary (raw output from ScoreVendors)
        public string ScoringSummary { get; set; } = string.Empty;

        // Best vendor selected from scoring
        public string SelectedVendor { get; set; } = string.Empty;

        // Email body generated to notify stakeholders
        public string EmailBody { get; set; } = string.Empty;

        public string RFQDocument { get; set; } = string.Empty;

        public string WinningCriteria { get; set; } = string.Empty;
    }
}
