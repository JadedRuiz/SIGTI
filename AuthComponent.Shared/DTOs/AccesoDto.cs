using System;
using System.Collections.Generic;
using System.Text;

namespace AuthComponent.Shared.DTOs
{
    public record CrearAccesoRequest(
        string AppKey,
        string Dominio,
        DateTime Vigencia,
        string Tier,
        List<PermisoRequest> Permisos
    );

    public record PermisoRequest(int ComponenteId, bool read, bool write, bool admin);

    public record IniciarSesionRequest(
        string Version,
        string AccesoId,
        string Firma,
        string Fingerprint
    );

    public record IniciarSesionResponse(
        string SessionToken,
        List<PermisosResponse> permisos,
        DateTime expiraEn
    );

    public record PermisosResponse(string Clave, bool read, bool write, bool admin);

    public record ValidarAccionRequest(
        string SessionToken,
        string WidgetClave,
        string Permiso,
        string Fingerprint,
        string ClientOrigin,
        bool bNewAcceso = false
    );

    public record ValidarAccionResponse(
        string Nonce,
        bool NuevoNonce = false,
        string? SessionToken = null,
        DateTime? ExpiraEn = null
    );

    public record ValidarRedirectRequest(string ClientAccess, string WidgetClave, string ClientOrigin);

    public record RefrescarSesionRequest(string SessionToken, string Fingerprint);
    public record RefrescarSesionResponse(string SessionToken, DateTime ExpiraEn);
}
