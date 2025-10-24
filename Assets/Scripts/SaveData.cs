using System;
using System.Collections.Generic;

[Serializable]
public class SaveData
{
    public bool[] normalAchievements;

    public SaveData()
    {
        normalAchievements = new bool[15]; // 15 normales
    }
}

