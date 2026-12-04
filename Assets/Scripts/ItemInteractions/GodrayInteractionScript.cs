using System;
using System.Collections.Generic;
using Knight.Pure;
using UnityEngine;

namespace ItemInteractions
{
    public class GodrayInteractionScript : MonoBehaviour
    {
        [SerializeField] private float godrayMovespeed;
        public void Update()
        {
            this.transform.Translate(Vector3.up * Time.deltaTime * godrayMovespeed);
        }

        public void OnTriggerExit(Collider other)
        {
            FoodManager foodManager = other.GetComponent<FoodManager>();

            if (foodManager is null)
            {
                return;
            }

            if (foodManager.FoodName != "CatholicBook")
            {
                return;
            }

            if (foodManager.IsGrabbed)
            {
                return;
            }

            var reagentStats = new ReagentStats()
            {
                Inflicts = new List<KnightAfflictionTypes>() { KnightAfflictionTypes.Curse }
            };
        
            Debug.Log("Updated catholic book ! ");
            foodManager.UpdateReagentStats(reagentStats);
        }
    }
}