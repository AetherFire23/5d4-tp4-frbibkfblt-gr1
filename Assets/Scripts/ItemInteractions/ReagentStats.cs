using System.Collections.Generic;
using Knight.Pure;

namespace ItemInteractions
{
    public class ReagentStats
    {
        public List<KnightAfflictionTypes> Cures { get;  set; }
        public List<KnightAfflictionTypes> Inflicts { get;  set; }
        public List<KnightAfflictionTypes> Prevents { get;  set; }
        public List<KnightAfflictionTypes> Persists { get;  set; }
    }
}