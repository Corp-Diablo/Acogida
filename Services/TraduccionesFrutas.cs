using System;
using System.Collections.Generic;

namespace Acogida.Services;

public static class TraduccionesFrutas
{
    // ==========================================
    // MODELO DE INFORMACIÓN DE CADA FRUTA
    // ==========================================

    private record Ficha(
        string Descripcion,
        string Origen,
        string Temporada,
        string Propiedades,
        string Conservacion
    );

    // ==========================================
    // TRADUCCIONES
    // Orden: Español, Catalán, Inglés, Árabe
    // ==========================================

    private static readonly Dictionary<string, Ficha[]> Datos = new()
    {
        // ======================================
        // MANZANA
        // ======================================

        ["Manzana"] =
        [
            new(
                "Fruta de sabor dulce o ácido, según la variedad.",
                "Asia central.",
                "Finales de verano y otoño.",
                "Aporta fibra, especialmente pectina, y pequeñas cantidades de vitamina C.",
                "Guardar en la nevera para prolongar su frescura."
            ),

            new(
                "Fruita de gust dolç o àcid, segons la varietat.",
                "Àsia central.",
                "Finals d'estiu i tardor.",
                "Aporta fibra, especialment pectina, i petites quantitats de vitamina C.",
                "Guardar a la nevera per prolongar-ne la frescor."
            ),

            new(
                "A fruit with a sweet or tart flavour, depending on the variety.",
                "Central Asia.",
                "Late summer and autumn.",
                "Provides fibre, especially pectin, and small amounts of vitamin C.",
                "Store in the refrigerator to keep it fresh longer."
            ),

            new(
                "فاكهة ذات مذاق حلو أو حامض حسب النوع.",
                "آسيا الوسطى.",
                "أواخر الصيف والخريف.",
                "تحتوي على الألياف، وخاصة البكتين، وكميات قليلة من فيتامين C.",
                "تُحفظ في الثلاجة للحفاظ على نضارتها مدة أطول."
            )
        ],

        // ======================================
        // NARANJA
        // ======================================

        ["Naranja"] =
        [
            new(
                "Cítrico de sabor dulce y ligeramente ácido.",
                "Asia.",
                "Otoño, invierno y primavera.",
                "Destaca por su contenido en vitamina C y aporta fibra cuando se consume entera.",
                "Guardar en un lugar fresco o en la nevera."
            ),

            new(
                "Cítric de gust dolç i lleugerament àcid.",
                "Àsia.",
                "Tardor, hivern i primavera.",
                "Destaca pel contingut de vitamina C i aporta fibra quan es consumeix sencera.",
                "Guardar en un lloc fresc o a la nevera."
            ),

            new(
                "A citrus fruit with a sweet and slightly acidic flavour.",
                "Asia.",
                "Autumn, winter and spring.",
                "Rich in vitamin C and provides fibre when eaten whole.",
                "Store in a cool place or in the refrigerator."
            ),

            new(
                "فاكهة حمضية ذات مذاق حلو وحامض قليلاً.",
                "آسيا.",
                "الخريف والشتاء والربيع.",
                "غنية بفيتامين C وتوفر الألياف عند تناولها كاملة.",
                "تُحفظ في مكان بارد أو في الثلاجة."
            )
        ],

        // ======================================
        // PLÁTANOS
        // ======================================

        ["Platanos"] =
        [
            new(
                "Fruta dulce de pulpa blanda.",
                "Sudeste asiático.",
                "Disponible todo el año, especialmente el plátano de Canarias.",
                "Aporta hidratos de carbono, potasio y vitamina B6.",
                "Conservar a temperatura ambiente mientras madura."
            ),

            new(
                "Fruita dolça de polpa tova.",
                "Sud-est asiàtic.",
                "Disponible tot l'any, especialment el plàtan de Canàries.",
                "Aporta hidrats de carboni, potassi i vitamina B6.",
                "Conservar a temperatura ambient mentre madura."
            ),

            new(
                "A sweet fruit with soft flesh.",
                "Southeast Asia.",
                "Available all year, especially bananas from the Canary Islands.",
                "Provides carbohydrates, potassium and vitamin B6.",
                "Keep at room temperature while ripening."
            ),

            new(
                "فاكهة حلوة ذات لب طري.",
                "جنوب شرق آسيا.",
                "متوفرة طوال العام، وخاصة موز جزر الكناري.",
                "توفر الكربوهيدرات والبوتاسيوم وفيتامين B6.",
                "تُحفظ في درجة حرارة الغرفة أثناء النضج."
            )
        ],

        // ======================================
        // KIWI
        // ======================================

        ["Kiwi"] =
        [
            new(
                "Fruta de pulpa verde o amarilla y sabor agridulce.",
                "China.",
                "Otoño e invierno.",
                "Destaca por su contenido en vitamina C y fibra.",
                "Dejar madurar a temperatura ambiente y refrigerar cuando esté maduro."
            ),

            new(
                "Fruita de polpa verda o groga i gust agredolç.",
                "Xina.",
                "Tardor i hivern.",
                "Destaca pel contingut de vitamina C i fibra.",
                "Deixar madurar a temperatura ambient i refrigerar quan sigui madur."
            ),

            new(
                "A fruit with green or yellow flesh and a sweet-tart flavour.",
                "China.",
                "Autumn and winter.",
                "Rich in vitamin C and fibre.",
                "Ripen at room temperature and refrigerate when ripe."
            ),

            new(
                "فاكهة ذات لب أخضر أو أصفر ومذاق حلو وحامض.",
                "الصين.",
                "الخريف والشتاء.",
                "غنية بفيتامين C والألياف.",
                "تُترك لتنضج في درجة حرارة الغرفة ثم تُحفظ في الثلاجة."
            )
        ],

        // ======================================
        // FRESA
        // ======================================

        ["Fresa"] =
        [
            new(
                "Fruta roja de sabor dulce y ligeramente ácido.",
                "Las fresas cultivadas modernas proceden de cruces realizados en Europa.",
                "Primavera.",
                "Aporta vitamina C, fibra y compuestos antioxidantes.",
                "Guardar en la nevera sin lavar hasta el momento de consumir."
            ),

            new(
                "Fruita vermella de gust dolç i lleugerament àcid.",
                "Les maduixes cultivades modernes provenen d'encreuaments fets a Europa.",
                "Primavera.",
                "Aporta vitamina C, fibra i compostos antioxidants.",
                "Guardar a la nevera sense rentar fins al moment de consumir."
            ),

            new(
                "A red fruit with a sweet and slightly tart flavour.",
                "Modern cultivated strawberries originated from crosses made in Europe.",
                "Spring.",
                "Provides vitamin C, fibre and antioxidant compounds.",
                "Keep unwashed in the refrigerator until ready to eat."
            ),

            new(
                "فاكهة حمراء ذات مذاق حلو وحامض قليلاً.",
                "نشأت الفراولة المزروعة الحديثة من تهجين أصناف في أوروبا.",
                "الربيع.",
                "توفر فيتامين C والألياف ومركبات مضادة للأكسدة.",
                "تُحفظ في الثلاجة دون غسل حتى وقت تناولها."
            )
        ],

        // ======================================
        // UVAS
        // ======================================

        ["Uvas"] =
        [
            new(
                "Fruta pequeña y jugosa que crece en racimos.",
                "Región del Cáucaso y Asia occidental.",
                "Finales de verano y otoño.",
                "Aporta agua, hidratos de carbono y compuestos antioxidantes.",
                "Conservar en la nevera y lavar antes de consumir."
            ),

            new(
                "Fruita petita i sucosa que creix en raïms.",
                "Regió del Caucas i Àsia occidental.",
                "Finals d'estiu i tardor.",
                "Aporta aigua, hidrats de carboni i compostos antioxidants.",
                "Conservar a la nevera i rentar abans de consumir."
            ),

            new(
                "Small, juicy fruits that grow in bunches.",
                "Caucasus region and Western Asia.",
                "Late summer and autumn.",
                "Provide water, carbohydrates and antioxidant compounds.",
                "Refrigerate and wash before eating."
            ),

            new(
                "فاكهة صغيرة وعصيرية تنمو في عناقيد.",
                "منطقة القوقاز وغرب آسيا.",
                "أواخر الصيف والخريف.",
                "توفر الماء والكربوهيدرات ومركبات مضادة للأكسدة.",
                "تُحفظ في الثلاجة وتُغسل قبل تناولها."
            )
        ],

        // ======================================
        // MELOCOTÓN
        // ======================================

        ["Melocoton"] =
        [
            new(
                "Fruta de pulpa jugosa y sabor dulce.",
                "China.",
                "Verano.",
                "Aporta agua, fibra y carotenoides en cantidades variables.",
                "Madurar a temperatura ambiente y refrigerar cuando esté maduro."
            ),

            new(
                "Fruita de polpa sucosa i gust dolç.",
                "Xina.",
                "Estiu.",
                "Aporta aigua, fibra i carotenoides en quantitats variables.",
                "Deixar madurar a temperatura ambient i refrigerar quan sigui madur."
            ),

            new(
                "A sweet fruit with juicy flesh.",
                "China.",
                "Summer.",
                "Provides water, fibre and varying amounts of carotenoids.",
                "Ripen at room temperature and refrigerate when ripe."
            ),

            new(
                "فاكهة حلوة ذات لب كثير العصارة.",
                "الصين.",
                "الصيف.",
                "توفر الماء والألياف وكميات متفاوتة من الكاروتينات.",
                "تُترك لتنضج في درجة حرارة الغرفة ثم تُحفظ في الثلاجة."
            )
        ],

        // ======================================
        // ALBARICOQUE
        // ======================================

        ["Albaricoque"] =
        [
            new(
                "Fruta pequeña, dulce y de color anaranjado.",
                "Asia central y oriental.",
                "Finales de primavera y verano.",
                "Destaca por sus carotenoides, precursores de la vitamina A.",
                "Refrigerar cuando esté maduro."
            ),

            new(
                "Fruita petita, dolça i de color ataronjat.",
                "Àsia central i oriental.",
                "Finals de primavera i estiu.",
                "Destaca pels carotenoides, precursors de la vitamina A.",
                "Refrigerar quan sigui madur."
            ),

            new(
                "A small, sweet, orange-coloured fruit.",
                "Central and Eastern Asia.",
                "Late spring and summer.",
                "Contains carotenoids, some of which are precursors of vitamin A.",
                "Refrigerate when ripe."
            ),

            new(
                "فاكهة صغيرة حلوة وبرتقالية اللون.",
                "آسيا الوسطى والشرقية.",
                "أواخر الربيع والصيف.",
                "تحتوي على الكاروتينات التي يتحول بعضها إلى فيتامين A.",
                "تُحفظ في الثلاجة عندما تنضج."
            )
        ],

        // ======================================
        // PIÑA
        // ======================================

        ["Pina"] =
        [
            new(
                "Fruta tropical de pulpa dulce y ligeramente ácida.",
                "América del Sur.",
                "Disponible mediante importación durante gran parte del año.",
                "Aporta vitamina C, manganeso y bromelina.",
                "Conservar fresca y refrigerar una vez cortada."
            ),

            new(
                "Fruita tropical de polpa dolça i lleugerament àcida.",
                "Amèrica del Sud.",
                "Disponible mitjançant importació durant gran part de l'any.",
                "Aporta vitamina C, manganès i bromelina.",
                "Conservar en un lloc fresc i refrigerar un cop tallada."
            ),

            new(
                "A tropical fruit with sweet and slightly acidic flesh.",
                "South America.",
                "Available through imports for much of the year.",
                "Provides vitamin C, manganese and bromelain.",
                "Keep in a cool place and refrigerate after cutting."
            ),

            new(
                "فاكهة استوائية ذات لب حلو وحامض قليلاً.",
                "أمريكا الجنوبية.",
                "متوفرة عن طريق الاستيراد خلال معظم أشهر السنة.",
                "توفر فيتامين C والمنغنيز والبروميلين.",
                "تُحفظ في مكان بارد وتوضع في الثلاجة بعد تقطيعها."
            )
        ]
    };

    // ==========================================
    // TRADUCCIÓN DE LOS ENCABEZADOS
    // ==========================================

    private static readonly Dictionary<string, string[]> Etiquetas = new()
    {
        ["Origen"] =
            ["Origen", "Origen", "Origin", "الأصل"],

        ["Temporada"] =
            ["Temporada", "Temporada", "Season", "الموسم"],

        ["Propiedades"] =
            [
                "Propiedades",
                "Propietats",
                "Nutritional properties",
                "الخصائص الغذائية"
            ],

        ["Conservacion"] =
            [
                "Conservación",
                "Conservació",
                "Storage",
                "الحفظ"
            ]
    };

    // ==========================================
    // MÉTODO PARA BUSCAR LAS TRADUCCIONES
    // ==========================================

    public static string? Buscar(string clave, string idioma)
    {
        const string prefijo = "Alimentacion.Frutas.";

        if (!clave.StartsWith(prefijo, StringComparison.Ordinal))
            return null;

        var partes = clave[prefijo.Length..].Split('.');

        // Seleccionar idioma
        int indice = idioma switch
        {
            "ca" => 1,
            "en" => 2,
            "ar" => 3,
            _ => 0
        };

        // Buscar traducción de encabezados
        if (partes.Length == 3 &&
            partes[0] == "Ficha" &&
            partes[1] == "Etiqueta" &&
            Etiquetas.TryGetValue(partes[2], out var etiqueta))
        {
            return etiqueta[indice];
        }

        // Buscar información de la fruta
        if (partes.Length != 2 ||
            !Datos.TryGetValue(partes[0], out var fichas))
        {
            return null;
        }

        var ficha = fichas[indice];

        return partes[1] switch
        {
            "Descripcion" => ficha.Descripcion,
            "Origen" => ficha.Origen,
            "Temporada" => ficha.Temporada,
            "Propiedades" => ficha.Propiedades,
            "Conservacion" => ficha.Conservacion,
            _ => null
        };
    }
}

