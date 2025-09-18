using System;

namespace Neighbors.Models
{
    public class House
    {
        public int Id { get; set; }
        public string Address { get; set; }
        public int VillageId { get; set; }
        public Village Village { get; set; }
        public ICollection<Person> People { get; set; }
    }
}