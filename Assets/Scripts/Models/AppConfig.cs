using System;
using System.Collections.Generic;

[Serializable]
public class AppConfig
{
    public string itchApiKey = "";
    public List<string> jamIds = new List<string>();   // itch.io jam IDs to fetch
    public string itchUsername = "";                    // itch.io username/org to fetch games from
    public string downloadDirectory = "";               // Absolute path; defaults to ./cache next to exe
    public int attractModeTimeoutSeconds = 120;
    public bool kioskMode = false;                      // If true, hides Settings and prevents app exit
    public string windowTitle = "GameJam Føroyar Arcade";
}
