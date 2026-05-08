namespace TheOneStudio.HyperCasual.Blueprints
{
    using BlueprintFlow.BlueprintReader;

    [BlueprintReader("DialogueSkeleton", true)]
    [CsvHeaderKey("Name")]
    public class DialogueBlueprint : GenericBlueprintReaderByRow<string, DialogueRecord>
    {
        
    }

    public class DialogueRecord
    {
        public string Name { get; set; }
        public string SkeletonData { get; set; }
        
        public string SpriteNormal { get; set; }
        public string SpriteWow { get; set; }
    }
}