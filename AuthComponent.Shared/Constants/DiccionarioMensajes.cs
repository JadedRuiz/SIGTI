using System;
using System.Collections.Generic;
using System.Text;

namespace AuthComponent.Shared.Constants
{
    public static class DiccionarioMensajes
    {
        // ==========================================
        // Módulo Auth
        // ==========================================
        public static class AUTH
        {
            public static readonly MensajeInfo PlataformaSinPermiso =
                new("AUTH01", "Plataforma sin permisos");

            public static readonly MensajeInfo PlataformaNoExiste =
                new("AUTH02", "Plataforma invalida");

            public static readonly MensajeInfo UsuarioNoExiste =
                new("AUTH03", "Usuario invalido");

            public static readonly MensajeInfo UsuarioBloqueado =
                new("AUTH04", "Usuario inactivo o bloqueado por varios intentos fallidos");

            public static readonly MensajeInfo ContraseñaInvalida =
                new("AUTH003", "La contraseña es invalida. Intente de nuevo");
        }

        // ==========================================
        // Módulo Usuarios
        // ==========================================
        public static class USER
        {
            public static readonly MensajeInfo UsrPwdReq =
                new("USER01", "Los parametros usuario y contraseña son obligatorios");

            public static readonly MensajeInfo PlatReq =
                new("USER02", "Para el usuario de tipo administrador o interno es necesario especificar la Plataforma");

            public static readonly MensajeInfo PlatNotFound =
                new("USER03", "La plataforma no existe en este usuario");

            public static readonly MensajeInfo NotFound =
                new("USER03", "El usuario no se encuentra registrado");
        }

        // ==========================================
        // Módulo Plataformas
        // ==========================================
        public static class PLAT
        {
            public static readonly MensajeInfo UrlInvalido =
                new("PLAT01", "El dominio utilizado debe ser https");

            public static readonly MensajeInfo UrlSslInvalido =
                new("PLAT02", "El dominio utilizado no cuenta con un certificado SSL válido.");

            public static readonly MensajeInfo IpInvalida =
                new("PLAT03", "La IP utilizada es nula o invalida");

            public static readonly MensajeInfo ExistePlataforma =
                new("PLAT04", "La plataforma ya se encuentra registrada");

            public static readonly MensajeInfo ExisteDominio =
                new("PLAT05", "El dominio utilizado ya existe");

            public static readonly MensajeInfo DominiosRepetidos =
                new("PLAT06", "Los dominios en cada ambiente deben ser distintos");
        }

        // ==========================================
        // Módulo Catalogos
        // ==========================================
        public static class CAT
        {
            public static readonly MensajeInfo CatalogoNotFound =
                new("CAT01", "El catálogo no ha sido encontrado");

            public static MensajeInfo ValidationError(string error) =>
                new("CAT03", error);
        }


        // ==========================================
        // Módulo Catalogos
        // ==========================================
        public static class FIL
        {
            public static readonly MensajeInfo FolderNotFound =
                new("FIL01", "La carpeta no ha sido encontrada");

            public static readonly MensajeInfo FolderServerNotFound =
                new("FIL02", "La carpeta no se existe en el servidor");

            public static readonly MensajeInfo FolderServerExist =
                new("FIL03", "La carpeta ya existe en el servidor");

            public static readonly MensajeInfo FolderExist =
                new("FIL04", "La carpeta ya existe");

            public static readonly MensajeInfo FileMaxSize =
                new("FIL05", "El archivo debe ser menor a 5Mb");

            public static readonly MensajeInfo FileFormatIncorrect =
                new("FIL06", "El archivo debe ser menor a 5Mb");

            public static MensajeInfo Mensaje(string error) =>
                new("FIL99", error);
        }

        // ==========================================
        // Módulo Genericos
        // ==========================================
        public static class GE
        {
            public static readonly MensajeInfo ServerError =
                new("GE01", "Plataforma temporalmente fuera de servicio");

            public static readonly MensajeInfo BDError =
                new("GE02", "Ha ocurrido un error con la base de datos");

            public static readonly MensajeInfo BDSaveError =
                new("GE03", "Ha ocurridon un error al intentar guardar la información");

            public static readonly MensajeInfo NoAutorizado =
                new("GE04", "401 No Autorizado: No tienes permisos para consumir este servicio");

            public static readonly MensajeInfo VersionError =
                new("GE05", "Versión de token de no soportada");

            public static readonly MensajeInfo DemasiadasSolicitudes =
                new("GE06", "Has realizado demasiada peticiones intentalo de nuevo más tarde");

            public static MensajeInfo Mensaje(string error) =>
                new("GE99", error);
        }
    }
}
