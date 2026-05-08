namespace TheOneStudio.HyperCasual.Blueprints
{
    using BlueprintFlow.BlueprintReader;

    [BlueprintReader("Chapter", true)]
    [CsvHeaderKey("ChapterId")]
    public class ChapterBlueprint : GenericBlueprintReaderByRow<int, ChapterRecord>
    {
    }

    public class ChapterRecord
    {
        public int                                ChapterId      { get; set; }
        public string                             ChapterAddress { get; set; }
        public BlueprintByRow<int, MissionRecord> MissionRecords { get; set; }
    }

    [CsvHeaderKey("MissionId")]
    public class MissionRecord
    {
        public int                                     MissionId    { get; set; }
        public string                                  MissionName  { get; set; }
        public bool                                    Option       { get; set; }
        public BlueprintByRow<int, MissionChildRecord> ChildRecords { get; set; }
    }

    [CsvHeaderKey("ChildId")]
    public class MissionChildRecord
    {
        public int    TargetId      { get; set; }
        public int    ChildId       { get; set; }
        public string GraphDialogue { get; set; }
        public string MiniGame      { get; set; }
        public string ActorName     { get; set; }
    }
}