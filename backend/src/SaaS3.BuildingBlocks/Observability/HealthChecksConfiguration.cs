namespace SaaS3.BuildingBlocks.Observability;

public class HealthChecksConfiguration
{
    public bool EnableDetailedHealthChecks { get; set; } = false;
    public int EvaluationTimeInSeconds { get; set; } = 30;
}
