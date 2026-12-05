using System;
using System.Collections.Generic;

namespace Knight.Pure
{
    /**
     * The Knight's state. Tries to
     */
    [Serializable]
    public class KnightState
    {
        /// <summary>
        /// Constant for determining Health. Sadly cannot be set in Editor due to weird timing issues with the order
        /// of Script / scene loading. 
        /// </summary>
        public const int MAX_HEALTH = 3;

        public delegate void OnKnightDeath(KnightState knightState);
        /// <summary>
        /// Event that triggers when the Knight reaches 0 Health.
        /// </summary>
        public event OnKnightDeath TriggerOnKnightDeath;

        public delegate void OnKnightFullyCured(KnightState knightState);

        public event OnKnightFullyCured TriggerOnKnightFullyCured;

        public int Health { get; set; }
        public KnightAffliction Hunger { get; set; } = new(KnightAfflictionTypes.Hunger);
        public KnightAffliction Poison { get; set; } = new(KnightAfflictionTypes.Poison);
        public KnightAffliction Bleeding { get; set; } = new(KnightAfflictionTypes.Bleeding);
        public KnightAffliction Curse { get; set; } = new(KnightAfflictionTypes.Curse);

        public List<KnightAffliction> Afflictions => new List<KnightAffliction>()
            { Hunger, Poison, Bleeding, Curse };

        /// <summary>
        /// When all afflictions are cured 
        /// </summary>
        public bool IsFullyCured => Afflictions.TrueForAll(x => x.IsCured);
        
        /// <summary>
        /// When all affilicted are NOT cured. 
        /// </summary>
        public bool IsAllAfflicted => Afflictions.TrueForAll(x => !x.IsCured);
        
        /// <summary>
        /// When Health == 0
        /// </summary>
        public bool IsDead => Health == 0;


        public KnightState()
        {
            this.Health = MAX_HEALTH;
        }

        /// <summary>
        /// Causes the knight's statuses to change.
        /// Will kill the knight if health is equal to zero and will Trigger OnKnightDeath or
        /// TriggerOnKnightFullyCured . 
        /// </summary>
        /// <param name="reagent"></param>
        /// <exception cref="Exception"></exception>
        public void ReceiveReagent(Reagent reagent)
        {
            if (IsFullyCured || IsDead)
            {
                throw new Exception(
                    $"Inconsistent function call. Knight is either fully cured or dead ({IsFullyCured},{IsDead}). ");
            }

            reagent.ApplyEffect(this);

            // Lose health every time you give a reagent to the knight, but he still has all afflictions uncured. 
            // Can happen when afflictions are Persistent. 
            if (IsAllAfflicted)
            {
                Health--;
            }

            if (IsDead)
            {
                TriggerOnKnightDeath?.Invoke(this);
            }

            if (IsFullyCured)
            {
                TriggerOnKnightFullyCured?.Invoke(this);
            }
        }

        /**
         * Invokes all KnightAffliction's events in order.
         * Used notable to force refresh a stale UI (ie. loading a game save)
         */
        public void Refresh()
        {
            foreach (var knightAffliction in this.Afflictions)
            {
                knightAffliction.Refresh();
            }
        }
    }
}