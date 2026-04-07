using AuthComponent.Shared.Models.Log;
using System;
using System.Collections.Generic;
using System.Text;

namespace AuthComponent.Core.Interfaces.Repositories
{
    public interface IBitacoraRepository
    {
        Task SaveBitacoraAccessos(AccesosLog accesso);
    }
}
