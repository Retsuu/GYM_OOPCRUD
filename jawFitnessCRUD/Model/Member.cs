using System;
using System.Collections.Generic;
using System.Text;

namespace jawFitnessCRUD.Model
{
    public class Member
    {

        //Properties sa Member class
        public int MemberID { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string MembershipType { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime DateAdded { get; set; }
        public DateTime MembershipEnd { get; set; }
        public decimal Amount { get; set; }
    }
}
