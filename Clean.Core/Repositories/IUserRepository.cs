using Clean.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Clean.Core.Repositories
{
    public interface IUserRepository
    {
        List<User> GetAll();
    }
}
