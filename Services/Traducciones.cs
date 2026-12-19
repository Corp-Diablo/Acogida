namespace Acogida.Services;

public static class Traducciones
{
    public static string IdiomaActual { get; private set; } = "es";

    public static event Action? OnIdiomaCambiado;

    public static void DetectarIdioma(string idioma)
    {
        idioma = idioma?.ToLower() ?? "es";

        if (idioma.StartsWith("ca"))
            IdiomaActual = "ca";
        else if (idioma.StartsWith("en"))
            IdiomaActual = "en";
        else if (idioma.StartsWith("ar"))
            IdiomaActual = "ar";
        else
            IdiomaActual = "es";

        OnIdiomaCambiado?.Invoke();
    }

    public static void CambiarIdioma(string idioma)
    {
        IdiomaActual = idioma;
        OnIdiomaCambiado?.Invoke();
    }

    public static string Texto(string clave)
    {
        var traduccionFruta =
            TraduccionesFrutas.Buscar(clave, IdiomaActual);

        if (traduccionFruta is not null)
            return traduccionFruta;

        return IdiomaActual switch
        {
            // =====================================================
            // CATALÁN
            // =====================================================

            "ca" => clave switch
            {             // BIENVENIDA

                "Bienvenida.Titulo" => "Benvingut a Acollida",
                "Bienvenida.Subtitulo" => "La teva guia d'orientació",
                "Bienvenida.Descripcion" => "Informació útil per començar",
                "Bienvenida.Entrar" => "Entrar",
                "Bienvenida.Idioma" => "Idioma",

                // INICIO

                "Inicio.Emergencias" => "Emergències",
                "Inicio.Integracion" => "Integració",
                "Inicio.Legal" => "Legal",
                "Inicio.Recursos" => "Recursos",
                "Inicio.ServiciosBasicos" => "Serveis Bàsics",

                // CONFIGURACIÓN

                "Configuracion.Privacidad.Aceptacion" =>
                    "He llegit i accepto la política de privacitat",

                "Configuracion.Privacidad.Titulo" =>
                    "Política de privacitat",

                "Configuracion.AvisoLegal" =>
                    "Projecte informatiu d'acollida. No substitueix informació oficial.",

                "Configuracion.DerechosReservados" =>
                    "Tots els drets reservats.",

                // GENERAL

                "General.EnConstruccion" =>
                    "🚧 EN CONSTRUCCIÓ",

                "General.Aceptar" => "Acceptar",
                "General.Cancelar" => "Cancel·lar",
                "General.Guardar" => "Desar",
                "General.Volver" => "Tornar",
                "General.Cerrar" => "Tancar",
                "General.Siguiente" => "Següent",
                "General.Anterior" => "Anterior",
                
                // SERVEIS BÀSICS

                "ServiciosBasicos.Titulo" => "Serveis Bàsics",

                "ServiciosBasicos.Alimentacion" => "Alimentació",
                "ServiciosBasicos.Salud" => "Salut",
                "ServiciosBasicos.Transporte" => "Transport",

                // ALIMENTACIÓ

                "Alimentacion.Titulo" => "Alimentació",

                "Alimentacion.Frutas" => "Fruites",
                "Alimentacion.Verduras" => "Verdures",
                "Alimentacion.Legumbres" => "Llegums",
                "Alimentacion.Basicos" => "Productes bàsics",
                "Alimentacion.Nutricion" => "Nutrició",
                "Alimentacion.CestaCompra" => "Cistella de la compra",
                "Alimentacion.BancoAlimentos" => "Banc d'aliments",
                // ALIMENTACIÓ - FRUITES

                "Alimentacion.Frutas.Titulo" => "Fruites",

                "Alimentacion.Frutas.Manzana" => "Poma",
                "Alimentacion.Frutas.Naranja" => "Taronja",
                "Alimentacion.Frutas.Platanos" => "Plàtans",
                "Alimentacion.Frutas.Kiwi" => "Kiwi",
                "Alimentacion.Frutas.Fresa" => "Maduixa",
                "Alimentacion.Frutas.Uvas" => "Raïm",
                "Alimentacion.Frutas.Melocoton" => "Préssec",
                "Alimentacion.Frutas.Albaricoque" => "Albercoc",
                "Alimentacion.Frutas.Pina" => "Pinya",

                // =========================
                // ALIMENTACIÓ - Estris
                // =========================

                "Alimentacion.Utensilios" => "Estris",


                _ => clave
            },

            // =====================================================
            // INGLÉS
            // =====================================================

            "en" => clave switch
            {
                // BIENVENIDA

                "Bienvenida.Titulo" => "Welcome to Acollida",
                "Bienvenida.Subtitulo" => "Your orientation guide",
                "Bienvenida.Descripcion" => "Useful information to get started",
                "Bienvenida.Entrar" => "Enter",
                "Bienvenida.Idioma" => "Language",

                // INICIO

                "Inicio.Titulo" => "Home",
                "Inicio.Descripcion" => "Select a category",

                // INICIO

                "Inicio.Emergencias" => "Emergencies",
                "Inicio.Integracion" => "Integration",
                "Inicio.Legal" => "Legal",
                "Inicio.Recursos" => "Resources",
                "Inicio.ServiciosBasicos" => "Basic Services",

                // CONFIGURACIÓN

                "Configuracion.Privacidad.Aceptacion" =>
                    "I have read and accept the privacy policy",

                "Configuracion.Privacidad.Titulo" =>
                    "Privacy Policy",

                "Configuracion.AvisoLegal" =>
                    "Informational welcome project. Does not replace official information.",

                "Configuracion.DerechosReservados" =>
                    "All rights reserved.",

                // GENERAL

                "General.EnConstruccion" =>
                    "🚧 UNDER CONSTRUCTION",

                "General.Aceptar" => "Accept",
                "General.Cancelar" => "Cancel",
                "General.Guardar" => "Save",
                "General.Volver" => "Back",
                "General.Cerrar" => "Close",
                "General.Siguiente" => "Next",
                "General.Anterior" => "Previous",

                // BASIC SERVICES

                "ServiciosBasicos.Titulo" => "Basic Services",

                "ServiciosBasicos.Alimentacion" => "Food",
                "ServiciosBasicos.Salud" => "Health",
                "ServiciosBasicos.Transporte" => "Transport",

                // FOOD

                "Alimentacion.Titulo" => "Food",

                "Alimentacion.Frutas" => "Fruits",
                "Alimentacion.Verduras" => "Vegetables",
                "Alimentacion.Legumbres" => "Legumes",
                "Alimentacion.Basicos" => "Basic foods",
                "Alimentacion.Nutricion" => "Nutrition",
                "Alimentacion.CestaCompra" => "Shopping basket",
                "Alimentacion.BancoAlimentos" => "Food bank",
                // ALIMENTACION - FRUITS

                "Alimentacion.Frutas.Titulo" => "Fruits",

                "Alimentacion.Frutas.Manzana" => "Apple",
                "Alimentacion.Frutas.Naranja" => "Orange",
                "Alimentacion.Frutas.Platanos" => "Bananas",
                "Alimentacion.Frutas.Kiwi" => "Kiwi",
                "Alimentacion.Frutas.Fresa" => "Strawberry",
                "Alimentacion.Frutas.Uvas" => "Grapes",
                "Alimentacion.Frutas.Melocoton" => "Peach",
                "Alimentacion.Frutas.Albaricoque" => "Apricot",
                "Alimentacion.Frutas.Pina" => "Pineapple",

                // ALIMENTACIÓ - Utensils

                "Alimentacion.Utensilios" => "Utensils",
                _ => clave
            },

            // =====================================================
            // ÁRABE
            // =====================================================

            "ar" => clave switch
            {
                // BIENVENIDA

                "Bienvenida.Titulo" => "مرحبًا بك في Acollida",
                "Bienvenida.Subtitulo" => "دليلك للتوجيه",
                "Bienvenida.Descripcion" => "معلومات مفيدة للبدء",
                "Bienvenida.Entrar" => "دخول",
                "Bienvenida.Idioma" => "اللغة",

                // INICIO

                "Inicio.Emergencias" => "الطوارئ",
                "Inicio.Integracion" => "الاندماج",
                "Inicio.Legal" => "القسم القانوني",
                "Inicio.Recursos" => "الموارد",
                "Inicio.ServiciosBasicos" => "الخدمات الأساسية",

                // CONFIGURACIÓN

                "Configuracion.Privacidad.Aceptacion" =>
                    "لقد قرأت وأوافق على سياسة الخصوصية",

                "Configuracion.Privacidad.Titulo" =>
                    "سياسة الخصوصية",

                "Configuracion.AvisoLegal" =>
                    "مشروع معلوماتي للاستقبال. لا يحل محل المعلومات الرسمية.",

                "Configuracion.DerechosReservados" =>
                    "جميع الحقوق محفوظة.",

                // GENERAL

                "General.EnConstruccion" =>
                    "🚧 قيد الإنشاء",

                "General.Aceptar" => "موافقة",
                "General.Cancelar" => "إلغاء",
                "General.Guardar" => "حفظ",
                "General.Volver" => "رجوع",
                "General.Cerrar" => "إغلاق",
                "General.Siguiente" => "التالي",
                "General.Anterior" => "السابق",

                // الخدمات الأساسية

                "ServiciosBasicos.Titulo" => "الخدمات الأساسية",

                "ServiciosBasicos.Alimentacion" => "الغذاء",
                "ServiciosBasicos.Salud" => "الصحة",
                "ServiciosBasicos.Transporte" => "النقل",
                
                // الغذاء

                "Alimentacion.Titulo" => "الغذاء",

                "Alimentacion.Frutas" => "الفواكه",
                "Alimentacion.Verduras" => "الخضروات",
                "Alimentacion.Legumbres" => "البقوليات",
                "Alimentacion.Basicos" => "المواد الأساسية",
                "Alimentacion.Nutricion" => "التغذية",
                "Alimentacion.CestaCompra" => "سلة التسوق",
                "Alimentacion.BancoAlimentos" => "بنك الطعام",
                // ALIMENTACION - FRUITS

                "Alimentacion.Frutas.Titulo" => "الفواكه",

                "Alimentacion.Frutas.Manzana" => "تفاح",
                "Alimentacion.Frutas.Naranja" => "برتقال",
                "Alimentacion.Frutas.Platanos" => "موز",
                "Alimentacion.Frutas.Kiwi" => "كيوي",
                "Alimentacion.Frutas.Fresa" => "فراولة",
                "Alimentacion.Frutas.Uvas" => "عنب",
                "Alimentacion.Frutas.Melocoton" => "خوخ",
                "Alimentacion.Frutas.Albaricoque" => "مشمش",
                "Alimentacion.Frutas.Pina" => "أناناس",

                // ALIMENTACIÓ - أدوات المطبخ
                "Alimentacion.Utensilios" => "أدوات المطبخ",


                _ => clave
            },

            // =====================================================
            // ESPAÑOL
            // =====================================================

            _ => clave switch
            {
                // BIENVENIDA

                "Bienvenida.Titulo" => "Bienvenido a Acogida",
                "Bienvenida.Subtitulo" => "Tu guía de orientación",
                "Bienvenida.Descripcion" => "Información útil para comenzar",
                "Bienvenida.Entrar" => "Entrar",
                "Bienvenida.Idioma" => "Idioma",

                // INICIO

                "Inicio.Emergencias" => "Emergencias",
                "Inicio.Integracion" => "Integración",
                "Inicio.Legal" => "Legal",
                "Inicio.Recursos" => "Recursos",
                "Inicio.ServiciosBasicos" => "Servicios Básicos",

                // CONFIGURACIÓN

                "Configuracion.Privacidad.Aceptacion" =>
                    "He leído y acepto la política de privacidad",

                "Configuracion.Privacidad.Titulo" =>
                    "Política de privacidad",

                "Configuracion.AvisoLegal" =>
                    "Proyecto informativo de acogida. No sustituye información oficial.",

                "Configuracion.DerechosReservados" =>
                    "Todos los derechos reservados.",

                // GENERAL

                "General.EnConstruccion" =>
                    "🚧 EN CONSTRUCCIÓN",

                "General.Aceptar" => "Aceptar",
                "General.Cancelar" => "Cancelar",
                "General.Guardar" => "Guardar",
                "General.Volver" => "Volver",
                "General.Cerrar" => "Cerrar",
                "General.Siguiente" => "Siguiente",
                "General.Anterior" => "Anterior",

                // SERVICIOS BÁSICOS

                "ServiciosBasicos.Titulo" => "Servicios Básicos",

                "ServiciosBasicos.Alimentacion" => "Alimentación",
                "ServiciosBasicos.Salud" => "Salud",
                "ServiciosBasicos.Transporte" => "Transporte",

                // ALIMENTACIÓN

                "Alimentacion.Titulo" => "Alimentación",

                "Alimentacion.Frutas" => "Frutas",
                "Alimentacion.Verduras" => "Verduras",
                "Alimentacion.Legumbres" => "Legumbres",
                "Alimentacion.Basicos" => "Productos básicos",
                "Alimentacion.Nutricion" => "Nutrición",
                "Alimentacion.CestaCompra" => "Cesta de la compra",
                "Alimentacion.BancoAlimentos" => "Banco de alimentos",
              
                // ALIMENTACION - FRUTAS

                "Alimentacion.Frutas.Titulo" => "Frutas",

                "Alimentacion.Frutas.Manzana" => "Manzana",
                "Alimentacion.Frutas.Naranja" => "Naranja",
                "Alimentacion.Frutas.Platanos" => "Plátanos",
                "Alimentacion.Frutas.Kiwi" => "Kiwi",
                "Alimentacion.Frutas.Fresa" => "Fresa",
                "Alimentacion.Frutas.Uvas" => "Uvas",
                "Alimentacion.Frutas.Melocoton" => "Melocotón",
                "Alimentacion.Frutas.Albaricoque" => "Albaricoque",
                "Alimentacion.Frutas.Pina" => "Piña",

                // ALIMENTACIÓN - Utensilios

                "Alimentacion.Utensilios" => "Utensilios",
                _ => clave

            }
        };
    }
}
