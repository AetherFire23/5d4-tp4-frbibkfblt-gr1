using System.Collections.Generic;
using Knight.Pure;

namespace ItemInteractions
{
    public class ReagentStats
    {
        public List<KnightAfflictionTypes> Cures { get; set; } = new List<KnightAfflictionTypes>();
        public List<KnightAfflictionTypes> Inflicts { get; set; } = new List<KnightAfflictionTypes>();
        public List<KnightAfflictionTypes> Prevents { get; set; } = new List<KnightAfflictionTypes>();
        public List<KnightAfflictionTypes> Persists { get; set; } = new List<KnightAfflictionTypes>();
    }
}