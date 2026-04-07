using AuthComponent.Core.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace AuthComponent.Core.Interfaces.Services
{
    internal interface IThrottleService
    {
        public ThrottleResult VerificarRateLimit(string publicId, string tier);
        public Task<ThrottleResult> VerificarSesionesConcurrentesAsync(string publicId, int accesoId, string tier);
        public bool EsSpikeAnomalo(string publicId, int factorMultiplicador = 5);
    }
}
