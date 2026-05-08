using UnityEngine;
using Yarn.Unity;

public class SaveSystem : MonoBehaviour
{
    public Transform player;
    public InMemoryVariableStorage yarnStorage;

    [Header("Yarn Variables To Save")]
    public string[] floatVars;
    public string[] stringVars;
    public string[] boolVars;

    public static int ActiveSlot = -1;

    // ================= SAVE =================
    public void Save(int slot)
    {
        ActiveSlot = slot;

        // Save position
        PlayerPrefs.SetFloat($"S{slot}_PX", player.position.x);
        PlayerPrefs.SetFloat($"S{slot}_PY", player.position.y);
        PlayerPrefs.SetFloat($"S{slot}_PZ", player.position.z);

        // Save Yarn variables
        foreach (var v in floatVars)
            if (yarnStorage.TryGetValue(v, out float f))
                PlayerPrefs.SetFloat($"S{slot}_F_{v}", f);

        foreach (var v in stringVars)
            if (yarnStorage.TryGetValue(v, out string s))
                PlayerPrefs.SetString($"S{slot}_S_{v}", s);

        foreach (var v in boolVars)
            if (yarnStorage.TryGetValue(v, out bool b))
                PlayerPrefs.SetInt($"S{slot}_B_{v}", b ? 1 : 0);

        PlayerPrefs.SetInt($"S{slot}_Exists", 1);
        PlayerPrefs.Save();

        Debug.Log("Saved slot " + slot);
    }

    // ================= LOAD =================
    public void Load(int slot)
    {
        if (!SlotExists(slot))
        {
            Debug.Log("Slot empty.");
            return;
        }

        ActiveSlot = slot;

        // Load position
        float x = PlayerPrefs.GetFloat($"S{slot}_PX");
        float y = PlayerPrefs.GetFloat($"S{slot}_PY");
        float z = PlayerPrefs.GetFloat($"S{slot}_PZ");
        player.position = new Vector3(x, y, z);

        // Load Yarn variables
        foreach (var v in floatVars)
            if (PlayerPrefs.HasKey($"S{slot}_F_{v}"))
                yarnStorage.SetValue(v, PlayerPrefs.GetFloat($"S{slot}_F_{v}"));

        foreach (var v in stringVars)
            if (PlayerPrefs.HasKey($"S{slot}_S_{v}"))
                yarnStorage.SetValue(v, PlayerPrefs.GetString($"S{slot}_S_{v}"));

        foreach (var v in boolVars)
            if (PlayerPrefs.HasKey($"S{slot}_B_{v}"))
                yarnStorage.SetValue(v, PlayerPrefs.GetInt($"S{slot}_B_{v}") == 1);

        Debug.Log("Loaded slot " + slot);
    }

    public bool SlotExists(int slot)
    {
        return PlayerPrefs.HasKey($"S{slot}_Exists");
    }
}
