using Knight;

namespace SaveSystem
{
    public class SavePreview: ObjectData
    {
        public string DisplayName { get; set; }

        public SavePreview(KnightRegionSave knightRegionSave)
        {
            DisplayName = string.Join(",", knightRegionSave.KnightState.Afflictions);
        }
    }
}