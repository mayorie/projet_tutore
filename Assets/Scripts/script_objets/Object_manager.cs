using System.Collections.Generic;
using UnityEngine;
using System.IO;

[System.Serializable]
public class CollectibleData
{
    public string name;
    public bool collected;
}

[System.Serializable]
public class CollectibleList
{
    public List<CollectibleData> objects;
}

public class Object_manager : MonoBehaviour
{
    public static Object_manager Instance;
    public List<CollectibleData> objects = new List<CollectibleData>();
    string savePath;

    private void Awake()
    {
        savePath = Path.Combine(Application.persistentDataPath, "objects_save.json");

        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        LoadData();
    }

    void SaveToJson()
    {
        CollectibleList data = new CollectibleList();
        data.objects = objects;

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);

        Debug.Log("Sauvegarde JSON écrite : " + savePath);
    }

    void LoadData()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            CollectibleList data = JsonUtility.FromJson<CollectibleList>(json);
            objects = data.objects;
        }
        else
        {
            TextAsset baseJson = Resources.Load<TextAsset>("objects_data");
            CollectibleList data = JsonUtility.FromJson<CollectibleList>(baseJson.text);
            objects = data.objects;

            SaveToJson(); // crée la save initiale
        }
    }


    public void Collect(int pickupID)
    {
        if (pickupID < 0 || pickupID >= objects.Count)
            return;

        objects[pickupID].collected = true;
        Debug.Log(objects[pickupID].name + " récupéré !");

        SaveToJson();
    }
}
