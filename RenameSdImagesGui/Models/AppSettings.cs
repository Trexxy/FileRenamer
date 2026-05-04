namespace RenameSdImagesGui.Models;

public class AppSettings
{
    public string LastFolder { get; set; } = string.Empty;
    public List<string> FolderHistory { get; set; } = [];
    public SortOrder LastSortOrder { get; set; } = SortOrder.Random;
    public bool LastDupeCheck { get; set; }
}
