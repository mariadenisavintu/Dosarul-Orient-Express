namespace Story.Model.Definitions
{
    public class ConditionDefinition
    {
        public string Type { get; set; } = "COMPARISON";

        public string? Property { get; set; }

        public string? Operator { get; set; }

        public int? Value { get; set; }

        public List<ConditionDefinition> Conditions { get; set; } = new();
    }
}