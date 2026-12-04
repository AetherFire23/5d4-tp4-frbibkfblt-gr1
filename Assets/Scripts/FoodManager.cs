using System;
using System.Collections.Generic;
using ItemInteractions;
using Knight.Pure;
using SaveSystem;
using UnityEngine;

public class FoodManager : MonoBehaviour
{
    private Rigidbody rb;

    private Vector3 FORWARD_GRAB = new Vector3(0, 0, -0.2f);
    private Vector3 DROP_HIGHER = new Vector3(0, 1, 0);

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
        transform.rotation = Quaternion.identity;
        transform.localPosition = FORWARD_GRAB;
        Debug.Log("LOCAL POSITION OF FUCKING IETM" + transform.localPosition);
        rb.constraints = RigidbodyConstraints.FreezeAll;
        GetComponent<Collider>().enabled = false;
        transform.localScale /= sizeMultiplier;
    }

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