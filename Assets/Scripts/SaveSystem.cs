using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;
public static class SaveSystem 
{
    public static void SaveGame(SaveData data)
    {
        string path = Application.persistentDataPath + "/datos.uwu";
        BinaryFormatter formatter = new BinaryFormatter();

        FileStream stream = new FileStream(path, FileMode.Create);   

        formatter.Serialize(stream, data);
        stream.Close();

    }

    public static SaveData LoadGame()
    {
        string path = Application.persistentDataPath + "/datos.uwu";
        if (File.Exists(path))
        {
            BinaryFormatter formatter = new BinaryFormatter();
            FileStream stream = new FileStream(path, FileMode.Open);

            SaveData data = formatter.Deserialize(stream) as SaveData;
            stream.Close();

            return data;
        }
        else
        {
            return new SaveData();
        }
    }

    public static void DeleteSaveFile()
    {
        string path = Application.persistentDataPath + "/datos.uwu";
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }

}
