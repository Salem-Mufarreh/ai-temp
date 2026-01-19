using System.Text.Json.Serialization;

namespace foras_core_application.Models;

public class CandidateScoreReadDto
{
    [JsonPropertyName("finalScore")] 
    public double FinalScore { get; set; }


    [JsonPropertyName("recommendation")] 
    public string Recommendation { get; set; }


    [JsonPropertyName("scoreCaps")] 
    public ScoreCaps ScoreCaps { get; set; }


    [JsonPropertyName("components")] 
    public ScoringComponents Components { get; set; }
}
public class ScoreCaps
{
    [JsonPropertyName("applied")] 
    public bool Applied { get; set; }


    [JsonPropertyName("maxScore")] 
    public double? MaxScore { get; set; }


    [JsonPropertyName("reason")] 
    public string Reason { get; set; }
}

public class ScoringComponents
{
    /// <summary>
    /// Skills matching score
    /// </summary>
    [JsonPropertyName("skillsMatch")]
    public SkillsMatch SkillsMatch { get; set; }

    /// <summary>
    /// Role matching score
    /// </summary>
    [JsonPropertyName("roleMatch")]
    public RoleMatch RoleMatch { get; set; }

    /// <summary>
    /// Experience score
    /// </summary>
    [JsonPropertyName("experience")]
    public ExperienceScore Experience { get; set; }

    /// <summary>
    /// Education score
    /// </summary>
    [JsonPropertyName("education")]
    public EducationScore Education { get; set; }

    /// <summary>
    /// Industry matching score
    /// </summary>
    [JsonPropertyName("industry")]
    public IndustryScore Industry { get; set; }

    /// <summary>
    /// Location and language matching score
    /// </summary>
    [JsonPropertyName("locationLanguage")]
    public LocationLanguageScore LocationLanguage { get; set; }

    /// <summary>
    /// Achievements score
    /// </summary>
    [JsonPropertyName("achievements")]
    public AchievementsScore Achievements { get; set; }

    /// <summary>
    /// Career stability score
    /// </summary>
    [JsonPropertyName("stability")]
    public StabilityScore Stability { get; set; }
}

/// <summary>
/// Represents skills matching score details
/// </summary>
public class SkillsMatch
{
    /// <summary>
    /// Skills match score (0–100)
    /// </summary>
    [JsonPropertyName("score")]
    public double Score { get; set; }

    /// <summary>
    /// List of matched skills
    /// </summary>
    [JsonPropertyName("matchedSkills")]
    public List<string> MatchedSkills { get; set; } = new();

    /// <summary>
    /// Count of required skills
    /// </summary>
    [JsonPropertyName("requiredSkillsCount")]
    public double RequiredSkillsCount { get; set; }

    /// <summary>
    /// Explanation of the skills match score
    /// </summary>
    [JsonPropertyName("explanation")]
    public string Explanation { get; set; }
}

/// <summary>
/// Represents role matching score details
/// </summary>
public class RoleMatch
{
    /// <summary>
    /// Role match score (0–100)
    /// </summary>
    [JsonPropertyName("score")]
    public double Score { get; set; }

    /// <summary>
    /// List of matched roles
    /// </summary>
    [JsonPropertyName("matchedRoles")]
    public List<string> MatchedRoles { get; set; } = new();

    /// <summary>
    /// Role similarity metric (0.0–1.0)
    /// </summary>
    [JsonPropertyName("roleSimilarity")]
    public double RoleSimilarity { get; set; }

    /// <summary>
    /// Explanation of the role match score
    /// </summary>
    [JsonPropertyName("explanation")]
    public string Explanation { get; set; }
}

/// <summary>
/// Represents experience score details
/// </summary>
public class ExperienceScore
{
    /// <summary>
    /// Experience score (0–100)
    /// </summary>
    [JsonPropertyName("score")]
    public double Score { get; set; }

    /// <summary>
    /// Required years of experience for the position
    /// </summary>
    [JsonPropertyName("requiredYears")]
    public double RequiredYears { get; set; }

    /// <summary>
    /// Candidate's years of experience
    /// </summary>
    [JsonPropertyName("candidateYears")]
    public double CandidateYears { get; set; }

    /// <summary>
    /// Explanation of the experience score
    /// </summary>
    [JsonPropertyName("explanation")]
    public string Explanation { get; set; }
}

/// <summary>
/// Represents education score details
/// </summary>
public class EducationScore
{
    /// <summary>
    /// Education score (0–100)
    /// </summary>
    [JsonPropertyName("score")]
    public double Score { get; set; }

    /// <summary>
    /// Highest education level of the candidate
    /// </summary>
    [JsonPropertyName("highestEducation")]
    public string HighestEducation { get; set; }

    /// <summary>
    /// Count of relevant certifications
    /// </summary>
    [JsonPropertyName("certificationsCount")]
    public double CertificationsCount { get; set; }

    /// <summary>
    /// Explanation of the education score
    /// </summary>
    [JsonPropertyName("explanation")]
    public string Explanation { get; set; }
}

/// <summary>
/// Represents industry matching score details
/// </summary>
public class IndustryScore
{
    /// <summary>
    /// Industry match score (0–100)
    /// </summary>
    [JsonPropertyName("score")]
    public double Score { get; set; }

    /// <summary>
    /// List of matched industries
    /// </summary>
    [JsonPropertyName("matchedIndustries")]
    public List<string> MatchedIndustries { get; set; } = new();

    /// <summary>
    /// Explanation of the industry match score
    /// </summary>
    [JsonPropertyName("explanation")]
    public string Explanation { get; set; }
}

/// <summary>
/// Represents location and language matching score details
/// </summary>
public class LocationLanguageScore
{
    /// <summary>
    /// Location and language match score (0–100)
    /// </summary>
    [JsonPropertyName("score")]
    public double Score { get; set; }

    /// <summary>
    /// Whether the location matches the requirement
    /// </summary>
    [JsonPropertyName("locationMatch")]
    public bool LocationMatch { get; set; }

    /// <summary>
    /// List of matched languages
    /// </summary>
    [JsonPropertyName("matchedLanguages")]
    public List<string> MatchedLanguages { get; set; } = new();

    /// <summary>
    /// Explanation of the location and language match score
    /// </summary>
    [JsonPropertyName("explanation")]
    public string Explanation { get; set; }
}

/// <summary>
/// Represents achievements score details
/// </summary>
public class AchievementsScore
{
    /// <summary>
    /// Achievements score (0–100)
    /// </summary>
    [JsonPropertyName("score")]
    public double Score { get; set; }

    /// <summary>
    /// Count of documented achievements
    /// </summary>
    [JsonPropertyName("achievementsCount")]
    public double AchievementsCount { get; set; }

    /// <summary>
    /// Explanation of the achievements score
    /// </summary>
    [JsonPropertyName("explanation")]
    public string Explanation { get; set; }
}

/// <summary>
/// Represents career stability score details
/// </summary>
public class StabilityScore
{
    /// <summary>
    /// Stability score (0–100)
    /// </summary>
    [JsonPropertyName("score")]
    public double Score { get; set; }

    /// <summary>
    /// Average tenure in months
    /// </summary>
    [JsonPropertyName("averageTenureMonths")]
    public double AverageTenureMonths { get; set; }

    /// <summary>
    /// Number of job changes in career
    /// </summary>
    [JsonPropertyName("jobChanges")]
    public double JobChanges { get; set; }

    /// <summary>
    /// Explanation of the stability score
    /// </summary>
    [JsonPropertyName("explanation")]
    public string Explanation { get; set; }
}