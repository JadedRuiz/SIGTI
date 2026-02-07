using AuthComponent.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace AuthComponent.Admin.Core.Interfaces
{
    public interface IUserService
    {
        public Task<UserInfoDto?> GetUserProfileAsync();
        
    }
}
