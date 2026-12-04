using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mime;
using Knight;
using Newtonsoft.Json;
using UnityEngine;
using Object = System.Object;

namespace SaveSystem
{
    public class GameLoader
    {
        public List<ObjectData> GetItemsFromSave(string dirName)
        {
            return GetObjectDatasFromFile<ObjectData>(dirName, "food_items.json");
        }

        public ObjectData GetPlayerDataFromSave(string dirName)
        {
            return GetObjectDatasFromFile<ObjectData>(dirName, "player.json").First();
        }

        public KnightRegionSave GetKnightRegionSave(string dirname)
        {
            KnightRegionSave obj =
                (KnightRegionSave)GetObjectDatasFromFile<KnightRegionSave>(dirname, "knight_status.json").First();
            return obj;
        }

        /// <summary>
        /// Reads the object data from a save file formatted in json
        /// </summary>
        /// <param name="dirName">savename</param>
        /// <param name="save">savefile name (E.g. player.json)</param>
        /// <typeparam name="T">type of the objectData</typeparam>
        /// <returns>A list of object data, empty list if none</returns>
        private List<ObjectData> GetObjectDatasFromFile<T>(string dirName, string save) where T : ObjectData
        {
            String jsonString = File.ReadAllText(Path.Combine(Application.persistentDataPath, dirName, save));
            AllObjectData<T> objectDatas = JsonConvert.DeserializeObject<AllObjectData<T>>(jsonString);
            return new List<ObjectData>(objectDatas.objectDatas);
        }

        /// <summary>
        /// Checks if a save exists
        /// </summary>
        /// <param name="dirName">the directory of the save (savename)</param>
        /// <returns>true if the save exists</returns>
        public bool SaveExists(string dirName)
        {
            return Directory.Exists(Path.Combine(Application.persistentDataPath, dirName));
        }

        public SavePreview GetSavePreview(string dirName)
        {
            KnightRegionSave save = GetKnightRegionSave(dirName);
            return new SavePreview(save);
        }
    }
}