using HireLuxembourg.Models;
using Luxembourg.Platform.Models;

namespace HireLuxembourg.Services;

public class JobService
{
    private readonly List<JobListing> _jobs;

    public JobService()
    {
        _jobs = GenerateSampleJobs();
    }

    public Task<List<JobListing>> GetAllAsync(int page = 1, int pageSize = 20)
    {
        return Task.FromResult(_jobs
            .Where(j => j.IsActive)
            .OrderByDescending(j => j.PostedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList());
    }

    public Task<JobListing?> GetByIdAsync(string id) =>
        Task.FromResult(_jobs.FirstOrDefault(j => j.Id == id));

    public Task<List<JobListing>> SearchAsync(string query, string? category = null, JobType? type = null, bool? remote = null)
    {
        var results = _jobs.Where(j => j.IsActive);

        if (!string.IsNullOrWhiteSpace(query))
            results = results.Where(j =>
                j.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                j.Company.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                j.Description.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                j.Tags.Any(t => t.Contains(query, StringComparison.OrdinalIgnoreCase)));

        if (!string.IsNullOrEmpty(category))
            results = results.Where(j => j.Category == category);

        if (type.HasValue)
            results = results.Where(j => j.Type == type.Value);

        if (remote == true)
            results = results.Where(j => j.Remote);

        return Task.FromResult(results.OrderByDescending(j => j.PostedAt).ToList());
    }

    public Task<int> GetCountAsync() =>
        Task.FromResult(_jobs.Count(j => j.IsActive));

    public Task<List<string>> GetCategoriesAsync() =>
        Task.FromResult(_jobs.Select(j => j.Category).Distinct().OrderBy(c => c).ToList());

    public Task<Dictionary<string, int>> GetCategoryCountsAsync() =>
        Task.FromResult(_jobs.Where(j => j.IsActive).GroupBy(j => j.Category).ToDictionary(g => g.Key, g => g.Count()));

    private static List<JobListing> GenerateSampleJobs()
    {
        return new List<JobListing>
        {
            new() { Title = "Senior .NET Developer", Company = "Amazon EU", Category = "IT & Software", Type = JobType.FullTime, Experience = ExperienceLevel.Senior,
                SalaryRange = "€75,000 - €95,000", SalaryPublic = true, Remote = false, Hybrid = true,
                Location = new Address { City = "Luxembourg City", PostalCode = "1855" },
                Tags = new() { "C#", ".NET", "Azure", "Microservices" }, Languages = new() { "English" },
                Description = "Join our EU headquarters team building scalable cloud services.", PostedAt = DateTime.UtcNow.AddDays(-1), ViewCount = 234, ApplicationCount = 18 },

            new() { Title = "Fund Accountant", Company = "BGL BNP Paribas", Category = "Finance & Banking", Type = JobType.FullTime, Experience = ExperienceLevel.Mid,
                SalaryRange = "€55,000 - €70,000", SalaryPublic = true,
                Location = new Address { City = "Luxembourg City", PostalCode = "2953" },
                Tags = new() { "UCITS", "IFRS", "NAV", "Fund Administration" }, Languages = new() { "English", "French" },
                Description = "Manage NAV calculations and fund accounting for UCITS funds.", PostedAt = DateTime.UtcNow.AddDays(-2), ViewCount = 156, ApplicationCount = 12 },

            new() { Title = "EU Policy Analyst", Company = "European Commission", Category = "EU Institutions", Type = JobType.Contract, Experience = ExperienceLevel.Mid,
                Location = new Address { City = "Kirchberg", PostalCode = "2920" },
                Tags = new() { "Policy", "Research", "EU Law" }, Languages = new() { "English", "French", "German" },
                Description = "Analyze and draft policy proposals for digital market regulation.", PostedAt = DateTime.UtcNow.AddDays(-3), ViewCount = 312, ApplicationCount = 45 },

            new() { Title = "Steel Process Engineer", Company = "ArcelorMittal", Category = "Engineering", Type = JobType.FullTime, Experience = ExperienceLevel.Senior,
                SalaryRange = "€70,000 - €90,000", SalaryPublic = true,
                Location = new Address { City = "Esch-sur-Alzette", PostalCode = "4009" },
                Tags = new() { "Steel", "Manufacturing", "Process Optimization" }, Languages = new() { "English", "French" },
                Description = "Optimize steel production processes at our Belval facilities.", PostedAt = DateTime.UtcNow.AddDays(-1), ViewCount = 89, ApplicationCount = 7 },

            new() { Title = "Compliance Officer (AML/KYC)", Company = "Clearstream", Category = "Finance & Banking", Type = JobType.FullTime, Experience = ExperienceLevel.Senior,
                Location = new Address { City = "Luxembourg City", PostalCode = "1855" },
                Tags = new() { "AML", "KYC", "MiFID II", "Compliance" }, Languages = new() { "English" },
                Description = "Lead AML/KYC compliance programs for post-trade services.", PostedAt = DateTime.UtcNow.AddDays(-4), ViewCount = 201, ApplicationCount = 22 },

            new() { Title = "Bilingual Receptionist", Company = "PwC Luxembourg", Category = "Administration", Type = JobType.FullTime, Experience = ExperienceLevel.Entry,
                SalaryRange = "€32,000 - €38,000", SalaryPublic = true,
                Location = new Address { City = "Kirchberg", PostalCode = "2182" },
                Tags = new() { "Reception", "Customer Service" }, Languages = new() { "French", "English", "Luxembourgish" },
                Description = "Welcome visitors and manage front desk operations.", PostedAt = DateTime.UtcNow.AddDays(-2), ViewCount = 445, ApplicationCount = 67 },

            new() { Title = "DevOps Engineer", Company = "SES S.A.", Category = "IT & Software", Type = JobType.FullTime, Experience = ExperienceLevel.Mid,
                SalaryRange = "€65,000 - €85,000", SalaryPublic = true, Hybrid = true,
                Location = new Address { City = "Betzdorf", PostalCode = "6815" },
                Tags = new() { "Kubernetes", "Terraform", "AWS", "CI/CD" }, Languages = new() { "English" },
                Description = "Build and maintain satellite ground system infrastructure.", PostedAt = DateTime.UtcNow.AddDays(-1), ViewCount = 178, ApplicationCount = 14 },

            new() { Title = "Private Equity Associate", Company = "CVC Capital Partners", Category = "Finance & Banking", Type = JobType.FullTime, Experience = ExperienceLevel.Junior,
                Location = new Address { City = "Luxembourg City", PostalCode = "2346" },
                Tags = new() { "Private Equity", "M&A", "Financial Modeling" }, Languages = new() { "English", "French" },
                Description = "Support deal execution and portfolio company management.", PostedAt = DateTime.UtcNow.AddDays(-5), ViewCount = 534, ApplicationCount = 89 },

            new() { Title = "Kindergarten Teacher", Company = "Ville de Luxembourg", Category = "Education", Type = JobType.FullTime, Experience = ExperienceLevel.Entry,
                SalaryRange = "€45,000 - €55,000", SalaryPublic = true,
                Location = new Address { City = "Luxembourg City", PostalCode = "1111" },
                Tags = new() { "Early Childhood", "Education", "Multilingual" }, Languages = new() { "Luxembourgish", "French", "German" },
                Description = "Teach and care for children in a multilingual environment.", PostedAt = DateTime.UtcNow.AddDays(-3), ViewCount = 223, ApplicationCount = 31 },

            new() { Title = "Blockchain Developer", Company = "Tokeny Solutions", Category = "IT & Software", Type = JobType.FullTime, Experience = ExperienceLevel.Mid,
                SalaryRange = "€70,000 - €90,000", SalaryPublic = true, Remote = true,
                Location = new Address { City = "Luxembourg City", PostalCode = "1528" },
                Tags = new() { "Solidity", "Ethereum", "Smart Contracts", "DeFi" }, Languages = new() { "English" },
                Description = "Build tokenization platforms for regulated securities.", PostedAt = DateTime.UtcNow.AddDays(-2), ViewCount = 312, ApplicationCount = 28 },

            new() { Title = "Logistics Coordinator", Company = "Cargolux", Category = "Logistics", Type = JobType.FullTime, Experience = ExperienceLevel.Mid,
                Location = new Address { City = "Findel", PostalCode = "1110" },
                Tags = new() { "Air Cargo", "Supply Chain", "Freight" }, Languages = new() { "English", "French" },
                Description = "Coordinate cargo operations at Findel airport hub.", PostedAt = DateTime.UtcNow.AddDays(-1), ViewCount = 145, ApplicationCount = 19 },

            new() { Title = "Tax Advisor", Company = "Deloitte Luxembourg", Category = "Finance & Banking", Type = JobType.FullTime, Experience = ExperienceLevel.Senior,
                SalaryRange = "€80,000 - €110,000", SalaryPublic = true,
                Location = new Address { City = "Cloche d'Or", PostalCode = "1855" },
                Tags = new() { "International Tax", "Transfer Pricing", "BEPS" }, Languages = new() { "English", "French" },
                Description = "Advise multinational clients on Luxembourg tax structures.", PostedAt = DateTime.UtcNow.AddDays(-6), ViewCount = 267, ApplicationCount = 34 },

            new() { Title = "Waiter/Waitress", Company = "Mosconi Restaurant", Category = "Hospitality", Type = JobType.PartTime, Experience = ExperienceLevel.Entry,
                SalaryRange = "€14/hour + tips", SalaryPublic = true,
                Location = new Address { City = "Luxembourg City", PostalCode = "1728" },
                Tags = new() { "Restaurant", "Fine Dining", "Service" }, Languages = new() { "French", "English", "Italian" },
                Description = "Join Luxembourg's Michelin-starred Italian restaurant.", PostedAt = DateTime.UtcNow.AddHours(-8), ViewCount = 89, ApplicationCount = 12 },

            new() { Title = "Cross-Border HR Specialist", Company = "Alter Domus", Category = "Human Resources", Type = JobType.FullTime, Experience = ExperienceLevel.Mid,
                Location = new Address { City = "Luxembourg City", PostalCode = "1855" },
                Tags = new() { "Cross-Border", "Payroll", "Labour Law" }, Languages = new() { "French", "English", "German" },
                Description = "Manage HR for employees across Luxembourg, France, Belgium, Germany.", PostedAt = DateTime.UtcNow.AddDays(-4), ViewCount = 178, ApplicationCount = 23 },

            new() { Title = "Research Scientist (AI/ML)", Company = "University of Luxembourg", Category = "Research & Science", Type = JobType.Contract, Experience = ExperienceLevel.Senior,
                Location = new Address { City = "Belval", PostalCode = "4365" },
                Tags = new() { "Machine Learning", "NLP", "Python", "Research" }, Languages = new() { "English" },
                Description = "Join the SnT research centre for interdisciplinary AI research.", PostedAt = DateTime.UtcNow.AddDays(-7), ViewCount = 456, ApplicationCount = 52, Remote = true },

            new() { Title = "Student Job — Summer Festival Staff", Company = "Atelier", Category = "Student Jobs", Type = JobType.StudentJob, Experience = ExperienceLevel.Entry,
                SalaryRange = "€12/hour", SalaryPublic = true,
                Location = new Address { City = "Luxembourg City", PostalCode = "1340" },
                Tags = new() { "Events", "Summer", "Part-Time" }, Languages = new() { "Luxembourgish", "French" },
                Description = "Help organize summer cultural events at the Atelier.", PostedAt = DateTime.UtcNow.AddHours(-4), ViewCount = 312, ApplicationCount = 45 },
        };
    }
}
