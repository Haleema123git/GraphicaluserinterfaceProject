using System;
using System.Collections.Generic;

namespace Project.Customer
{
    class CustomerModel
    {
        private int id { get; set; }
        private string name { get; set; } 

       public int Id
        {
            get { return id; }
            set
            {
                id = value;
            }
        }

      public string Name
      {
           get { return name; }
            set { name = value; }
      }

        public CustomerModel(int id, string name)
        {
            this.id = id;
            this.name = name;
        }
    }

}
