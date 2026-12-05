using System;
using System.IO;
using SaveSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI_Scripts
{
    public class SaveMenu : MonoBehaviour
    {
        public static string Save1Name = "save1";
        public static string Save2Name = "save2";
        public static string Save3Name = "save3";
        public Button saveSlot1;
        public Button saveSlot2;
        public Button saveSlot3;
        public GameObject parentPanel;
        public GameObject backPanel;
        public bool loadMode;

        //when save menu is activated, builds the buttons
        void OnEnable()
        {
            PopulateSaveMenu();
        }

        public void Save(string saveName)
        {
            SaveGame(saveName);
            PopulateSaveMenu();
        }

        //gathers every food item and the player's data, registers them in persistance, then writes save files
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

        //called by slot button in load mode (arg set in inspector on buttons)
        //tells save system which save to load, then tells the game manager to start the game
        public void Load(int slot)
        {
            //blocks additional clicks when loading starts
            GetComponent<CanvasGroup>().interactable = false;

            SceneLoadedListener.loadFromSave = true;
            SceneLoadedListener.saveName = "save" + slot;
            GameManager.Instance.StartGame();
        }

        //true if at least one of the 3 slots has a save
        public static bool AnySaveExists()
        {
            return Persistance.SaveExists(Save1Name) || Persistance.SaveExists(Save2Name) ||
                   Persistance.SaveExists(Save3Name);
        }

        //returns name of newest save ore null if none
        //compares player json last write time
        public static string MostRecentSave()
        {
            string mostRecent = null;
            DateTime mostRecentTime = DateTime.MinValue;

            foreach (string saveName in new[] { Save1Name, Save2Name, Save3Name })
            {
                string file = Path.Combine(Application.persistentDataPath, saveName, "player.json");
                if (!File.Exists(file)) continue;

                DateTime time = File.GetLastWriteTime(file);
                if (time > mostRecentTime)
                {
                    mostRecentTime = time;
                    mostRecent = saveName;
                }
            }

            return mostRecent;
        }

        //builds each button wit hthe correct save data and name
        public void PopulateSaveMenu()
        {
            PopulateButton(saveSlot1, Save1Name);
            PopulateButton(saveSlot2, Save2Name);
            PopulateButton(saveSlot3, Save3Name);
        }

        //in load mode, empty slots are greyed out. occupied ones show the knight's afflictions
        public void PopulateButton(Button saveSlot, string saveName)
        {
            bool exists = Persistance.SaveExists(saveName);

            if (loadMode)
            {
                saveSlot.interactable = exists;
                saveSlot.GetComponentInChildren<TextMeshProUGUI>().alpha = exists ? 1f : 0.4f;
            }

            if (exists)
            {
                SavePreview preview = Persistance.GetSavePreview(saveName);
                EnableSaveSlot(saveSlot, preview.DisplayName);
            }
        }

        //writes the text on the buttons (save slots) and prevents text from capturing clicks
        private void EnableSaveSlot(Button saveSlot, string saveName)
        {
            saveSlot.GetComponentInChildren<TextMeshProUGUI>().text = saveName;
            saveSlot.GetComponentInChildren<TextMeshProUGUI>().raycastTarget = false;
        }

        //fades back to previous panel. runs on parentPanel in case this panel gets deactivated mid coroutine
        public void Back()
        {
            parentPanel.GetComponent<MonoBehaviour>().StartCoroutine(FadeHelper.SwitchPanels(gameObject, backPanel));
        }
    }
}