using System;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

namespace Narration
{
    /// <summary>
    /// Determines that a GameObject can emit narrative text on the screen via a specific Canvas panel.   
    /// </summary>
    public class PaperNoteScript : MonoBehaviour
    {
        /// <summary>
        /// The text to show. 
        /// </summary>
        [FormerlySerializedAs("text")] [SerializeField]
        public string Text;

        private TextMeshProUGUI narrativePanel;

        public void Start()
        {
            this.narrativePanel = GameObject.FindGameObjectWithTag("NarrativeText").GetComponent<TextMeshProUGUI>();
        }

        /// <summary>
        /// Shows the panel with the text on this script.  
        /// </summary> 
        /// <param name="collision"></param>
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
        
        /// <summary>
        /// Opposite of OnTriggerEnter
        /// </summary>
        /// <param name="collision"></param>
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