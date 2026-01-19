
using System.Text.Json.Serialization;

namespace foras_core_application.Models;

public class ParsedResumeReadDto
{
    [JsonPropertyName("personalInfo")]
    public PersonalInfo PersonalInfo { get; set; }

    [JsonPropertyName("analysis")]
    public Analysis Analysis { get; set; }

    [JsonPropertyName("workExperience")]
    public List<WorkExperience> WorkExperience { get; set; }

    [JsonPropertyName("education")]
    public Education Education { get; set; }

    [JsonPropertyName("skills")]
    public SkillGroups Skills { get; set; }

    [JsonPropertyName("certifications")]
    public List<Certification> Certifications { get; set; }

    [JsonPropertyName("languages")]
    public List<Language> Languages { get; set; }

    [JsonPropertyName("candidateScore")]
    public CandidateScoreReadDto CandidateScore { get; set; }
}

public class PersonalInfo
{
    [JsonPropertyName("fullName")]
    public string FullName { get; set; }

    [JsonPropertyName("email")]
    public string Email { get; set; }

    [JsonPropertyName("phone")]
    public string Phone { get; set; }

    [JsonPropertyName("location")]
    public string Location { get; set; }

    [JsonPropertyName("birthDate")]
    public string BirthDate { get; set; }

    [JsonPropertyName("nationality")]
    public string Nationality { get; set; }

    [JsonPropertyName("gender")]
    public string Gender { get; set; }

    [JsonPropertyName("maritalStatus")]
    public string MaritalStatus { get; set; }

    [JsonPropertyName("currentPosition")]
    public string CurrentPosition { get; set; }

    [JsonPropertyName("socialMedia")]
    public List<SocialMedia> SocialMedia { get; set; } = new();
}

public class SocialMedia
{
    [JsonPropertyName("type")]
    public string Type { get; set; }

    [JsonPropertyName("link")]
    public string Link { get; set; }
}

public class Analysis
{
    [JsonPropertyName("yearsOfExperience")]
    public double YearsOfExperience { get; set; }

    [JsonPropertyName("seniorityLevel")]
    public string SeniorityLevel { get; set; }

    [JsonPropertyName("mostRecentRole")]
    public string MostRecentRole { get; set; }

    [JsonPropertyName("topSkills")]
    public List<string> TopSkills { get; set; } = new();

    [JsonPropertyName("primaryDomain")]
    public string PrimaryDomain { get; set; }

    [JsonPropertyName("careerGrowth")]
    public CareerGrowth? CareerGrowth { get; set; }

    [JsonPropertyName("technicalDepth")]
    public TechnicalDepth? TechnicalDepth { get; set; }

    [JsonPropertyName("industryExperience")]
    public List<string> IndustryExperience { get; set; } = new();

    [JsonPropertyName("leadershipExperience")]
    public LeadershipExperience? LeadershipExperience { get; set; }
}

public class CareerGrowth
{
    [JsonPropertyName("trend")]
    public string Trend { get; set; }

    [JsonPropertyName("promotions")]
    public int Promotions { get; set; }

    [JsonPropertyName("avgTenure")]
    public double AvgTenure { get; set; }
}

public class TechnicalDepth
{
    [JsonPropertyName("score")]
    public int Score { get; set; }

    [JsonPropertyName("primaryStack")]
    public string PrimaryStack { get; set; }

    [JsonPropertyName("expertiseAreas")]
    public List<string> ExpertiseAreas { get; set; } = new();
}

public class LeadershipExperience
{
    [JsonPropertyName("hasLeadershipRole")]
    public bool HasLeadershipRole { get; set; }

    [JsonPropertyName("teamSize")]
    public int TeamSize { get; set; }

    [JsonPropertyName("managementYears")]
    public double ManagementYears { get; set; }
}

public class WorkExperience
{
    [JsonPropertyName("company")]
    public string Company { get; set; }

    [JsonPropertyName("location")]
    public string Location { get; set; }

    [JsonPropertyName("position")]
    public string Position { get; set; }

    [JsonPropertyName("period")]
    public string Period { get; set; }

    [JsonPropertyName("description")]
    public string Description { get; set; }

    [JsonPropertyName("projects")]
    public List<string> Projects { get; set; } = new();

    [JsonPropertyName("technologies")]
    public List<string> Technologies { get; set; } = new();

    [JsonPropertyName("achievements")]
    public List<string> Achievements { get; set; } = new();

    [JsonPropertyName("teamSize")]
    public int TeamSize { get; set; }

    [JsonPropertyName("industry")]
    public string Industry { get; set; }
}

public class Education
{
    [JsonPropertyName("degrees")]
    public List<Degree> Degrees { get; set; } = new();

    [JsonPropertyName("continuingEducation")]
    public List<ContinuingEducation> ContinuingEducation { get; set; } = new();
}

public class Degree
{
    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("institution")]
    public string Institution { get; set; }

    [JsonPropertyName("period")]
    public string Period { get; set; }

    [JsonPropertyName("relevance")]
    public int Relevance { get; set; }
}

public class ContinuingEducation
{
    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("institution")]
    public string Institution { get; set; }

    [JsonPropertyName("period")]
    public string Period { get; set; }

    [JsonPropertyName("relevance")]
    public int Relevance { get; set; }
}

public class SkillGroups
{
    [JsonPropertyName("technical")]
    public List<string> Technical { get; set; } = new();

    [JsonPropertyName("soft")]
    public List<string> Soft { get; set; } = new();

    [JsonPropertyName("domain")]
    public List<string> Domain { get; set; } = new();

    [JsonPropertyName("tools")]
    public List<string> Tools { get; set; } = new();
}

public class Certification
{
    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("institution")]
    public string Institution { get; set; }

    [JsonPropertyName("date")]
    public string Date { get; set; }

    [JsonPropertyName("expiryDate")]
    public string ExpiryDate { get; set; }

    [JsonPropertyName("relevance")]
    public int Relevance { get; set; }
}

public class Language
{
    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("level")]
    public string Level { get; set; }

    [JsonPropertyName("certification")]
    public string Certification { get; set; }
}