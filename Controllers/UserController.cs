using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using blogapijlmv2.Models.DTO;
using blogapijlmv2.Services;
using Microsoft.AspNetCore.Mvc;

namespace blogapijlmv2.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly UserService _data;

    public UserController(UserService dataFromService)
    {
        _data = dataFromService;
    }

    //Fucntion to add our user type of CreateAccountDTO call UserTodadd this will return bool once our ujser is added
    //Add user
    public bool AddUuser(CreateAccountDTO UserToAdd)
    {
        return _data.AddUser(UserToAdd);
    }
}
