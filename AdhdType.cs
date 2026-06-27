namespace ProjektADHD;

public class AdhdType
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string ImagePath { get; set; } = "";
    public string ImageAlt { get; set; } = "";

    public static AdhdType[] Defaults =>
    [
        new() { Title = "Nieuważny",    Description = "Cisza pełna myśli. Trudność w filtrowaniu bodźców i częste odpływanie od rzeczywistości.", ImagePath = "img/nieuwazny.png",    ImageAlt = "Typ Nieuważny" },
        new() { Title = "Nadpobudliwy", Description = "Energia bez hamulców. Manifestuje się jako fizyczny ruch lub nieustanna gonitwa myśli.",    ImagePath = "img/nadpobudliwy.png", ImageAlt = "Typ Nadpobudliwy" },
        new() { Title = "Mieszany",     Description = "Pełne spektrum. Dynamiczne połączenie rozproszonej uwagi z wysoką potrzebą stymulacji.",    ImagePath = "img/mieszany.png",    ImageAlt = "Typ Mieszany" }
    ];
}
