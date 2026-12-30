
namespace Story.Model.Definitions
{
    public class StatePropertyDefinition
    {
        public string Key { get; set; } = string.Empty;

        public string Label { get; set; } = string.Empty;

        public int InitialValue { get; set; }

        public int MinValue { get; set; }

        public int MaxValue { get; set; }

        public bool ShowInHud { get; set; }

        public int HudOrder { get; set; }

        public string? MinValueBlockId { get; set; }

        public string? MaxValueBlockId { get; set; }
    }
}