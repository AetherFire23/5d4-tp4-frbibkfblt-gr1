using System;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

namespace Narration
{
    public class PaperNoteScript : MonoBehaviour
    {
        [FormerlySerializedAs("text")] [SerializeField] public string Text;

        private TextMeshProUGUI narrativePanel;

        public void Awake()
        {
        }

        public void Start()
        {
            this.narrativePanel = GameObject.FindGameObjectWithTag("NarrativeText").GetComponent<TextMeshProUGUI>();
        }

        public void OnTriggerEnter(Collider collision)
        {
            NoclipPlayerController player = collision.gameObject.GetComponent<NoclipPlayerController>();
            if (player is null)
            {
                return;
            }

            this.narrativePanel.enabled = true;
            this.narrativePanel.text = this.Text;
        }

        public void OnTriggerExit(Collider collision)
        {
            NoclipPlayerController player = collision.gameObject.GetComponent<NoclipPlayerController>();
            if (player is null)
            {
                return;
            }

            this.narrativePanel.enabled = false;
            this.narrativePanel.text = "";
        }
    }
}