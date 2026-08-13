using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TaskBoard.Api.Models;
using TaskBoard.Api.Repositories;

namespace TaskBoard.Api.Data.Repositories
{
    public interface IUserRepository : IBaseRepository<User, int>
    {
        
    }
}