using System;
using System.Collections.Generic;
using System.Text;

namespace AppsMobiles2._Models
{
    internal class UserProfile
    {
        public string Name { get; private set; }
        public int Age {  get; private set; }
        public string Description { get; private set; }
        public string Profile {  get; private set; }

        public UserProfile() 
        {
            Name = "Default";
            Age = 0;
            Description = "Default";
            Profile = "dotnet_bot.png";
        }

        public void SaveUserProfileChanges(string name, int age, string description, string _profile)
        {
            Name = name;
            Age = age;
            Description = description;
            Profile = _profile;
        }
    }
}
