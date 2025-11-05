using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using sk_procurement_automation.DTOs;
using sk_procurement_automation.Models;
using sk_procurement_automation.Plugins;


namespace sk_procurement_automation.Services
{
    public class KernelService
    {
        public Kernel Kernel { get; }

        public KernelService(IOptions<SemanticKernelSettings> options)
        {
            var settings = options.Value;

            var builder = Kernel.CreateBuilder();
            builder.AddOpenAIChatCompletion(settings.Model, settings.ApiKey);
            Kernel = builder.Build();

            Kernel.Plugins.AddFromType<ProcurementPlugin>("ProcurementPlugin");
            Kernel.Plugins.AddFromType<VendorPlugin>("VendorPlugin");
        }

        public async Task<string> GenerateRFQAsync(string input)
        {
            var func = Kernel.Plugins["ProcurementPlugin"]["GenerateRFQ"];

            Kernel.CreateFunctionFromPrompt(
                                            promptTemplate: (await Kernel.InvokeAsync(func, new KernelArguments { ["input"] = input })).ToString(),
                                            functionName: "GenerateRFQ"
                                        );

            var chatCompletionService = Kernel.GetRequiredService<IChatCompletionService>();
            OpenAIPromptExecutionSettings openAIPromptExecutionSettings = new()
            {
                FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
            };

            var history = new ChatHistory();

            history.AddUserMessage(input);

            // Get the response from the AI
            var result = await chatCompletionService.GetChatMessageContentAsync(
                history,
                executionSettings: openAIPromptExecutionSettings,
                kernel: Kernel);

            return result.ToString();
        }

        public async Task<string> GetVendorInfoAsync(string vendorName)
        {
            var func = Kernel.Plugins["VendorPlugin"]["GetVendorInfo"];
            return (await Kernel.InvokeAsync(func, new KernelArguments { ["vendorName"] = vendorName })).ToString();
        }

        public async Task<string> PlanTaskAsync(string goal)
        {
            var settings = new OpenAIPromptExecutionSettings
            {
                ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions
            };
            return (await Kernel.InvokePromptAsync(goal, new KernelArguments(settings))).ToString();
        }

        public async Task<string> GetMemoryAsync()
        {
            var context = new KernelArguments
            {
                ["preferredVendor"] = "SolarTech Ltd."
            };

            var func = Kernel.Plugins["VendorPlugin"]["GetVendorInfo"];
            return (await Kernel.InvokeAsync(func, new KernelArguments
            {
                ["vendorName"] = context["preferredVendor"]
            })).ToString();
        }

        public async Task<List<string>> GetAllVendorProposalsAsync(string item)
        {
            var vendors = new[] { "SolarTech Ltd.", "GreenPower Inc.", "NetLink Systems", "SafeAccess Corp.", "CleanPro Solutions" };
            var proposals = new List<string>();

            foreach (var vendor in vendors)
            {
                var result = await Kernel.InvokeAsync(
                    Kernel.Plugins["VendorPlugin"]["GetProposal"],
                    new KernelArguments
                    {
                        ["vendorName"] = vendor,
                        ["item"] = item
                    });

                proposals.Add(result.ToString());
            }

            return proposals;
        }

        public async Task<string> GetAllVendorInfoAsync()
        {
            var func = Kernel.Plugins["VendorPlugin"]["GetAllVendors"];
            var result = await Kernel.InvokeAsync(func, new KernelArguments());
            return result.ToString();
        }

        public async Task<string> ScoreVendorsAsync()
        {
            var func = Kernel.Plugins["VendorPlugin"]["ScoreVendors"];
            var result = await Kernel.InvokeAsync(func, new KernelArguments());

            Kernel.CreateFunctionFromPrompt(
                                            promptTemplate: result.ToString(),
                                            functionName: "ScoreVendors"
                                        );

            var chatCompletionService = Kernel.GetRequiredService<IChatCompletionService>();
            OpenAIPromptExecutionSettings openAIPromptExecutionSettings = new()
            {
                FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
            };

            var history = new ChatHistory();

            history.AddUserMessage(result.ToString());

            // Get the response from the AI
            var response = await chatCompletionService.GetChatMessageContentAsync(
                history,
                executionSettings: openAIPromptExecutionSettings,
                kernel: Kernel);

            return response.ToString();
        }

        public async Task<PlannerResult> RunVendorSelectionAsync(string item)
        {
            var result = new PlannerResult { Item = item };

            // Step 1: Get proposals
            var vendors = new[] { "SolarTech Ltd.", "GreenPower Inc.", "NetLink Systems", "SafeAccess Corp.", "CleanPro Solutions" };
            foreach (var vendor in vendors)
            {
                var proposal = await Kernel.InvokeAsync(
                    Kernel.Plugins["VendorPlugin"]["GetProposal"],
                    new KernelArguments { ["vendorName"] = vendor, ["item"] = item });
                result.Proposals.Add(vendor, proposal.ToString());
            }

            // Step 2: Score vendors
            var allProfiles = string.Join("\n\n", result.Proposals.Values);
            var scoringPrompt = $"""
        You are a procurement assistant. Score the following vendors based on these weighted criteria:

        - Rating (30%)
        - Delivery Time (25%)
        - Warranty Duration (20%)
        - Market Reputation (15%)
        - Certifications (10%)

        Vendor Profiles:
        {allProfiles}

        Return a ranked list from best to worst with a brief justification for each score.
        """;

            var scoringResult = await Kernel.InvokePromptAsync(scoringPrompt);
            result.ScoringSummary = scoringResult.ToString();

            // Step 3: Select best vendor (extract first name from scoring)
            var topLine = result.ScoringSummary.Split('\n').FirstOrDefault();
            result.SelectedVendor = topLine?.Split('-')[0].Trim();

            // Step 4: Generate email
            var emailPrompt = $"""
        Write a professional email to the procurement team announcing the selected vendor for "{item}".
        Include the vendor name: {result.SelectedVendor}
        Justify the selection based on scoring criteria.
        """;

            var emailResult = await Kernel.InvokePromptAsync(emailPrompt);
            result.EmailBody = emailResult.ToString();

            return result;
        }

        public async Task<PlannerResult> RunProcess0Async(PlannerResult result)
        {
            var rfqPrompt = $"""
                        You are a procurement assistant. Generate a formal Request for Quotation (RFQ) for the following item:

                        Item: {result.Item}

                        Include:
                        - A brief description of the item
                        - Quantity and delivery expectations
                        - Required certifications or standards
                        - Warranty expectations
                        - Deadline for proposal submission
                        - Contact details for queries

                        Format it professionally for circulation to vendors.
                        """;

            var rfqResult = await Kernel.InvokePromptAsync(rfqPrompt);
            result.RFQDocument = rfqResult.ToString();

            return result;
        }

        public async Task<PlannerResult> RunProcess1Async(PlannerResult result)
        {
            var vendors = new[] { "SolarTech Ltd.", "GreenPower Inc.", "NetLink Systems", "SafeAccess Corp.", "CleanPro Solutions" };

            foreach (var vendor in vendors)
            {
                var proposal = await Kernel.InvokeAsync(
                    Kernel.Plugins["VendorPlugin"]["GetProposal"],
                    new KernelArguments { ["vendorName"] = vendor, ["item"] = result.Item });

                result.Proposals.Add(vendor, proposal.ToString());
            }

            return result;
        }

        public async Task<PlannerResult> RunProcess2Async(PlannerResult result)
        {
            var allProfiles = string.Join("\n\n", result.Proposals.Values);

            var scoringPrompt = $"""
    You are a procurement assistant. Score the following vendors based on these weighted criteria:

    - Rating (30%)
    - Delivery Time (25%)
    - Warranty Duration (20%)
    - Market Reputation (15%)
    - Certifications (10%)

    Vendor Profiles:
    {allProfiles}

    Return a ranked list from best to worst with a brief justification for each score.
    """;

            var scoringResult = await Kernel.InvokePromptAsync(scoringPrompt);
            result.ScoringSummary = scoringResult.ToString();

            return result;
        }

        //public async Task<PlannerResult> RunProcess3Async(PlannerResult result)
        //{
        //    await Task.Delay(100);

        //    var topLine = result.ScoringSummary.Split('\n').FirstOrDefault();
        //    result.SelectedVendor = topLine?.Split('-')[0].Trim();

        //    return result;
        //}

        public async Task<PlannerResult> RunProcess3Async(PlannerResult result)
        {
            await Task.Delay(100);

            var winningVendorPrompt = $"""
    You are a procurement assistant. pick the highest score vendor name and winning reason:

    Vendor Profiles:
    {result.ScoringSummary}

    Return vendor name in first line and winning reason in second line.
    """;

            var scoringResult = await Kernel.InvokePromptAsync(winningVendorPrompt);

            string input = scoringResult.ToString();

            // Normalize line breaks and trim
            var lines = input.Replace("\r", "").Split('\n', StringSplitOptions.RemoveEmptyEntries);

            string vendorName = lines.Length > 0 ? lines[0].Trim() : "Unknown Vendor";
            string justification = lines.Length > 1 ? lines[1].Trim() : "No justification provided.";


            if (!string.IsNullOrWhiteSpace(vendorName))
            {
                result.SelectedVendor = $"<strong class=\"text-success\">{vendorName}</strong>";
                result.WinningCriteria = justification;
            }
            else
            {
                result.SelectedVendor = "<em class=\"text-muted\">Unknown Vendor</em>";
                result.WinningCriteria = "No justification provided.";
            }

            return result;
        }

        public async Task<PlannerResult> RunProcess4Async(PlannerResult result)
        {
            var emailPrompt = $"""
    Write a professional email to the procurement team announcing the selected vendor for "{result.Item}".
    Include the vendor name: {result.SelectedVendor}
    Justify the selection based on scoring criteria.
    """;

            var emailResult = await Kernel.InvokePromptAsync(emailPrompt);
            result.EmailBody = emailResult.ToString();

            return result;
        }

    }
}
