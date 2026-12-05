using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Knight.Pure;
using UI_Scripts;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    const float fadeTime = 0.5f;

    public CanvasGroup BlackScreen { get; private set; }
    public static GameManager Instance { get; private set; }

    public GameState State { get; private set; }

    public bool Victory { get; private set; }
    public List<KnightAfflictionTypes> RemainingAfflictions { get; private set; } = new();

    //Constructs the black screen behind the endgame scenes outcomes (win = credits roll and lose = defeat message)
    //built this way to start avoiding scene edits that create merge conflcits
    void Awake()
    {
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;

        BlackScreen = gameObject.AddComponent<CanvasGroup>();
        BlackScreen.alpha = 0f;
        BlackScreen.blocksRaycasts = false;

        Image black = new GameObject("BlackScreen").AddComponent<Image>();
        black.transform.SetParent(transform, false);
        black.color = Color.black;
        black.rectTransform.anchorMin = Vector2.zero;
        black.rectTransform.anchorMax = Vector2.one;
        black.rectTransform.offsetMin = Vector2.zero;
        black.rectTransform.offsetMax = Vector2.zero;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    //important to use unscaled time, otherwise pausing stops the shader's movement
    void Update()
    {
        Shader.SetGlobalFloat("_UnscaledTime", Time.unscaledTime);
    }

    public event Action<GameState> OnStateChanged;

    //cet attribut là load le gamemanager et le gere en statique peu importe on load quelle scène dans l'editor
    //personne a besoin de modifier sa scene pour avoir un gameManager, byebye mergeConflict
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Create()
    {
        GameObject managerObject = new GameObject("GameManager");
        DontDestroyOnLoad(managerObject);
        Instance = managerObject.AddComponent<GameManager>();
    }

    //check le state sauf si on est dans une scène additive (la knight scene de fred)
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode == LoadSceneMode.Additive) return;

        if (scene.name == "MainScene") SetState(GameState.Playing);
        else if (scene.name == "EndgameScene") SetState(GameState.Ending);
        else SetState(GameState.Menu);
    }

    //is this react? change ce que j'ai à changer, timescale, état de la souris, etc. et trigger les listeners
    void SetState(GameState state)
    {
        State = state;

        Time.timeScale = state == GameState.Paused ? 0f : 1f;

        bool playing = state == GameState.Playing;
        Cursor.lockState = playing ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !playing;

        OnStateChanged?.Invoke(state);
    }

    //if game is unpaused, pasue it
    public void Pause()
    {
        if (State == GameState.Playing) SetState(GameState.Paused);
    }

    //if game is paused, unpause it
    public void Resume()
    {
        if (State == GameState.Paused) SetState(GameState.Playing);
    }

    //fades out current scene, unloads it, loads the main menu, and fades it in
    public void GoToMenu()
    {
        StartCoroutine(FadeAndLoad("Scenes/MainMenu"));
    }

    //fades out current scene, unloads it, loads the main scene, and fades it in
    public void StartGame()
    {
        StartCoroutine(FadeAndLoad("Scenes/MainScene"));
    }

    //shuts down the game
    public void ExitApp()
    {
        Application.Quit();
    }

    //reads the knight,s state. remaining afflictions remains empty if afflictions are cured.
    //sets the state of the game as empty, then fades out current scene, unloads it, loads the endgame scene and 
    //fades it in
    public void EndGame(KnightState knight)
    {
        Debug.Log("SHOULD ENTER END GAME");
        Victory = knight.IsFullyCured;
        RemainingAfflictions = knight.Afflictions
            .Where(affliction => !affliction.IsCured)
            .Select(affliction => affliction.KnightAfflictionType)
            .ToList();

        SetState(GameState.Ending);
        StartCoroutine(FadeAndLoad("Scenes/EndgameScene"));
    }

    //through inspector when in game and selecting game manager, can trigger defeat
    [ContextMenu("Test Defeat")]
    void TestDefeat()
    {
        EndGame(new KnightState());
    }

    //through inspector when in game and selecting game manager, can trigger victory
    [ContextMenu("Test Victory")]
    void TestVictory()
    {
        KnightState knight = new KnightState();
        knight.Afflictions.ForEach(affliction => affliction.Cure());
        EndGame(knight);
    }

    /* receives a string path to a target scene
     * gameManager's code-drawn black screen starts blocking raycasts, prevents triggering other transitions or actions
     * calls successively, on each frame, the fade method to increase opacity until the blackscreen obscures the
     * current scene. then, loads the next scene, and
     * after a buffer time, reuses the same process, this time reducing opacity gradually, per frame, until the black
     * screen is hidden. disables raycasts at that point on the blackscreen.
     */
    IEnumerator FadeAndLoad(string scenePath)
    {
        BlackScreen.blocksRaycasts = true;
        yield return FadeHelper.Fade(BlackScreen, 1f, fadeTime);
        yield return SceneManager.LoadSceneAsync(scenePath);
        do yield return null;
        while (Time.unscaledDeltaTime > 0.05f);
        yield return FadeHelper.Fade(BlackScreen, 0f, fadeTime);
        BlackScreen.blocksRaycasts = false;
    }
}