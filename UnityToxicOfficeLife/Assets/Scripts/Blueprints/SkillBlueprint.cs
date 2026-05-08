namespace TheOneStudio.HyperCasual.Blueprints
{
    using BlueprintFlow.BlueprintReader;

    [BlueprintReader("Skill", true)]
    [CsvHeaderKey("Level")]
    public class SkillBlueprint : GenericBlueprintReaderByRow<int, SkillSystemRecord>
    {
        
    }

    public class SkillSystemRecord
    {
        public int Level { get; set; }
        public float Speed { get; set; }
        public float TimeGossip { get; set; }
        public int PriceSpeed { get; set; }
        public int PriceTimeGossip { get; set; }
    }
}