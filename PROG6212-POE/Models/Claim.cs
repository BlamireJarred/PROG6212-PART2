using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace PROG6212_POE.Models
{
    public class Claim
    {
        public int Id { get; set; }

        [Required]
        public string LecturerName { get; set; }

        [Required]
        public string ContractName { get; set; }

        [Required]
        [Range(1, 200)]
        public int HoursWorked { get; set; }

        [Required]
        [Range(100, 2000)]
        public decimal HourlyRate { get; set; }

        public decimal TotalAmount => HoursWorked * HourlyRate;

        public string Status { get; set; } = "Pending";

        public DateTime DateSubmitted { get; set; } = DateTime.Now;

        public string? Notes { get; set; }

        public string? SupportingDocumentName { get; set; }
        public string? SupportingDocumentPath { get; set; }

        [Display(Name = "Upload Supporting Document")]
        public IFormFile? SupportingDocument { get; set; }
    }
}
