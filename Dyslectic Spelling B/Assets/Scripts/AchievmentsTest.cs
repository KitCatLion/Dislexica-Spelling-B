using UnityEngine;

public class AchievmentsTest : MonoBehaviour
{
    public string id;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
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

    // Update is called once per frame
    void Update()
    {
        
    }
    public void IsthisAchievementUnlocked()
    {
        var ach = new Steamworks.Data.Achievement(id);
        Debug.Log($"Achievement {id} status: " + ach.State);
    }
    public void UnlockAchievement()
    {
        var ach = new Steamworks.Data.Achievement(id);
        ach.Trigger(true);
        Debug.Log($"Achievement {id} status: " + ach.State);
    }
    public void ClearAchievement()
    {
        var ach = new Steamworks.Data.Achievement(id);
        ach.Clear();
        Debug.Log($"Achievement {id} status: " + ach.State);
    }
}
