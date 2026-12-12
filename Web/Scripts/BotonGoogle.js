(() => {
    const contenedor = document.querySelector("[data-google-button]");
    if (!contenedor || !window.google?.accounts?.id) return;

    google.accounts.id.initialize({
        client_id: contenedor.dataset.clientId,
        nonce: contenedor.dataset.nonce,
        ux_mode: "popup",
        callback: function (respuesta) {
            document.getElementById("googleCredential").value = respuesta.credential;
            document.getElementById(contenedor.dataset.submit).click();
        }
    });

    google.accounts.id.renderButton(contenedor, {
        theme: "outline",
        size: "large",
        text: contenedor.dataset.googleButton,
        locale: document.documentElement.lang
    });
})();
