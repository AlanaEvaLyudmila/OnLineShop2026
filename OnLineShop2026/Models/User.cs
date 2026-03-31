using System;

namespace OnLineShop2026.Models
{
    public class User
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string AvatarPath { get; set; }

        public User(string fullName, string email, string avatarPath = null)
        {
            Id = Guid.NewGuid();
            FullName = fullName;
            Email = email;
            AvatarPath = avatarPath ?? "/images/default-avatar.png";
        }
    }
}