"use strict";


// =====================================================
// CONEXIÓN SIGNALR
// =====================================================

const connection =
    new signalR.HubConnectionBuilder()
        .withUrl("https://localhost:7034/dashboardHub")
        .withAutomaticReconnect()
        .build();


// =====================================================
// VENTA REGISTRADA
// =====================================================

connection.on(
    "VentaRegistrada",
    function (data) {

        console.log(
            "Nueva venta registrada:",
            data.idVenta
        );

        // Recargar el dashboard
        // para obtener los nuevos datos
        window.location.reload();
    }
);


// =====================================================
// INICIAR SIGNALR
// =====================================================

async function iniciarSignalR() {

    try {

        await connection.start();

        console.log(
            "SignalR conectado correctamente."
        );

    } catch (error) {

        console.error(
            "Error al conectar con SignalR:",
            error
        );

        setTimeout(
            iniciarSignalR,
            5000
        );
    }
}


// =====================================================
// INICIAR
// =====================================================

document.addEventListener(
    "DOMContentLoaded",
    function () {

        iniciarSignalR();

    }
);