using SaveSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI_Scripts
{
    public class SaveMenu: MonoBehaviour
    {
        public Button saveSlot1;
        public Button saveSlot2;
        public Button saveSlot3;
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
            bool save1Exists = Persistance.SaveExists($"save1");
            bool save2Exists = Persistance.SaveExists($"save2");
            bool save3Exists = Persistance.SaveExists($"save3");
            if (save1Exists)
            {
                EnableSaveSlot(saveSlot1, "save1");
            }
            if (save2Exists)
            {
                EnableSaveSlot(saveSlot2, "save2");
            }
            if (save3Exists)
            {
                EnableSaveSlot(saveSlot3, "save3");
            }

        }

        private void EnableSaveSlot(Button saveSlot, string saveSlotName)
        {
            saveSlot.GetComponentInChildren<TextMeshProUGUI>().text = saveSlotName;
        }

        public void Back()
        {
            parentPanel.GetComponent<MonoBehaviour>().StartCoroutine(FadeHelper.SwitchPanels(gameObject, backPanel));
        }
    }
}