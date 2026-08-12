using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskBoard.Api.Models;
using TaskBoard.Api.Repositories;

namespace TaskBoard.Api.Data.Repositories
{
    public class UserRepository : BaseRepository<User, int>, IUserRepository
    {

        public UserRepository(TaskBoardContext context) : base(context)
        {
        }

        public override IQueryable<User> GetQueryable() => DbSet.AsQueryable();

        public override async Task<User?> GetById(int id, bool includeRelated = false) => await DbSet.FirstOrDefaultAsync(u => u.Id == id);

        public override async Task<List<User>> GetAll(bool includeRelated = false) => await DbSet.ToListAsync();
    }
}