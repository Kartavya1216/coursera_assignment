using System.Collections.Generic;
using UserManagementAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private static List<User> myUsersList = new List<User>();

        public UsersController()
        {
            if (myUsersList.Count == 0)
            {
                User u1 = new User();
                u1.Id = 1111;
                u1.Name = "a";
                u1.Email = "a@a.com";
                myUsersList.Add(u1);

                User u2 = new User();
                u2.Id = 1112;
                u2.Name = "b";
                u2.Email = "b@b.com";
                myUsersList.Add(u2);

                User u3 = new User();
                u3.Id = 1113;
                u3.Name = "c";
                u3.Email = "c@c.com";
                myUsersList.Add(u3);

                User u4 = new User();
                u4.Id = 1114;
                u4.Name = "d";
                u4.Email = "d@d.com";
                myUsersList.Add(u4);

                User u5 = new User();
                u5.Id = 1115;
                u5.Name = "e";
                u5.Email = "e@e.com";
                myUsersList.Add(u5);
            }
        }


        [HttpPost]
        public ActionResult Add(User newUser)
        {
            if (string.IsNullOrEmpty(newUser.Name) || string.IsNullOrEmpty(newUser.Email))
            {
                return BadRequest("Name and Email cannot be empty...");
            }

            if (!newUser.Email.Contains("@"))
            {
                return BadRequest("Email is not valid...");
            }

            int maxId = 0;
            foreach (User u in myUsersList)
            {
                if (u.Id > maxId)
                {
                    maxId = u.Id;
                }
            }
            
            newUser.Id = maxId + 1;
            myUsersList.Add(newUser);
            
            return Ok("User was added successfully...");
        }

        [HttpGet("{id}")]
        public ActionResult Get(int id)
        {
            User foundUser = null;
            
            foreach (User u in myUsersList)
            {
                if (u.Id == id)
                {
                    foundUser = u;
                }
            }

            if (foundUser == null)
            {
                return NotFound("We could not find the user...");
            }
            
            return Ok(foundUser);
        }

        [HttpGet]
        public ActionResult<List<User>> GetAll()
        {
            return myUsersList;
        }

        [HttpPut("{id}")]
        public ActionResult Edit(int id, User updatedUser)
        {
            if (string.IsNullOrEmpty(updatedUser.Name) || string.IsNullOrEmpty(updatedUser.Email))
            {
                return BadRequest("Name and Email cannot be empty...");
            }

            if (!updatedUser.Email.Contains("@"))
            {
                return BadRequest("Email is not valid...");
            }

            bool isFound = false;
            
            foreach (User u in myUsersList)
            {
                if (u.Id == id)
                {
                    u.Name = updatedUser.Name;
                    u.Email = updatedUser.Email;
                    isFound = true;
                }
            }

            if (isFound == true)
            {
                return Ok("User updated...");
            }
            else
            {
                return NotFound("User does not exists...");
            }
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            User userToDelete = null;
            
            foreach (User u in myUsersList)
            {
                if (u.Id == id)
                {
                    userToDelete = u;
                }
            }

            if (userToDelete != null)
            {
                myUsersList.Remove(userToDelete);
                return Ok("Deleted...");
            }
            
            return NotFound("User not found to delete...");
        }
        
        [HttpGet("trigger-error")]
        public ActionResult TriggerError()
        {
            int zero = 0;
            int result = 100 / zero; 
            return Ok(result);
        }
    }
}