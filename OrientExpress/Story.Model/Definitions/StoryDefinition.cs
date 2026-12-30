namespace Story.Model.Definitions
{
    public class StoryDefinition
    {
        public StoryMetadata Metadata { get; set; } = new();

        public string StartBlockId { get; set; } = string.Empty;

        public List<StatePropertyDefinition> StateProperties { get; set; } = new();

        public List<StoryBlock> Blocks { get; set; } = new();
    }
}