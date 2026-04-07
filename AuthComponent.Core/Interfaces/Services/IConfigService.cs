using System;
using System.Collections.Generic;
using System.Text;

namespace AuthComponent.Core.Interfaces.Services
{
    public interface IConfigService
    {
        Task<string?> GetConfigAsync(string clave);
    }
}
