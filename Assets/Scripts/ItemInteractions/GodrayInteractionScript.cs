using System.Collections.Generic;
using Knight.Pure;
using Narration;
using TMPro;
using UnityEngine;

namespace ItemInteractions
{
    /**
     * There is a special godray in the map. It elevates slowly. When it's too far away from the book it's shining at, it becomes cursed.
     */
    public class GodrayInteractionScript : MonoBehaviour
    {
        [SerializeField] private float godrayMovespeed;
        [SerializeField] private PaperNoteScript godrayText;

        public void Update()
        {
            // Brings the Godray up
            this.transform.Translate(Vector3.up * Time.deltaTime * godrayMovespeed);
        }

        /**
         * When the Godray is elevated too high in the map, it leaves the book's collider
         * The evil church's darkness engulfs the Holy Book and makes it inflict Curse Damage.
         */
        public void OnTriggerExit(Collider other)
        {
            // Do not do anything if the collided object is not a food manager
            FoodManager foodManager = other.GetComponent<FoodManager>();

            if (foodManager is null)
            {
                return;
            }

            if (foodManager.FoodName != "CatholicBook")
            {
                return;
            }

            // Avoids inflicting the curse to the Catholic Book if the Bird took it ! 
            if (foodManager.IsGrabbed)
            {
                return;
            }


            // Make the book cursed 
            ReagentStats reagentStats = new ReagentStats()
            {
                Inflicts = new List<KnightAfflictionTypes>() { KnightAfflictionTypes.Curse }
            };

            foodManager.UpdateReagentStats(reagentStats);
            this.godrayText.Text = "La lumière a quitté ce lieu; si seulement vous étiez arrivés plus tôt. ";
            // Change the paper note script !
        }
    }
}