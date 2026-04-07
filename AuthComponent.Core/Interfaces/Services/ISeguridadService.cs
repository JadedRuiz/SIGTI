using System;
using System.Collections.Generic;
using System.Text;

namespace AuthComponent.Core.Interfaces.Services
{
    public interface ISeguridadService
    {
        string ObtenerIpCliente();
        string ObtenerDominioOrigen();
        string ObtenerCliente();
    }
}
