using System.Linq;
using Knight.Pure;
using SaveSystem;
using UnityEngine;

public class KnightRegionScript : MonoBehaviour
{
    [SerializeField] private float maxHealth;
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
        Persistance.RegisterKnightRegion(this);
        SceneLoadedListener sceneLoadedLister = FindFirstObjectByType<SceneLoadedListener>();
        sceneLoadedLister.IsKnightSceneLoaded = true;
        sceneLoadedLister.LoadData();

        Knight.TriggerOnKnightFullyCured += GameManager.Instance.EndGame;
        Knight.TriggerOnKnightDeath += GameManager.Instance.EndGame;

        KnightStatusPanel statusPanel = FindFirstObjectByType<KnightStatusPanel>();
        statusPanel.SubscribeToAfflictionUpdates();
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


        var healthMat = _skinnedMeshRenderer.materials.First(x => x.name == "HealthShader2 (Instance)");
        healthMat.SetFloat("_health", maxHealth - Knight.Health);
    }

    public void OnEndAnimation()
    {
        knightAnimator.SetBool("isTakingPill", false);
    }
}