using jawFitnessCRUD.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace jawFitnessCRUD.Service
{

    //service class para sa membership payment logic
    public class MembershipService
    {
        public void ApplyMembershipLogic(Member member)
        {
            DateTime today = DateTime.Today;

            switch (member.MembershipType)
            {
                case "SESSION":
                    member.Amount = 40;
                    member.MembershipEnd = today.AddDays(0);
                    break;

                case "HALF MONTH":
                    member.Amount = 200;
                    member.MembershipEnd = today.AddDays(15);
                    break;

                case "FULL MONTH":
                    member.Amount = 400;
                    member.MembershipEnd = today.AddDays(30);
                    break;

                case "YEARLY":
                    member.Amount = 4800;
                    member.MembershipEnd = today.AddYears(1);
                    break;

                default:
                    throw new Exception("Unknown membership type");
            }

            member.DateAdded = today;
        }
    }
}
