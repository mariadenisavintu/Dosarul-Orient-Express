namespace Story.Model.Definitions
{
    public class StoryBlock
    {
        public string Id { get; set; } = string.Empty;

        public string Text { get; set; } = string.Empty;

        public bool IsEnding { get; set; }

        public string? BackgroundImagePath { get; set; }

        public List<DecisionDefinition> Decisions { get; set; } = new();
    }
}