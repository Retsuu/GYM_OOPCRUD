namespace jawFitnessCRUD
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            panel1 = new Panel();
            txtMemberID = new TextBox();
            pcSearch = new PictureBox();
            txtSearchBar = new TextBox();
            txtAmount = new TextBox();
            label6 = new Label();
            btnUpdate = new Button();
            dtgMembers = new DataGridView();
            btnDelete = new Button();
            btnAdd = new Button();
            cmbPaymentMethod = new ComboBox();
            cmbMembershipType = new ComboBox();
            label4 = new Label();
            label8 = new Label();
            label7 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtName = new TextBox();
            txtAddress = new TextBox();
            panel2 = new Panel();
            label5 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pcSearch).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtgMembers).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DimGray;
            panel1.Controls.Add(txtMemberID);
            panel1.Controls.Add(pcSearch);
            panel1.Controls.Add(txtSearchBar);
            panel1.Controls.Add(txtAmount);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(btnUpdate);
            panel1.Controls.Add(dtgMembers);
            panel1.Controls.Add(btnDelete);
            panel1.Controls.Add(btnAdd);
            panel1.Controls.Add(cmbPaymentMethod);
            panel1.Controls.Add(cmbMembershipType);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtName);
            panel1.Controls.Add(txtAddress);
            panel1.Location = new Point(71, 158);
            panel1.Name = "panel1";
            panel1.Size = new Size(967, 673);
            panel1.TabIndex = 0;
            // 
            // txtMemberID
            // 
            txtMemberID.Location = new Point(834, 25);
            txtMemberID.Margin = new Padding(4, 5, 4, 5);
            txtMemberID.Name = "txtMemberID";
            txtMemberID.ReadOnly = true;
            txtMemberID.Size = new Size(93, 31);
            txtMemberID.TabIndex = 7;
            txtMemberID.Visible = false;
            // 
            // pcSearch
            // 
            pcSearch.Image = Properties.Resources.search;
            pcSearch.Location = new Point(891, 312);
            pcSearch.Name = "pcSearch";
            pcSearch.Size = new Size(49, 37);
            pcSearch.SizeMode = PictureBoxSizeMode.Zoom;
            pcSearch.TabIndex = 6;
            pcSearch.TabStop = false;
            pcSearch.Click += pcSearch_Click;
            // 
            // txtSearchBar
            // 
            txtSearchBar.Anchor = AnchorStyles.None;
            txtSearchBar.Font = new Font("Times New Roman", 16F, FontStyle.Italic, GraphicsUnit.Point, 0);
            txtSearchBar.Location = new Point(642, 312);
            txtSearchBar.Multiline = true;
            txtSearchBar.Name = "txtSearchBar";
            txtSearchBar.Size = new Size(243, 38);
            txtSearchBar.TabIndex = 5;
            txtSearchBar.TextChanged += txtSearchBar_TextChanged;
            // 
            // txtAmount
            // 
            txtAmount.Font = new Font("Times New Roman", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtAmount.Location = new Point(750, 125);
            txtAmount.Multiline = true;
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(140, 47);
            txtAmount.TabIndex = 4;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.DimGray;
            label6.Font = new Font("Times New Roman", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ButtonFace;
            label6.Location = new Point(3, 304);
            label6.Name = "label6";
            label6.Size = new Size(228, 45);
            label6.TabIndex = 2;
            label6.Text = "MEMBERS";
            // 
            // btnUpdate
            // 
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatAppearance.BorderColor = Color.White;
            btnUpdate.FlatAppearance.MouseOverBackColor = SystemColors.ActiveBorder;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.ForeColor = SystemColors.ButtonHighlight;
            btnUpdate.Location = new Point(320, 250);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(140, 37);
            btnUpdate.TabIndex = 3;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // dtgMembers
            // 
            dataGridViewCellStyle1.Font = new Font("Times New Roman", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtgMembers.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dtgMembers.BackgroundColor = SystemColors.Control;
            dtgMembers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgMembers.Location = new Point(0, 355);
            dtgMembers.Name = "dtgMembers";
            dtgMembers.RowHeadersWidth = 62;
            dtgMembers.Size = new Size(964, 315);
            dtgMembers.TabIndex = 2;
            dtgMembers.CellContentClick += dtgMembers_CellContentClick;
            // 
            // btnDelete
            // 
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderColor = Color.White;
            btnDelete.FlatAppearance.MouseOverBackColor = SystemColors.ActiveBorder;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = SystemColors.ButtonHighlight;
            btnDelete.Location = new Point(174, 250);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(140, 37);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnAdd
            // 
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderColor = Color.WhiteSmoke;
            btnAdd.FlatAppearance.MouseOverBackColor = SystemColors.ActiveBorder;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = SystemColors.ButtonFace;
            btnAdd.Location = new Point(26, 250);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(144, 37);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "ADD";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // cmbPaymentMethod
            // 
            cmbPaymentMethod.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbPaymentMethod.FormattingEnabled = true;
            cmbPaymentMethod.Items.AddRange(new object[] { "GCASH", "CASH", "MAYA", "BANK" });
            cmbPaymentMethod.Location = new Point(370, 173);
            cmbPaymentMethod.Name = "cmbPaymentMethod";
            cmbPaymentMethod.Size = new Size(281, 40);
            cmbPaymentMethod.TabIndex = 2;
            // 
            // cmbMembershipType
            // 
            cmbMembershipType.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cmbMembershipType.FormattingEnabled = true;
            cmbMembershipType.Items.AddRange(new object[] { "SESSION", "HALF MONTH", "FULL MONTH", "YEARLY" });
            cmbMembershipType.Location = new Point(33, 173);
            cmbMembershipType.Name = "cmbMembershipType";
            cmbMembershipType.Size = new Size(281, 40);
            cmbMembershipType.TabIndex = 2;
            cmbMembershipType.SelectedIndexChanged += cmbMembershipType_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ButtonFace;
            label4.Location = new Point(367, 138);
            label4.Name = "label4";
            label4.Size = new Size(284, 32);
            label4.TabIndex = 1;
            label4.Text = "PAYMENT METHOD";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.ButtonFace;
            label8.Location = new Point(684, 25);
            label8.Name = "label8";
            label8.Size = new Size(140, 32);
            label8.TabIndex = 1;
            label8.Text = "memberID";
            label8.Visible = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ButtonFace;
            label7.Location = new Point(367, 22);
            label7.Name = "label7";
            label7.Size = new Size(145, 32);
            label7.TabIndex = 1;
            label7.Text = "ADDRESS";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ButtonFace;
            label3.Location = new Point(750, 90);
            label3.Name = "label3";
            label3.Size = new Size(140, 32);
            label3.TabIndex = 1;
            label3.Text = "AMOUNT";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(26, 138);
            label2.Name = "label2";
            label2.Size = new Size(290, 32);
            label2.TabIndex = 1;
            label2.Text = "MEMBERSHIP TYPE";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(33, 22);
            label1.Name = "label1";
            label1.Size = new Size(99, 32);
            label1.TabIndex = 1;
            label1.Text = "NAME";
            // 
            // txtName
            // 
            txtName.Font = new Font("Times New Roman", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtName.Location = new Point(33, 62);
            txtName.Multiline = true;
            txtName.Name = "txtName";
            txtName.Size = new Size(281, 41);
            txtName.TabIndex = 0;
            txtName.TextChanged += textBox2_TextChanged;
            // 
            // txtAddress
            // 
            txtAddress.Font = new Font("Times New Roman", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAddress.Location = new Point(370, 62);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(284, 41);
            txtAddress.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Transparent;
            panel2.Controls.Add(label5);
            panel2.Location = new Point(14, 28);
            panel2.Name = "panel2";
            panel2.Size = new Size(964, 123);
            panel2.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 28F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ButtonFace;
            label5.Location = new Point(57, 55);
            label5.Name = "label5";
            label5.Size = new Size(542, 63);
            label5.TabIndex = 1;
            label5.Text = "JAW FITNESS GYM";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Orchid;
            BackgroundImage = Properties.Resources.gym;
            ClientSize = new Size(1116, 868);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load_1;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pcSearch).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtgMembers).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtName;
        private TextBox txtAddress;
        private ComboBox cmbMembershipType;
        private Label label4;
        private ComboBox cmbPaymentMethod;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnAdd;
        private Panel panel2;
        private Label label5;
        private DataGridView dtgMembers;
        private Label label6;
        private TextBox txtAmount;
        private Label label7;
        private PictureBox pcSearch;
        private TextBox txtSearchBar;
        private TextBox txtMemberID;
        private Label label8;
    }
}
