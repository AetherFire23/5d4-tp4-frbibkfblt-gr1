using System.Linq;
using Knight.Pure;
using SaveSystem;
using UnityEngine;

/**
 * Main script for the knight statuses.
 * tracks the knight's statuses and has triggers
 */
public class KnightRegionScript : MonoBehaviour
{
    [SerializeField] private AudioClip _audioClip;
    [SerializeField] private AudioSource _source;
    [SerializeField] private ParticleSystem fireParticles;
    [SerializeField] private Animator knightAnimator;
    [SerializeField] private Material healthMaterial;
    [SerializeField] private SkinnedMeshRenderer _skinnedMeshRenderer;

    private BirdInventory birdInventory;
    public KnightState Knight { get; set; } = new KnightState();

    public void Awake()
    {
        // There was an order of execution issue with scene loading and the save system.
        // The save system requires the Knight scene to be loaded BEFORE calling the LoadData() method. 
        // But the Load Data method was called BEFORE the knight scene was loaded. 
        // The KnightScene loads only after the MainScene has finished loading.  
        // Therefore, the knight scene must register its on instance to the save system and inform the SceneLoadedListener
        // that it has loaded. 
        // Otherwise, there will be bugs in loading a game due to the Knight Scene not existing yet.
        Persistance.RegisterKnightRegion(this);
        SceneLoadedListener sceneLoadedLister = FindFirstObjectByType<SceneLoadedListener>();
        
        // Will trigger the actual loading of the saves. 
        sceneLoadedLister.IsKnightSceneLoaded = true;
        sceneLoadedLister.LoadData();

        // Attach the events (end game) that must happen when a game finishes. 
        Knight.TriggerOnKnightFullyCured += GameManager.Instance.EndGame;
        Knight.TriggerOnKnightDeath += GameManager.Instance.EndGame;

        // Binds the UI to the knight statuses updates.  
        KnightStatusPanel statusPanel = FindFirstObjectByType<KnightStatusPanel>();
        statusPanel.SubscribeToAfflictionUpdates();
        
        // If not called, the Knight's statuses are not called. 
        this.Knight.Refresh();
    }

    public void Start()
    {
        birdInventory = FindAnyObjectByType<BirdInventory>();
    }

    public void OnCollisionEnter(Collision collision)
    {
        FoodManager? foodManager = collision.gameObject.GetComponent<FoodManager>();
        if (foodManager is null)
        {
            return;
        }

        this.birdInventory.StopGrabbing();
        
        Knight.ReceiveReagent(foodManager.Reagent);
        knightAnimator.SetBool("isTakingPill", true);
        Invoke("OnEndAnimation", 2);
        fireParticles.Play();
        _source.PlayOneShot(_audioClip);
        Destroy(foodManager.gameObject);


        // Gives a reddish hue to the knight's material when its health is lowered due to a bad item.  
        var healthMat = _skinnedMeshRenderer.materials.First(x => x.name == "HealthShader2 (Instance)");
        healthMat.SetFloat("_health", KnightState.MAX_HEALTH - Knight.Health);
    }

    public void OnEndAnimation()
    {
        knightAnimator.SetBool("isTakingPill", false);
    }
}