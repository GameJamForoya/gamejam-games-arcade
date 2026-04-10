using System;

[Serializable]
public class GameEntry
{
    public string id;              // itch.io game ID (string)
    public string sourceId;        // Which IGameSource produced this entry, e.g. "itch", "ggj"
    public string title;
    public string description;
    public string shortDescription;
    public string coverImageUrl;
    public string author;
    public string jamName;
    public string itchUrl;
    public string downloadUrl;     // Direct URL to Windows .zip or .exe upload
    public long uploadId;          // itch.io upload ID for the Windows build
    public DownloadState state;
    public string localPath;       // Absolute path to downloaded exe/folder; null if not downloaded
    public DateTime? downloadedAt;
    public long fileSizeBytes;
}

public enum DownloadState
{
    NotDownloaded,
    Downloading,
    Downloaded,
    Error
}
