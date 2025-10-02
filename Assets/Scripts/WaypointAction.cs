using UnityEngine;

public class WaypointAction : MonoBehaviour
{
    [Header("Should the robot stop and talk at this point?")]
    public bool shouldTalk = false;

    [Header("Talk text (display in UI)")]
    [TextArea(3, 5)]
    public string talkText = "This is the default talk text.";

    [Header("Option A: Drag an AudioClip here")]
    public AudioClip talkClip;

    [Header("Option B: Enter a wav file path (e.g. Resources/Audio/mysound.wav)")]
    public string talkFilePath;

    private AudioClip _loadedClip;

    /// <summary>
    /// Get the audio clip, either directly from Inspector or via WavUtility
    /// </summary>
    public AudioClip GetClip()
    {
        if (talkClip != null) return talkClip;

        if (_loadedClip == null && !string.IsNullOrEmpty(talkFilePath))
        {
            _loadedClip = WavUtility.ToAudioClip(talkFilePath);
            if (_loadedClip == null)
            {
                Debug.LogWarning($"[WaypointAction] Failed to load wav from {talkFilePath}");
            }
        }
        return _loadedClip;
    }

    /// <summary>
    /// Show choices when robot reaches this waypoint
    /// </summary>
    public void TriggerAction()
    {
        if (shouldTalk)
        {
            UIManager.ShowPrompt("Press 1 to listen\nPress 2 to skip");
        }
    }
}
