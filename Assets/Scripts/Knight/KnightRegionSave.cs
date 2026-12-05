using System;
using Knight.Pure;
using SaveSystem;
using UnityEngine;

namespace Knight
{
    /**
     * Helper type to save the knight. The game save system required a certain Object shape that KnightState itself did not respect.  
     */
    [Serializable]
    public class KnightRegionSave : ObjectData
    {
    
        public KnightState KnightState { get; set; }

        
        public KnightRegionSave()
        {
        }

        public KnightRegionSave(Transform transform, string objectId, KnightState knightState) : base(transform.position, transform.rotation.eulerAngles, transform.localScale, objectId)
        {
            KnightState = knightState;
        }
    }
}