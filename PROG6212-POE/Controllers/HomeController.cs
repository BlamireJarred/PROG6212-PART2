using Microsoft.AspNetCore.Mvc;
using PROG6212_POE.Models;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace PROG6212_POE.Controllers
{
    public class HomeController : Controller
    {
        private static List<Claim> _claims = new List<Claim>();
        private static int _nextId = 1;

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult LecturerDashboard()
        {
            return View(_claims);
        }

        public IActionResult ManagerDashboard()
        {
            var pendingClaims = _claims.Where(c => c.Status == "Pending").ToList();
            return View(pendingClaims);
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SubmitClaim(string LecturerName, string ContractName, int HoursWorked, decimal HourlyRate, IFormFile SupportingDocument)
        {
            if (string.IsNullOrEmpty(LecturerName) || string.IsNullOrEmpty(ContractName))
            {
                TempData["ErrorMessage"] = "Lecturer name and contract name are required.";
                return RedirectToAction("LecturerDashboard");
            }

            var claim = new Claim
            {
                Id = _nextId++,
                LecturerName = LecturerName,
                ContractName = ContractName,
                HoursWorked = HoursWorked,
                HourlyRate = HourlyRate
            };

            if (SupportingDocument != null && SupportingDocument.Length > 0)
            {
                if (SupportingDocument.Length > 5 * 1024 * 1024)
                {
                    TempData["ErrorMessage"] = "File size exceeds 5 MB limit.";
                    return RedirectToAction("LecturerDashboard");
                }

                var allowedExtensions = new[] { ".pdf", ".docx", ".xlsx" };
                var ext = Path.GetExtension(SupportingDocument.FileName).ToLower();
                if (!allowedExtensions.Contains(ext))
                {
                    TempData["ErrorMessage"] = "Invalid file type.";
                    return RedirectToAction("LecturerDashboard");
                }

                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                var filePath = Path.Combine(uploadsFolder, SupportingDocument.FileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    SupportingDocument.CopyTo(stream);
                }

                claim.SupportingDocumentName = SupportingDocument.FileName;
                claim.SupportingDocumentPath = "/uploads/" + SupportingDocument.FileName;
            }

            _claims.Add(claim);
            TempData["SuccessMessage"] = "Claim submitted successfully!";
            return RedirectToAction("LecturerDashboard");
        }

        [HttpPost]
        public IActionResult ApproveClaim(int id)
        {
            var claim = _claims.FirstOrDefault(c => c.Id == id);
            if (claim != null) claim.Status = "Approved";
            return RedirectToAction("ManagerDashboard");
        }

        [HttpPost]
        public IActionResult RejectClaim(int id)
        {
            var claim = _claims.FirstOrDefault(c => c.Id == id);
            if (claim != null) claim.Status = "Rejected";
            return RedirectToAction("ManagerDashboard");
        }
    }
}
