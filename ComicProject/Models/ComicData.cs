namespace ComicProject.Models;

public class ComicData
{
    public static List<ComicPage> Pages = new()
    {
        new ComicPage()
        {
            PageNumber = 0, Chapter = 1, ImagePath = "comicPages/cover.webp"
        },
        new ComicPage()
        {
            PageNumber = 1, Chapter = 1, ImagePath = "comicPages/page-001.webp",
            SoundZones = new List<SoundZone> { new SoundZone { SoundPath = "comicSounds/...", Top = 55, Left = 5, Width = 90, Height = 40, IconTop = 25, IconLeft = 90 } }
        },
        new ComicPage()
        {
            PageNumber = 2, Chapter = 1, ImagePath = "comicPages/page-002.webp",
        },
        new ComicPage()
        {
            PageNumber = 3, Chapter = 1, ImagePath = "comicPages/page-003.webp",
            SoundZones = new List<SoundZone> { new SoundZone { SoundPath = "comicSounds/...", Top = 55, Left = 5, Width = 90, Height = 40, IconTop = 32, IconLeft = 90 }}
        },
        new ComicPage()
        {
            PageNumber = 4, Chapter = 1, ImagePath = "comicPages/page-004.webp",
        },
        new ComicPage()
        {
            PageNumber = 5, Chapter = 1, ImagePath = "comicPages/page-005.webp",
        },
        new ComicPage()
        {
            PageNumber = 6, Chapter = 1, ImagePath = "comicPages/page-006.webp",
            SoundZones = new List<SoundZone> { new SoundZone { SoundPath = "comicSounds/...", Top = 55, Left = 5, Width = 90, Height = 40, IconTop = 47, IconLeft = 90 }}
        },
        new ComicPage()
        {
            PageNumber = 7, Chapter = 1, ImagePath = "comicPages/page-007.webp",
        },
        new ComicPage()
        {
            PageNumber = 8, Chapter = 2, ImagePath = "comicPages/cover-besides-pages.webp",
        },
        new ComicPage()
        {
            PageNumber = 9, Chapter = 2, ImagePath = "comicPages/page-008.webp",
        },
        new ComicPage()
        {
            PageNumber = 10, Chapter = 2, ImagePath = "comicPages/page-009.webp",
        },
        new ComicPage()
        {
            PageNumber = 11, Chapter = 2, ImagePath = "comicPages/page-010.webp",
            SoundZones = new List<SoundZone> { new SoundZone { SoundPath = "comicSounds/...", Top = 55, Left = 5, Width = 90, Height = 40, IconTop = 29, IconLeft = 90 }}
        },
        new ComicPage()
        {
            PageNumber = 12, Chapter = 2, ImagePath = "comicPages/page-011.webp",
        },
        new ComicPage()
        {
            PageNumber = 13, Chapter = 2, ImagePath = "comicPages/page-012.webp",
        },
        new ComicPage()
        {
            PageNumber = 14, Chapter = 2, ImagePath = "comicPages/page-013.webp",
        }
    };
}