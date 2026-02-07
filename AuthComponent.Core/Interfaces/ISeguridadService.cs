using System;
using System.Collections.Generic;
using System.Text;

namespace AuthComponent.Core.Interfaces
{
    public interface ISeguridadService
    {
        string ObtenerIpCliente();
        string ObtenerDominioOrigen();
        string ObtenerCliente();
    }
}
