namespace TheOneStudio.HyperCasual.Blueprints
{
    using BlueprintFlow.BlueprintReader;

    [BlueprintReader("GossipStory", true)]
    [CsvHeaderKey("Name")]
    public class GossipStoryBlueprint : GenericBlueprintReaderByRow<string, GossipStoryRecord>
    {
    }

    public class GossipStoryRecord
    {
        public string Name  { get; set; }
        public string Story { get; set; }
    }
}