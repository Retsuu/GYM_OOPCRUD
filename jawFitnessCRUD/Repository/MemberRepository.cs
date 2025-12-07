using jawFitnessCRUD.Datacon;
using jawFitnessCRUD.Interface;
using jawFitnessCRUD.Model;
using MySql.Data.MySqlClient;

namespace jawFitnessCRUD.Repository
{
    public class MemberRepository : IMemberRepository
    {


        //method para ma add ang member
        public void Add(Member members)
        {
            using var con = db.GetConnection();
            con.Open();

            string query = @"INSERT INTO members 
            (Name, Address, MembershipType, PaymentMethod, Amount, date_added, membership_end)
            VALUES (@name, @address, @MembershipType, @PaymentMethod, @amount, @date_added, @membership_end)";

            using var cmd = new MySqlCommand(query, con);

            cmd.Parameters.AddWithValue("@name", members.Name);
            cmd.Parameters.AddWithValue("@address", members.Address);
            cmd.Parameters.AddWithValue("@MembershipType", members.MembershipType);
            cmd.Parameters.AddWithValue("@PaymentMethod", members.PaymentMethod);
            cmd.Parameters.AddWithValue("@amount", members.Amount);
            cmd.Parameters.AddWithValue("@date_added", members.DateAdded);
            cmd.Parameters.AddWithValue("@membership_end", members.MembershipEnd);

            cmd.ExecuteNonQuery();
        }



        //method para ma update ang member
        public void Update(Member members)
        {
            using var con = db.GetConnection();
            con.Open();

            string query = @"UPDATE members SET
                                Name=@name, Address=@address,
                                MembershipType=@MembershipType, PaymentMethod=@PaymentMethod,
                                Amount=@amount
                                WHERE MemberID=@id";

            using var cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@name", members.Name);
            cmd.Parameters.AddWithValue("@address", members.Address);
            cmd.Parameters.AddWithValue("@MembershipType", members.MembershipType);
            cmd.Parameters.AddWithValue("@PaymentMethod", members.PaymentMethod);
            cmd.Parameters.AddWithValue("@amount", members.Amount);
            cmd.Parameters.AddWithValue("@id", members.MemberID);

            cmd.ExecuteNonQuery();
        }


        //method para ma delete ang member
        public void Delete(int memberID)
        {
            using var con = db.GetConnection();
            con.Open();

            string query = "DELETE FROM members WHERE MemberID=@id";
            using var cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", memberID);
            cmd.ExecuteNonQuery();
        }


        //method para ma get ang member gikan sa database
        public List<Member> GetAll()
        {
            var list = new List<Member>();

            using var con = db.GetConnection();
            con.Open();

            string query = "SELECT * FROM members";
            using var cmd = new MySqlCommand(query, con);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new Member
                {
                    MemberID = reader.GetInt32("MemberID"),
                    Name = reader.GetString("Name"),
                    Address = reader.GetString("Address"),
                    MembershipType = reader.GetString("MembershipType"),
                    PaymentMethod = reader.GetString("PaymentMethod"),
                    Amount = reader.GetDecimal("Amount"),
                    DateAdded = reader.GetDateTime("date_added"),
                    MembershipEnd = reader.GetDateTime("membership_end")

                });
            }
            return list;
        }


        //method para ma search ang member nga naa sa database
        public List<Member> Search(string keyword)
        {
            var list = new List<Member>();

            using var con = db.GetConnection();
            con.Open();

            string query = @"SELECT * FROM members 
                                 WHERE Name LIKE @key 
                                 OR MembershipType LIKE @key";

            using var cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@key", "%" + keyword + "%");

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new Member
                {
                    MemberID = reader.GetInt32("MemberID"),
                    Name = reader.GetString("Name"),
                    Address = reader.GetString("Address"),
                    MembershipType = reader.GetString("MembershipType"),
                    PaymentMethod = reader.GetString("PaymentMethod"),
                    Amount = reader.GetDecimal("Amount")
                });
            }
            return list;
        }
    }
}
