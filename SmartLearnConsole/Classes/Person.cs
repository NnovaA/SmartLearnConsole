using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLearnConsole.Classes
{
    public abstract class Person
    {
        public int Id { get; }
        private string _fullName = string.Empty;
        private string _email = string.Empty;
        public string FullName {
            get => _fullName;
            set
            {
                if(string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Full name cannot be null or empty.");
                _fullName = value.Trim();
            }
        }
        public string Email {
            get => _email;
            set
            {
                if(string.IsNullOrWhiteSpace(value) || !value.Contains("@"))
                    throw new ArgumentException("Email must contain '@'.", nameof(Email));
                _email = value.Trim();
            }
        }

        public Person(int id, string fullName, string email)
        {
            Id = id;
            FullName = fullName;
            Email = email;
        }

        public abstract string GetRoleDescription();

        public virtual void DisplayProfile()
        {
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Full Name: {FullName}");
            Console.WriteLine($"Email: {Email}");
        }
    }
}
