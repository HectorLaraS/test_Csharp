using System;
using System.Collections.Generic;
using System.Text;

namespace Proyecto_1
{
    public class Person
    {
        private int Id { get; set; }
        private string Name { get; set; }

        public Person() { }
        public Person(int id, string name)
        {
            this.Id = id;
            this.Name = name;
        }

        public string to_string() {
            return $"Person=(id:{this.Id}, name:{this.Name})";
        }
    }
}
