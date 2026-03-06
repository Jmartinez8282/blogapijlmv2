using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using blogapijlmv2.Models;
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
    [HttpPost("AddUser")]
    public bool AddUser(CreateAccountDTO UserToAdd)
    {
        return _data.AddUser(UserToAdd);
    }

    //GetAllUsers
    [HttpGet("GetAllUsers")]

    public IEnumerable<UserModel> GetAllUsers()
    {
        return _data.GetAllUsers();   
    }


    //GetUserByUsername

    [HttpGet("GetUserByUserName")]

    public UserIdDTO GetUserDTOUserName(string username)
    {
        return _data.GetUserIdDTOByUserName(username);
    }


    //Login Endpoint

    [HttpPost("Login")]

    public IActionResult Login([FromBody] LoginDTO User)
    {
        return _data.Login(User);
    }

    //Delete User
    [HttpPost("DeleteUser/{userToDelete}")]

    public bool DeleteUser(string userToDelete)
    {
      return  _data.DeleteUser(userToDelete);
    }
    
    //Update User
    [HttpPut("UpdateUser")]
    public bool UpdateUser(int id, string username)
    {
        return _data.UpdateUser(id, username);
    }

}
