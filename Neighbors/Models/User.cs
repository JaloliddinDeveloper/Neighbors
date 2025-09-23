using System.ComponentModel.DataAnnotations;

namespace Neighbors.Models
{
    public class User
    {
        public int Id { get; set; }
        [Required]
        public string Username { get; set; }
        public ICollection<Follow> Followers { get; set; } = new List<Follow>(); // people who follow this user (Follow.FollowingId == this.Id)
        public ICollection<Follow> Following { get; set; } = new List<Follow>(); // people this user follows (Follow.FollowerId == this.Id)
    }
}
