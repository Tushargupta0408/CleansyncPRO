using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CleanSync.Identity.Domain.Entities;

namespace CleanSync.Identity.Application.Interfaces
{
    public interface IUserRepository
    {
        User GetById(string id);
    }
}
