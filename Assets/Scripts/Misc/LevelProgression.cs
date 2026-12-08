using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Small campaign helper for a ten-level, hand-authored campaign.</summary>
public class LevelProgression : MonoBehaviour
{
    public const int CampaignLength = 10;
    const string LevelKey = "GLOOMBOUND_LEVEL";
    public int CurrentLevel => Mathf.Clamp(PlayerPrefs.GetInt(LevelKey, 1), 1, CampaignLength);

    public void CompleteCurrentLevel()
    {
        int next = CurrentLevel + 1;
        if (next > CampaignLength)
        {
            PlayerPrefs.SetInt(LevelKey, 1);
            PlayerPrefs.Save();
            Debug.Log("GLOOMBOUND campaign complete!");
            return;
        }

        PlayerPrefs.SetInt(LevelKey, next);
        PlayerPrefs.Save();
        Debug.Log("Next campaign level: " + next + ". Add its scene to Build Profiles and load it here.");
    }

    public void ResetCampaign()
    {
        PlayerPrefs.SetInt(LevelKey, 1);
        PlayerPrefs.Save();
    }
}
