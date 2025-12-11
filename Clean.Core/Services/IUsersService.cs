using Clean.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clean.Core.Services
{
    public interface IUsersService
    {
        List<User> GetList();
    }
}
