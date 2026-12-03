using SaveSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI_Scripts
{
    public class SaveMenu : MonoBehaviour
    {
        public Button saveSlot1;
        public Button saveSlot2;
        public Button saveSlot3;
        public static string Save1Name = "save1";
        public static string Save2Name = "save2";
        public static string Save3Name = "save3";
        public GameObject parentPanel;
        public GameObject backPanel;

        void Awake()
        {
            PopulateSaveMenu();
        }

        public void Save(string saveName)
        {
            SaveGame(saveName);
            PopulateSaveMenu();
        }

        public static void SaveGame(string saveName)
        {
            print("saving game");
            Persistance.ClearFoodItems();
            foreach (var foodManager in FindObjectsByType<FoodManager>(FindObjectsSortMode.None))
            {
                Persistance.RegisterFoodItem(foodManager.GetObjectData());
                Persistance.RegisterPlayerData(FindFirstObjectByType<NoclipPlayerController>().GetObjectData());
            }

            Persistance.Save(saveName);
        }

        public void PopulateSaveMenu()
        {
            PopulateButton(saveSlot1, Save1Name);
            PopulateButton(saveSlot2, Save2Name);
            PopulateButton(saveSlot3, Save3Name);
        }

        public void PopulateButton(Button saveSlot, string saveName)
        {
            if (Persistance.SaveExists(saveName))
            {
                SavePreview preview = Persistance.GetSavePreview(saveName);
                EnableSaveSlot(saveSlot, preview.DisplayName);                 
            }
        }

        private void EnableSaveSlot(Button saveSlot, string saveName)
        {
            saveSlot.GetComponentInChildren<TextMeshProUGUI>().text = saveName;
            saveSlot.GetComponentInChildren<TextMeshProUGUI>().raycastTarget = false;   
        }

        public void Back()
        {
            parentPanel.GetComponent<MonoBehaviour>().StartCoroutine(FadeHelper.SwitchPanels(gameObject, backPanel));
        }
    }
}