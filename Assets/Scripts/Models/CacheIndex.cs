using System;
using System.Collections.Generic;

[Serializable]
public class CacheIndex
{
    public Dictionary<string, CacheEntry> entries = new Dictionary<string, CacheEntry>();
}

[Serializable]
public class CacheEntry
{
    public string gameId;
    public string localPath;        // Path to the extracted game folder or .exe
    public string executablePath;   // Relative path to the .exe within localPath
    public DateTime downloadedAt;
    public long fileSizeBytes;
}
