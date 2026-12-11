window.politicas = {

    versionActual: "1.0",

    guardarAceptacion: function () {

        localStorage.setItem(
            "politicasVersion",
            this.versionActual
        );

        localStorage.setItem(
            "politicasFecha",
            new Date().toLocaleDateString()
        );
    },

    aceptadas: function () {

        return localStorage.getItem(
            "politicasVersion"
        ) === this.versionActual;
    },

    obtenerVersion: function () {

        return localStorage.getItem(
            "politicasVersion"
        ) || "";
    },

    obtenerFecha: function () {

        return localStorage.getItem(
            "politicasFecha"
        ) || "";
    },

    obtenerVersionActual: function () {

        return this.versionActual;
    },

    borrarAceptacion: function () {

        localStorage.removeItem("politicasVersion");
        localStorage.removeItem("politicasFecha");
    }
};