using Steamworks;
using System;
using UnityEngine;

public class  Achievments : MonoBehaviour
{
    public void StartAPI()
    {
        try
        {
            Steamworks.SteamClient.Init(5039390);
        }
        catch (System.Exception e)
        {
            Debug.LogException(e);
        }
    }
    public bool IsthisAchievementUnlocked(string id)
    {
        var ach = new Steamworks.Data.Achievement(id);
        return ach.State;
    }
    public void UnlockAchievement(string id)
    {
        var ach = new Steamworks.Data.Achievement(id);
        ach.Trigger(true);
    }
    public void ClearAchievementAlphaTest()
    {
        foreach (var a in SteamUserStats.Achievements)
        {
            Console.WriteLine($"{a.Name} ({a.State})");
            a.Clear();
        }
    }
    public void CloseAPI()
    {
        SteamClient.Shutdown();
    }
}
