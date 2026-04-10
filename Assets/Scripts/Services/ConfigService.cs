using System.IO;
using Newtonsoft.Json;
using UnityEngine;

public class ConfigService : MonoBehaviour
{
    public static ConfigService Instance { get; private set; }
    public AppConfig Config { get; private set; }

    private string _configPath;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Config lives next to the .exe in builds, or in Application.dataPath/../ in editor
        _configPath = Path.Combine(GetAppDirectory(), "config.json");
        Load();
    }

    public void Load()
    {
        if (File.Exists(_configPath))
        {
            var json = File.ReadAllText(_configPath);
            Config = JsonConvert.DeserializeObject<AppConfig>(json) ?? new AppConfig();
        }
        else
        {
            Config = new AppConfig();
            // Set sensible default download directory
            Config.downloadDirectory = Path.Combine(GetAppDirectory(), "cache");
            Save();
        }

        // Fall back to default download directory if the persisted value is empty —
        // avoids Directory.CreateDirectory("") throwing when an organiser hand-edits
        // config.json and leaves the field blank.
        if (string.IsNullOrWhiteSpace(Config.downloadDirectory))
            Config.downloadDirectory = Path.Combine(GetAppDirectory(), "cache");

        if (!Directory.Exists(Config.downloadDirectory))
            Directory.CreateDirectory(Config.downloadDirectory);
    }

    public void Save()
    {
        var json = JsonConvert.SerializeObject(Config, Formatting.Indented);
        File.WriteAllText(_configPath, json);
    }

    public static string GetAppDirectory()
    {
#if UNITY_EDITOR
        return Path.GetDirectoryName(Application.dataPath);
#else
        return Path.GetDirectoryName(System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName);
#endif
    }
}
