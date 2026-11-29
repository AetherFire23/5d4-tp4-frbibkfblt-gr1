using System.Collections.Generic;
using ItemInteractions;
using Knight.Pure;
using UnityEngine;

public class ItemTransformer : MonoBehaviour
{
    public string InteractibleItemName;

    [SerializeField] private List<KnightAfflictionTypes> cures;
    [SerializeField] private List<KnightAfflictionTypes> inflicts;
    [SerializeField] private List<KnightAfflictionTypes> prevents;
    [SerializeField] private List<KnightAfflictionTypes> persists;
    
    [SerializeField] private AudioClip audioClip;
    [SerializeField] private AudioSource audioSource;

    public void OnTriggerEnter(Collider other)
    {
        FoodManager foodManager = other.GetComponent<FoodManager>();

        if (foodManager is null)
        {
            Debug.Log("Not food manager");
            return;
        }

        bool isInteractibleItem = foodManager.Reagent.Name == InteractibleItemName;
        if (!isInteractibleItem)
        {
            Debug.Log("Not an interactible food manager");
            return;
        }

        OnInteracted(foodManager);
    }

    private void OnInteracted(FoodManager foodManager)
    {
        ReagentStats reagentStats = new ReagentStats
        {
            Cures = this.cures,
            Inflicts = this.inflicts,
            Prevents = this.prevents,
            Persists = this.persists
        };
        
        foodManager.UpdateReagentStats(reagentStats);
        
        this.audioSource.PlayOneShot(audioClip);

        // TODO: Jouer un son, quelque chose ? 
    }
}