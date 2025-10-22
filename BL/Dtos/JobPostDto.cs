using BL.Dtos.Base;
using System;

namespace BL.Dtos
{
    public class JobPostDto : BaseDto
    {
        public Guid CompanyId { get; set; }
        public Guid CreatedByUserId { get; set; }
        public Guid JobCategoryId { get; set; }
        public Guid? JobTypeId { get; set; }


        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Requirements { get; set; }


        public string? Country { get; set; }
        public string? City { get; set; }


        public byte? MinExperienceYears { get; set; }
        public byte? MaxExperienceYears { get; set; }


        public decimal? MinSalary { get; set; }
        public decimal? MaxSalary { get; set; }
        public string? Currency { get; set; }


        public bool IsActive { get; set; }


        public DateTime? PublishedAt { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public DateTime CreatedDate { get; set; }


        public CompanyDto? Company { get; set; }
        public JobCategoryDto? JobCategory { get; set; }
        public JobTypeDto? JobType { get; set; }
    }
}
