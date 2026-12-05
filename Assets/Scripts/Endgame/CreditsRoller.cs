using UnityEngine;

namespace Endgame
{
    public class CreditsRoller : MonoBehaviour
    {
        [SerializeField] private GameObject knight;
        [SerializeField] private GameObject bird;
        [SerializeField] private GameObject birdAlone;

        //if victory flag on, remove the lone bird intended for defeat cutscene
        //otherwise, defeat the united pair inteded for the victory cutscene
        void Start()
        {
            if (GameManager.Instance.Victory)
            {
                Destroy(birdAlone);
            }
            else
            {
                Destroy(knight);
                Destroy(bird);
            }
        }
    }
}