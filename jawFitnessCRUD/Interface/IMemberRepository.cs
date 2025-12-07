using jawFitnessCRUD.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace jawFitnessCRUD.Interface
{
    public interface IMemberRepository
    {
        //interface methods para sa CRUD operations 
        void Add(Member m);
        void Update(Member m);
        void Delete(int memberID);
        List<Member> GetAll();
        List<Member> Search(string keyword);
    }
}
