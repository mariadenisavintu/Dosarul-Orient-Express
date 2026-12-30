namespace Story.Model.Definitions
{
    public class DecisionDefinition
    {
        public string Id { get; set; } = string.Empty;

        public string Text { get; set; } = string.Empty;

        public string TargetBlockId { get; set; } = string.Empty;

        public string? IconPath { get; set; }

        public ConditionDefinition? Condition { get; set; }

        public List<EffectDefinition> Effects { get; set; } = new();
    }
}