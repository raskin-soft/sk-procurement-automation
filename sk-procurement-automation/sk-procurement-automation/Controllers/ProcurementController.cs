using Microsoft.AspNetCore.Mvc;
using Microsoft.SemanticKernel;
using sk_procurement_automation.Models;
using sk_procurement_automation.Services;

namespace sk_procurement_automation.Controllers
{
    public class ProcurementController : Controller
    {

        private readonly KernelService _kernel;

        public ProcurementController(KernelService kernel)
        {
            _kernel = kernel;
        }

        public IActionResult Index() => View();

        public async Task<IActionResult> GenerateRFQ(string item)
        {
            var result = await _kernel.GenerateRFQAsync(item);
            return View("Result", result);
        }

        //public async Task<IActionResult> VendorInfo(string vendor)
        //{
        //    var result = await _kernel.GetVendorInfoAsync(vendor);
        //    return View("Result", result);
        //}

        public async Task<IActionResult> Plan(string goal)
        {
            var result = await _kernel.PlanTaskAsync(goal);
            return View("Result", result);
        }

        public async Task<IActionResult> Memory()
        {
            var result = await _kernel.GetMemoryAsync();
            return View("Result", result);
        }

        public async Task<IActionResult> VendorProposals(string item)
        {
            var proposals = await _kernel.GetAllVendorProposalsAsync(item);
            ViewBag.Item = item;
            return View("Proposals", proposals);
        }

        public async Task<IActionResult> VendorInfo()
        {
            var result = await _kernel.GetAllVendorInfoAsync();
            return View("VendorList", result);
        }

        public async Task<IActionResult> ScoreVendors()
        {
            var result = await _kernel.ScoreVendorsAsync();
            return View("VendorScores", result);
        }

        public async Task<IActionResult> VendorPlanner(string item)
        {
            //var planner = new PlannerService(kernel);
            var result = await _kernel.RunVendorSelectionAsync(item);
            return View("PlannerProgress", result);
        }


        private static PlannerProgressModel _progress = new();

        public async Task<IActionResult> VendorPlannerProgress()
        {
            _progress = new PlannerProgressModel
            {
                Step = 0,
                Status = "Initializing..."
            };

            var item = "500 solar panels";
            var result = new PlannerResult { Item = item };

            await Task.Delay(1000);

            // Process-01: Generate RFQ
            _progress.Step = 1;
            _progress.Status = "Process-01: Generating RFQ ...";
            await Task.Delay(1000);
            var RFQDocument = await _kernel.RunProcess0Async(result);
            result.RFQDocument = RFQDocument.RFQDocument;
            _progress.Status = "Process-01 completed.";

            // Step 2: Getting Vendor Proposals
            _progress.Step = 2;
            _progress.Status = "Process-02: Getting Vendor Proposals ...";
            await Task.Delay(3000);
            var proposals = await _kernel.RunProcess1Async(result);
            result.Proposals = proposals.Proposals;
            _progress.Status = "Process-02 completed.";

            // Step 3: Evaluating Vendor Proposals
            _progress.Step = 3;
            _progress.Status = "Process-03: Evaluating Vendor Proposals...";
            await Task.Delay(100);
            var scoring = await _kernel.RunProcess2Async(result);
            result.ScoringSummary = scoring.ScoringSummary;
            _progress.Status = "Process-03 completed.";

            // Step 3: Selecting Best Vendor
            _progress.Step = 4;
            _progress.Status = "Process-04: Selecting Best Vendor ...";
            await Task.Delay(3000);
            var selection = await _kernel.RunProcess3Async(result);
            result.SelectedVendor = selection.SelectedVendor;
            _progress.Status = "Process-04 completed.";

            // Step 5: Circulating to Procurement Department
            _progress.Step = 5;
            _progress.Status = "Process-05: Circulating to Procurement Department ...";
            await Task.Delay(100);
            var email = await _kernel.RunProcess4Async(result);
            result.EmailBody = email.EmailBody;
            _progress.Status = "Process-05 completed.";

            // Final summary
            _progress.Step = 6;
            _progress.Status = "✅ All Processes completed.";
            _progress.Result = result;

            return Json(true);
        }

        public IActionResult GetPlannerStatus()
        {
            return PartialView("_PlannerStatus", _progress);
        }

        public IActionResult VendorPlannerLive()
        {
            return View("VendorPlannerLive");
        }
    }
}
