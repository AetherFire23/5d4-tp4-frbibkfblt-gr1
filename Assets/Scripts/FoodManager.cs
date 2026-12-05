using System;
using System.Collections.Generic;
using ItemInteractions;
using Knight.Pure;
using SaveSystem;
using UnityEngine;

/**
 * Item to place on a food / Reagent.
 * Determines the effect it has on the Knight.
 */
public class FoodManager : MonoBehaviour
{
    private Rigidbody rb;

    // Position relative to the Bird when an item is grabbed (lower currently)
    private Vector3 FORWARD_GRAB = new Vector3(0, 0, -0.2f);

    // Drop height of the reagent. A little higher than the bird to prevent clipping through the map 
    private Vector3 DROP_HIGHER = new Vector3(0, 1, 0);

    // The reagent's name. A design error made it so that i need another Getter => to get the name from an external script. Whoops.
    // Refactoring may cause bugs due to inspector dependencies :) 
    [SerializeField] private string name;
    public string FoodName => name;
    
    [SerializeField] private List<KnightAfflictionTypes> cures;
    [SerializeField] private List<KnightAfflictionTypes> inflicts;
    [SerializeField] private List<KnightAfflictionTypes> prevents;
    [SerializeField] private List<KnightAfflictionTypes> persists;

    public Reagent Reagent;
    public float sizeMultiplier = 1.2f;
    [NonSerialized] public string Id;

    private void Awake()
    {
        this.Reagent = new Reagent(this.name, cures, inflicts, prevents, persists);
        Id = gameObject.name;
    }

    void Start()
    {
        AllItemsManager.instance.RegisterItem(gameObject);
        rb = GetComponent<Rigidbody>();
    }

    public bool IsGrabbed { get; set; } = false;

    public void AttachItem(Transform oiseau)
    {
        IsGrabbed = true;
        transform.SetParent(oiseau);
        transform.rotation = Quaternion.identity; // Make it stand upright 
        transform.localPosition = FORWARD_GRAB; // Make it below the bird. 
        Debug.Log("LOCAL POSITION OF FUCKING IETM" + transform.localPosition);
        rb.constraints = RigidbodyConstraints.FreezeAll; // Have it not react to physics.
        GetComponent<Collider>().enabled = false;
        transform.localScale /= sizeMultiplier; // Have it smaller
    }

    
    /// <summary>
    /// Opposite of AttachItem. 
    /// </summary>
    public void DetachItem()
    {
        IsGrabbed = false;
        transform.SetParent(null);
        rb.constraints = RigidbodyConstraints.None;
        transform.Translate(DROP_HIGHER, Space.World);
        GetComponent<Collider>().enabled = true;
        transform.localScale *= sizeMultiplier;
    }

    public ObjectData GetObjectData()
    {
        return new FoodObjectData(
            transform,
            cures,
            inflicts,
            prevents,
            persists,
            name,
            Id
        );
    }

    public class FoodObjectData : ObjectData
    {
        public string name;
        public List<KnightAfflictionTypes> cures;
        public List<KnightAfflictionTypes> inflicts;
        public List<KnightAfflictionTypes> prevents;
        public List<KnightAfflictionTypes> persists;

        public FoodObjectData(Transform transform,
            List<KnightAfflictionTypes> cures,
            List<KnightAfflictionTypes> inflicts,
            List<KnightAfflictionTypes> prevents,
            List<KnightAfflictionTypes> persists,
            string name,
            string id
        ) : base(transform)
        {
            this.cures = cures;
            this.inflicts = inflicts;
            this.prevents = prevents;
            this.persists = persists;
            this.name = name;
            Id = id;
        }
    }

    public void UpdateReagentStats(ReagentStats newReagentStats)
    {
        // Updater le script
        this.cures = newReagentStats.Cures;
        this.inflicts = newReagentStats.Inflicts;
        this.prevents = newReagentStats.Prevents;
        this.persists = newReagentStats.Persists;

        // Updater le modele en-dessous
        this.Reagent.Cures = newReagentStats.Cures;
        this.Reagent.Inflictions = newReagentStats.Inflicts;
        this.Reagent.Preventions = newReagentStats.Prevents;
        this.Reagent.Persistences = newReagentStats.Persists;
    }
}