using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppMasterPol
{
    public class Partner
    {
        public int id;
        public string name;
        public string type;
        public int rating;
        public string legal_address;
        public string director_name;
        public string phone;
        public string email;
        public int discount;

        public Partner(int id, string name, string type, int rating, string legal_address, string director_name, string phone, string email, int discount)
        {
            this.id = id;
            this.name = name;   
            this.type = type;
            this.rating = rating;
            this.legal_address = legal_address;
            this.director_name = director_name;
            this.phone = phone;
            this.email = email;
            this.discount = discount;
        }
        public int getId() { 
            return this.id; 
        }
        public bool setId(int id)
        {
            if(id<=0)
                return false;
            else
            {
                this.id = id;
                return true;
            }
        }
        public int getRating()
        {
            return this.rating;
        }
        public bool setRating(int rate)
        {
            if (rate < 0 || rate >10)
                return false;
            else
            {
                this.rating = rate;
                return true;
            }
        }
        public Partner() { }
    }
}
