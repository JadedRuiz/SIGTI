using System;
using System.Collections.Generic;
using System.Text;

namespace AuthComponent.Core.Interfaces.Services
{
    public interface ICryptoService
    {
        string GenerateHmac(string data, string secret);
    }
}
