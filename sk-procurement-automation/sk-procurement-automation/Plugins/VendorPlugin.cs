using Microsoft.SemanticKernel;

namespace sk_procurement_automation.Plugins
{
    public class VendorPlugin
    {


        [KernelFunction]
        public string GetAllVendors()
        {
            return string.Join("\n\n", new[]
            {
            GetVendorInfo("SolarTech Ltd."),
            GetVendorInfo("GreenPower Inc."),
            GetVendorInfo("NetLink Systems"),
            GetVendorInfo("SafeAccess Corp."),
            GetVendorInfo("CleanPro Solutions")
        });
        }


        [KernelFunction]
        public string GetVendorInfo(string vendorName)
        {
            return vendorName.ToLowerInvariant() switch
            {
                "solartech ltd." => """
                Vendor: SolarTech Ltd.
                Specialty: Renewable energy solutions (solar panels, inverters)
                Market Reputation: Excellent (preferred by 60+ enterprise clients)
                Rating: 4.8/5
                Years of Experience: 12 years
                Delivery Performance: 95% on-time delivery
                Warranty: 2 years
                Payment Terms: 50% advance, 50% on delivery
                Certifications: ISO 9001, IEC 61215
                """,
                "greenpower inc." => """
                Vendor: GreenPower Inc.
                Specialty: Diesel generators, hybrid energy systems
                Market Reputation: Good (frequent government supplier)
                Rating: 4.2/5
                Years of Experience: 9 years
                Delivery Performance: 88% on-time delivery
                Warranty: 1 year
                Payment Terms: Net 30
                Certifications: ISO 14001, CE Certified
                """,
                "netlink systems" => """
                Vendor: NetLink Systems
                Specialty: Fiber optics, networking hardware, enterprise firewalls
                Market Reputation: Strong in telecom and IT sectors
                Rating: 4.5/5
                Years of Experience: 15 years
                Delivery Performance: 97% on-time delivery
                Warranty: 3 years
                Payment Terms: 100% on delivery
                Certifications: Cisco Gold Partner, ISO 27001
                """,
                "safeaccess corp." => """
                Vendor: SafeAccess Corp.
                Specialty: Biometric access control, surveillance systems
                Market Reputation: Trusted in security-sensitive industries
                Rating: 4.6/5
                Years of Experience: 11 years
                Delivery Performance: 92% on-time delivery
                Warranty: 2 years
                Payment Terms: 30% advance, 70% on installation
                Certifications: UL Listed, NDAA Compliant
                """,
                "cleanpro solutions" => """
                Vendor: CleanPro Solutions
                Specialty: Industrial cleaning chemicals and equipment
                Market Reputation: Reliable for bulk supply and fast delivery
                Rating: 4.3/5
                Years of Experience: 7 years
                Delivery Performance: 98% on-time delivery
                Warranty: 1 year (equipment only)
                Payment Terms: Net 15
                Certifications: ISO 45001, EcoLabel Certified
                """,
                _ => $"No detailed info found for vendor: {vendorName}"
            };
        }

        [KernelFunction]
        public string ScoreVendors()
        {
            var vendors = new[]
            {
        GetVendorInfo("SolarTech Ltd."),
        GetVendorInfo("GreenPower Inc."),
        GetVendorInfo("NetLink Systems"),
        GetVendorInfo("SafeAccess Corp."),
        GetVendorInfo("CleanPro Solutions")
    };

            string vendorProfiles = string.Join("\n\n", vendors);

            string prompt = $"""
                                You are a procurement assistant. Score the following vendors based on these weighted criteria:

                                - Rating (30%)
                                - Delivery Time (25%)
                                - Warranty Duration (20%)
                                - Market Reputation (15%)
                                - Certifications (10%)

                                Vendor Profiles:
                                {vendorProfiles}

                                Return a ranked list from best to worst with a brief justification for each score.
                                """;

            return prompt;
        }


        [KernelFunction]
        public string GetProposal(string vendorName, string item)
        {
            return vendorName.ToLowerInvariant() switch
            {
                "solartech ltd." => $"Vendor: SolarTech Ltd.\nItem: {item}\nPrice: $120,000\nDelivery: 7 days\nWarranty: 2 years\nPayment: 50% advance, 50% on delivery",
                "greenpower inc." => $"Vendor: GreenPower Inc.\nItem: {item}\nPrice: $125,000\nDelivery: 10 days\nWarranty: 1 year\nPayment: Net 30",
                "netlink systems" => $"Vendor: NetLink Systems\nItem: {item}\nPrice: $118,000\nDelivery: 5 days\nWarranty: 3 years\nPayment: 100% on delivery",
                "safeaccess corp." => $"Vendor: SafeAccess Corp.\nItem: {item}\nPrice: $122,000\nDelivery: 6 days\nWarranty: 2 years\nPayment: 30% advance, 70% on installation",
                "cleanpro solutions" => $"Vendor: CleanPro Solutions\nItem: {item}\nPrice: $115,000\nDelivery: 4 days\nWarranty: 1 year\nPayment: Net 15",
                _ => $"No proposal available for vendor: {vendorName}"
            };
        }
    }
}
