using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Identity;

namespace Tsebo.Entities
{
    public class Users : IdentityUser<int>
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public List<UserTasks>? UserTasks { get; set; }
        [SetsRequiredMembers]
        public Users(string Username, string FirstName, string LastName, List<UserTasks>? UserTasks)
        {
            UserName = Username;
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.UserTasks = UserTasks;
        }

        [SetsRequiredMembers]
        public Users(string Username, string EmailAddress ,string FirstName, string LastName, List<UserTasks>? UserTasks)
        {
            UserName = Username;
            Email = EmailAddress;
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.UserTasks = UserTasks;
        }

        [SetsRequiredMembers]
        public Users(string Username, string FirstName, string LastName, List<UserTasks>? UserTasks, string Phone)
        {
            UserName = Username;
            PhoneNumber = Phone;
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.UserTasks = UserTasks;
        }

        [SetsRequiredMembers]
        public Users(string Username, string Phone, string email ,string FirstName, string LastName, List<UserTasks>? UserTasks)
        {
            UserName = Username;
            Email = email;
            PhoneNumber = Phone;
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.UserTasks = UserTasks;
        }

        public Users() { }
    }
}
