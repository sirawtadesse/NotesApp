using NotesApp.Models;
using System.Collections.Generic;

namespace NotesApp.Data
{
    public static class InMemoryData
    {
        // A hardcoded list of users for authentication
        public static readonly List<User> Users = new List<User>
        {
            new User { Id = 1, Username = "user1", Password = "password1" },
            new User { Id = 2, Username = "user2", Password = "password2" }
        };

        // A list to store notes created during the session
        public static readonly List<Note> Notes = new List<Note>();
    }
}