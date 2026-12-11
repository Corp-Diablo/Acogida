namespace Acogida.Models;
public class FrutaInfo
{
    public string Nombre { get; set; } = "";
    public string Imagen { get; set; } = "";

    public string Origen { get; set; } = "";
    public List<string> PaisesOrigen { get; set; } = new();

    public string TemporadaCultivo { get; set; } = "";
    public string TemporadaRecoleccion { get; set; } = "";

    public string Color { get; set; } = "";
    public string Conservacion { get; set; } = "";

    public List<string> Beneficios { get; set; } = new();

    public string TraduccionCatalan { get; set; } = "";
    public string TraduccionIngles { get; set; } = "";
    public string TraduccionArabe { get; set; } = "";

    public string Ejemplo { get; set; } = "";

  
    private readonly List<FrutaInfo> frutas =
    [
        new()
    {
        Nombre = "Manzana",
        Imagen = "/img/Alimentos/Comida/manzana.png",

        Origen = "Asia Central",

        PaisesOrigen =
        [
            "España",
            "Francia",
            "Italia",
            "Polonia"
        ],

        TemporadaCultivo = "Primavera y verano",
        TemporadaRecoleccion = "Finales de verano y otoño",

        Color = "Rojo, verde o amarillo",
        Conservacion = "Nevera",

        Beneficios =
        [
            "Rica en fibra",
            "Contiene vitamina C",
            "Ayuda a la digestión"
        ],

        TraduccionCatalan = "Poma",
        TraduccionIngles = "Apple",
        TraduccionArabe = "تفاحة",

        Ejemplo = "Quiero comprar manzanas."
    },

    new()
    {
        Nombre = "Naranja",
        Imagen = "/img/Alimentos/Comida/naranja.png",

        Origen = "Asia",

        PaisesOrigen =
        [
            "España",
            "Marruecos",
            "Egipto",
            "Turquía"
        ],

        TemporadaCultivo = "Primavera y verano",
        TemporadaRecoleccion = "Otoño e invierno",

        Color = "Naranja",
        Conservacion = "Lugar fresco",

        Beneficios =
        [
            "Rica en vitamina C",
            "Favorece las defensas",
            "Aporta hidratación"
        ],

        TraduccionCatalan = "Taronja",
        TraduccionIngles = "Orange",
        TraduccionArabe = "برتقال",

        Ejemplo = "Quiero comprar naranjas."
    }
    ];
    }