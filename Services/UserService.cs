using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using blogapijlmv2.Models.DTO;

namespace blogapijlmv2.Services;

public class UserService
{
    private readonly Context.Context _context;
    public UserService(Context.Context context)
    {
        _context = context;
    }
    internal bool AddUser(CreateAccountDTO userToAdd)
    {
        throw new NotImplementedException();
    }
}
