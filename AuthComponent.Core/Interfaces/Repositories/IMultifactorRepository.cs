using AuthComponent.Shared.Models.Catalogo;
using System;
using System.Collections.Generic;
using System.Text;

namespace AuthComponent.Core.Interfaces.Repositories
{
    public interface IMultifactorRepository
    {
        Task<List<string>> GetEnablesTwoFactorsAsync();
    }
}
