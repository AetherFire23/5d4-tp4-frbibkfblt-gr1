using UnityEngine;
using UnityEngine.SceneManagement;

/**
 * Loads the knight scene.
 * The Knight is on a separate scene in order to work independently on both scenes.
 */
public class KnightSceneLoader : MonoBehaviour
{
    void Awake()
    {
        Scene knightScene = SceneManager.GetSceneByName("KnightScene");

        if (knightScene.IsValid())
        {
            // Already added to the scene. (used to be a debug log here)
        }
        else
        {
            SceneManager.LoadScene("KnightScene", LoadSceneMode.Additive);
        }
    }
}