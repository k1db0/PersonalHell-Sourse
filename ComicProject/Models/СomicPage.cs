namespace ComicProject.Models;

public class SoundZone  
{
    public string SoundPath { get; set; }
    public double Top { get; set; }
    public double Left { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
    public double IconTop { get; set; }
    public double IconLeft { get; set; }
}

public class ComicPage
{
    public int PageNumber { get; set; }
    public int Chapter {get; set;}
    public string ImagePath { get; set; }
    public List<SoundZone> SoundZones { get; set; } = new();

}