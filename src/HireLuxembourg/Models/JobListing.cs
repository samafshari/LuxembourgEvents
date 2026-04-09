using Luxembourg.Platform.Models;

namespace HireLuxembourg.Models;

public class JobListing
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8];
    public string Title { get; set; } = "";
    public string Company { get; set; } = "";
    public string? CompanyLogo { get; set; }
    public string Description { get; set; } = "";
    public string Category { get; set; } = "";
    public JobType Type { get; set; } = JobType.FullTime;
    public ExperienceLevel Experience { get; set; } = ExperienceLevel.Mid;
    public string? SalaryRange { get; set; }
    public bool SalaryPublic { get; set; }
    public Address Location { get; set; } = new();
    public bool Remote { get; set; }
    public bool Hybrid { get; set; }
    public List<string> Tags { get; set; } = new();
    public List<string> Languages { get; set; } = new();
    public string ContactEmail { get; set; } = "";
    public DateTime PostedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ExpiresAt { get; set; }
    public bool IsActive { get; set; } = true;
    public int ViewCount { get; set; }
    public int ApplicationCount { get; set; }
    public string PostedByUserId { get; set; } = "";
}

public enum JobType
{
    FullTime,
    PartTime,
    Contract,
    Freelance,
    Internship,
    Apprenticeship,
    StudentJob
}

public enum ExperienceLevel
{
    Entry,
    Junior,
    Mid,
    Senior,
    Lead,
    Director,
    Executive
}

public class JobApplication
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8];
    public string JobId { get; set; } = "";
    public string ApplicantUserId { get; set; } = "";
    public string ApplicantName { get; set; } = "";
    public string ApplicantEmail { get; set; } = "";
    public string? CoverLetter { get; set; }
    public string? ResumeUrl { get; set; }
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Submitted;
    public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
}

public enum ApplicationStatus
{
    Submitted,
    Viewed,
    Shortlisted,
    Interview,
    Offered,
    Rejected,
    Withdrawn
}
