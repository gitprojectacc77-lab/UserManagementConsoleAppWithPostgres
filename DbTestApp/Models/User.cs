using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbTestApp.Data
{
    // This is the User entity (table Users in DB)
    public class User
    {
        // Primary key
        public int Id { get; set; }

        // User's full name
        public string Name { get; set; } = string.Empty;

        // Age of user
        public int Age { get; set; }

        // Grade (for example, exam result)
        public int Grade { get; set; }

        // New field: Email (must be unique)
        public string Email { get; set; } = string.Empty;

        // New field: when the user record was created
        // Fixed: store in UTC
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;





    }
}
