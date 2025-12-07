using jawFitnessCRUD.Datacon;
using jawFitnessCRUD.Interface;
using jawFitnessCRUD.Model;
using jawFitnessCRUD.Repository;
using jawFitnessCRUD.Service;
using Microsoft.VisualBasic.Devices;
using MySql.Data.MySqlClient;
using System.Windows.Forms;
namespace jawFitnessCRUD
{
    public partial class Form1 : Form
    {

        //object para sa membership service og member repository
        private MembershipService membershipService = new MembershipService();
        private IMemberRepository repo = new MemberRepository();

        //constructor sa form1
        public Form1()
        {
            InitializeComponent();
            LoadMembers();
        }

        //method para ma load ang members sa datagridview
        private void LoadMembers()
        {
            dtgMembers.DataSource = repo.GetAll();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }


        //combo box logic para sa membership type og amount
        private void cmbMembershipType_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbMembershipType.Text)
            {
                case "SESSION":
                    txtAmount.Text = "40";
                    break;
                case "HALF MONTH":
                    txtAmount.Text = "200";
                    break;
                case "FULL MONTH":
                    txtAmount.Text = "400";
                    break;
                case "YEARLY":
                    txtAmount.Text = "4800";
                    break;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }


        //Add click function para ma add ang member
        private void btnAdd_Click(object sender, EventArgs e)
        {
            Member members = new Member
            {
                Name = txtName.Text,
                Address = txtAddress.Text,
                MembershipType = cmbMembershipType.Text,
                PaymentMethod = cmbPaymentMethod.Text
            };

            membershipService.ApplyMembershipLogic(members);

            repo.Add(members);
            LoadMembers();
            ClearFields();
        }



        //Update click function para ma update ang member
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMemberID.Text))
            {
                MessageBox.Show("Select a member first!");
                return;
            }

            Member members = new Member
            {
                MemberID = int.Parse(txtMemberID.Text),
                Name = txtName.Text,
                Address = txtAddress.Text,
                MembershipType = cmbMembershipType.Text,
                PaymentMethod = cmbPaymentMethod.Text,
                Amount = decimal.Parse(txtAmount.Text)
            };

            repo.Update(members);
            LoadMembers();
            ClearFields();
        }



        //Delete click funtion para ma delete ang member
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMemberID.Text))
            {
                MessageBox.Show("Select a member first!");
                return;
            }

            repo.Delete(int.Parse(txtMemberID.Text));
            LoadMembers();
            ClearFields();
        }


        //function para mag clear
        private void ClearFields()
        {
            txtName.Clear();
            txtAddress.Clear();
            txtMemberID.Clear();
            cmbMembershipType.SelectedIndex = -1;
            cmbPaymentMethod.SelectedIndex = -1;
            txtAmount.Clear();
        }



        //datagridview container para sa mga data og para ma click or ma hover ang data
        private void dtgMembers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dtgMembers.Rows[e.RowIndex];

                txtMemberID.Text = row.Cells["MemberID"].Value?.ToString();
                txtName.Text = row.Cells["Name"].Value?.ToString();
                txtAddress.Text = row.Cells["Address"].Value?.ToString();
                cmbMembershipType.Text = row.Cells["MembershipType"].Value?.ToString();
                cmbPaymentMethod.Text = row.Cells["PaymentMethod"].Value?.ToString();
                txtAmount.Text = row.Cells["Amount"].Value?.ToString();

            }
        }


        //picture box para sa click search function
        private void pcSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearchBar.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                dtgMembers.DataSource = repo.GetAll();  // show all again
            }
            else
            {
                dtgMembers.DataSource = repo.Search(keyword);
            }
        }
        private void txtSearchBar_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
    }
}
