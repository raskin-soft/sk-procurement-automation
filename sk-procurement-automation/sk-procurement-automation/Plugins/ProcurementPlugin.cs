using Microsoft.SemanticKernel;
using System.Text;

namespace sk_procurement_automation.Plugins
{
    public class ProcurementPlugin
    {
        [KernelFunction]
        public string GenerateRFQ(string input)
        {
            var items = new List<string>
                        {
                            "500 solar panels (400W each) for rooftop installation",
                            "1000 meters of armored fiber optic cable for campus networking",
                            "25 industrial-grade air purifiers for warehouse deployment",
                            "50 biometric access control units with facial recognition",
                            "200 smart LED streetlights with motion sensors",
                            "10 high-capacity diesel generators (100 kVA) for backup power",
                            "300 ergonomic office chairs with lumbar support",
                            "5 enterprise-grade firewalls with VPN and intrusion detection",
                            "1000 liters of eco-friendly industrial cleaning solution",
                            "20 rugged tablets for field inspection teams"
                        };

            var rfqBuilder = new StringBuilder();
            rfqBuilder.AppendLine("📄 Sample RFQ Prompts:\n");

            foreach (var item in items)
            {
                rfqBuilder.AppendLine($"🛒 Item: {item}");
                rfqBuilder.AppendLine("Prompt:");
                rfqBuilder.AppendLine($"Write a professional Request for Quotation (RFQ) for the following item:\n{item}\n\nInclude quantity, delivery location (Dhaka), and request for warranty and payment terms.\n");
                rfqBuilder.AppendLine(new string('-', 80));
            }

            return rfqBuilder.ToString();
        }



    }
}
