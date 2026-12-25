using System;
using System.Collections.Generic;
using System.Text;

namespace Ignatev.Domain.Entites
{
    public class Tech
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Specs { get; set; } 
        public double Price { get; set; } 
        public string? Image { get; set; } 
        
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
