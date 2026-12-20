namespace Car_sale.Forms
{
    partial class OrderForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.textPhone = new System.Windows.Forms.TextBox();
            this.textEmail = new System.Windows.Forms.TextBox();
            this.textCity = new System.Windows.Forms.TextBox();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.rdbNewCustomer = new System.Windows.Forms.RadioButton();
            this.cboSelectCustomer = new System.Windows.Forms.ComboBox();
            this.rdbExitCustomer = new System.Windows.Forms.RadioButton();
            this.Staff = new System.Windows.Forms.GroupBox();
            this.dtpOrderDate = new System.Windows.Forms.DateTimePicker();
            this.cboStore = new System.Windows.Forms.ComboBox();
            this.cboOrderStaff = new System.Windows.Forms.ComboBox();
            this.cboOrderStatus = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.flpVehicle = new System.Windows.Forms.FlowLayoutPanel();
            this.flpProduct = new System.Windows.Forms.FlowLayoutPanel();
            this.flpCategory = new System.Windows.Forms.FlowLayoutPanel();
            this.flpBrand = new System.Windows.Forms.FlowLayoutPanel();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.nudDiscount = new System.Windows.Forms.NumericUpDown();
            this.dgvCat = new System.Windows.Forms.DataGridView();
            this.btnClearAll = new System.Windows.Forms.Button();
            this.btnSaveOrder = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.Staff.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDiscount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCat)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(58, 72);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(127, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Select Customer";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(39, 189);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(48, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Store";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(39, 91);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(84, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "OrderDate";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(304, 249);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "City";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(304, 180);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(55, 20);
            this.label5.TabIndex = 4;
            this.label5.Text = "Phone";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(304, 95);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(89, 20);
            this.label6.TabIndex = 5;
            this.label6.Text = "First_name";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(39, 138);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(44, 20);
            this.label7.TabIndex = 6;
            this.label7.Text = "Staff";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(304, 218);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(48, 20);
            this.label8.TabIndex = 7;
            this.label8.Text = "Email";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(304, 138);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(89, 20);
            this.label9.TabIndex = 8;
            this.label9.Text = "Last_name";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtLastName);
            this.groupBox1.Controls.Add(this.textPhone);
            this.groupBox1.Controls.Add(this.textEmail);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.textCity);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txtFirstName);
            this.groupBox1.Controls.Add(this.rdbNewCustomer);
            this.groupBox1.Controls.Add(this.cboSelectCustomer);
            this.groupBox1.Controls.Add(this.rdbExitCustomer);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(602, 315);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Customer";
            // 
            // txtLastName
            // 
            this.txtLastName.Location = new System.Drawing.Point(416, 132);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(163, 26);
            this.txtLastName.TabIndex = 18;
            // 
            // textPhone
            // 
            this.textPhone.Location = new System.Drawing.Point(416, 180);
            this.textPhone.Name = "textPhone";
            this.textPhone.Size = new System.Drawing.Size(163, 26);
            this.textPhone.TabIndex = 17;
            // 
            // textEmail
            // 
            this.textEmail.Location = new System.Drawing.Point(416, 212);
            this.textEmail.Name = "textEmail";
            this.textEmail.Size = new System.Drawing.Size(163, 26);
            this.textEmail.TabIndex = 16;
            // 
            // textCity
            // 
            this.textCity.Location = new System.Drawing.Point(416, 248);
            this.textCity.Name = "textCity";
            this.textCity.Size = new System.Drawing.Size(163, 26);
            this.textCity.TabIndex = 15;
            // 
            // txtFirstName
            // 
            this.txtFirstName.Location = new System.Drawing.Point(416, 89);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(163, 26);
            this.txtFirstName.TabIndex = 14;
            // 
            // rdbNewCustomer
            // 
            this.rdbNewCustomer.AutoSize = true;
            this.rdbNewCustomer.Location = new System.Drawing.Point(358, 42);
            this.rdbNewCustomer.Name = "rdbNewCustomer";
            this.rdbNewCustomer.Size = new System.Drawing.Size(138, 24);
            this.rdbNewCustomer.TabIndex = 13;
            this.rdbNewCustomer.TabStop = true;
            this.rdbNewCustomer.Text = "New Customer";
            this.rdbNewCustomer.UseVisualStyleBackColor = true;
            this.rdbNewCustomer.CheckedChanged += new System.EventHandler(this.CustomerMode_CheckedChanged);
            // 
            // cboSelectCustomer
            // 
            this.cboSelectCustomer.FormattingEnabled = true;
            this.cboSelectCustomer.Location = new System.Drawing.Point(44, 95);
            this.cboSelectCustomer.Name = "cboSelectCustomer";
            this.cboSelectCustomer.Size = new System.Drawing.Size(160, 28);
            this.cboSelectCustomer.TabIndex = 13;
            this.cboSelectCustomer.SelectedIndexChanged += new System.EventHandler(this.cboSelectCustomer_SelectedIndexChanged);
            // 
            // rdbExitCustomer
            // 
            this.rdbExitCustomer.AutoSize = true;
            this.rdbExitCustomer.Location = new System.Drawing.Point(22, 42);
            this.rdbExitCustomer.Name = "rdbExitCustomer";
            this.rdbExitCustomer.Size = new System.Drawing.Size(162, 24);
            this.rdbExitCustomer.TabIndex = 12;
            this.rdbExitCustomer.TabStop = true;
            this.rdbExitCustomer.Text = "Exciting Customer";
            this.rdbExitCustomer.UseVisualStyleBackColor = true;
            this.rdbExitCustomer.CheckedChanged += new System.EventHandler(this.CustomerMode_CheckedChanged);
            // 
            // Staff
            // 
            this.Staff.Controls.Add(this.dtpOrderDate);
            this.Staff.Controls.Add(this.cboStore);
            this.Staff.Controls.Add(this.cboOrderStaff);
            this.Staff.Controls.Add(this.cboOrderStatus);
            this.Staff.Controls.Add(this.label10);
            this.Staff.Controls.Add(this.label3);
            this.Staff.Controls.Add(this.label7);
            this.Staff.Controls.Add(this.label2);
            this.Staff.Location = new System.Drawing.Point(644, 12);
            this.Staff.Name = "Staff";
            this.Staff.Size = new System.Drawing.Size(598, 315);
            this.Staff.TabIndex = 10;
            this.Staff.TabStop = false;
            this.Staff.Text = "Order";
            this.Staff.Enter += new System.EventHandler(this.groupBox2_Enter);
            // 
            // dtpOrderDate
            // 
            this.dtpOrderDate.Location = new System.Drawing.Point(136, 89);
            this.dtpOrderDate.Name = "dtpOrderDate";
            this.dtpOrderDate.Size = new System.Drawing.Size(356, 26);
            this.dtpOrderDate.TabIndex = 23;
            // 
            // cboStore
            // 
            this.cboStore.FormattingEnabled = true;
            this.cboStore.Location = new System.Drawing.Point(136, 189);
            this.cboStore.Name = "cboStore";
            this.cboStore.Size = new System.Drawing.Size(160, 28);
            this.cboStore.TabIndex = 19;
            this.cboStore.SelectedIndexChanged += new System.EventHandler(this.cboStore_SelectedIndexChanged);
            // 
            // cboOrderStaff
            // 
            this.cboOrderStaff.FormattingEnabled = true;
            this.cboOrderStaff.Location = new System.Drawing.Point(136, 135);
            this.cboOrderStaff.Name = "cboOrderStaff";
            this.cboOrderStaff.Size = new System.Drawing.Size(160, 28);
            this.cboOrderStaff.TabIndex = 20;
            // 
            // cboOrderStatus
            // 
            this.cboOrderStatus.FormattingEnabled = true;
            this.cboOrderStatus.Items.AddRange(new object[] {
            "Pending",
            "Completed",
            "Cancelled"});
            this.cboOrderStatus.Location = new System.Drawing.Point(158, 46);
            this.cboOrderStatus.Name = "cboOrderStatus";
            this.cboOrderStatus.Size = new System.Drawing.Size(160, 28);
            this.cboOrderStatus.TabIndex = 22;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(39, 46);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(96, 20);
            this.label10.TabIndex = 12;
            this.label10.Text = "OrderStatus";
            // 
            // flpVehicle
            // 
            this.flpVehicle.Location = new System.Drawing.Point(12, 605);
            this.flpVehicle.Name = "flpVehicle";
            this.flpVehicle.Size = new System.Drawing.Size(612, 217);
            this.flpVehicle.TabIndex = 12;
            // 
            // flpProduct
            // 
            this.flpProduct.Location = new System.Drawing.Point(12, 531);
            this.flpProduct.Name = "flpProduct";
            this.flpProduct.Size = new System.Drawing.Size(612, 48);
            this.flpProduct.TabIndex = 13;
            // 
            // flpCategory
            // 
            this.flpCategory.Location = new System.Drawing.Point(12, 435);
            this.flpCategory.Name = "flpCategory";
            this.flpCategory.Size = new System.Drawing.Size(612, 58);
            this.flpCategory.TabIndex = 13;
            // 
            // flpBrand
            // 
            this.flpBrand.Location = new System.Drawing.Point(12, 352);
            this.flpBrand.Name = "flpBrand";
            this.flpBrand.Size = new System.Drawing.Size(612, 57);
            this.flpBrand.TabIndex = 13;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(711, 732);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(124, 20);
            this.label11.TabIndex = 23;
            this.label11.Text = "Grand Total ($): ";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(711, 680);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(80, 20);
            this.label12.TabIndex = 24;
            this.label12.Text = "Discount: ";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(711, 625);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(104, 20);
            this.label13.TabIndex = 25;
            this.label13.Text = "SubTotal ($): ";
            // 
            // nudDiscount
            // 
            this.nudDiscount.Location = new System.Drawing.Point(846, 674);
            this.nudDiscount.Name = "nudDiscount";
            this.nudDiscount.Size = new System.Drawing.Size(180, 26);
            this.nudDiscount.TabIndex = 26;
            // 
            // dgvCat
            // 
            this.dgvCat.AllowUserToAddRows = false;
            this.dgvCat.AllowUserToDeleteRows = false;
            this.dgvCat.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCat.Location = new System.Drawing.Point(644, 352);
            this.dgvCat.Name = "dgvCat";
            this.dgvCat.ReadOnly = true;
            this.dgvCat.RowHeadersWidth = 62;
            this.dgvCat.RowTemplate.Height = 28;
            this.dgvCat.Size = new System.Drawing.Size(651, 246);
            this.dgvCat.TabIndex = 27;
            // 
            // btnClearAll
            // 
            this.btnClearAll.BackColor = System.Drawing.Color.Crimson;
            this.btnClearAll.Location = new System.Drawing.Point(688, 782);
            this.btnClearAll.Name = "btnClearAll";
            this.btnClearAll.Size = new System.Drawing.Size(128, 42);
            this.btnClearAll.TabIndex = 28;
            this.btnClearAll.Text = "Clear All";
            this.btnClearAll.UseVisualStyleBackColor = false;
            // 
            // btnSaveOrder
            // 
            this.btnSaveOrder.BackColor = System.Drawing.Color.Cyan;
            this.btnSaveOrder.Location = new System.Drawing.Point(1112, 782);
            this.btnSaveOrder.Name = "btnSaveOrder";
            this.btnSaveOrder.Size = new System.Drawing.Size(130, 42);
            this.btnSaveOrder.TabIndex = 29;
            this.btnSaveOrder.Text = "Save Order";
            this.btnSaveOrder.UseVisualStyleBackColor = false;
            // 
            // btnRemove
            // 
            this.btnRemove.BackColor = System.Drawing.Color.DarkCyan;
            this.btnRemove.Location = new System.Drawing.Point(920, 782);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(106, 42);
            this.btnRemove.TabIndex = 30;
            this.btnRemove.Text = "Remove";
            this.btnRemove.UseVisualStyleBackColor = false;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(32, 582);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(61, 20);
            this.label14.TabIndex = 23;
            this.label14.Text = "Vehicle";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(32, 508);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(64, 20);
            this.label15.TabIndex = 24;
            this.label15.Text = "Product";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(32, 412);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(73, 20);
            this.label16.TabIndex = 25;
            this.label16.Text = "Category";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(32, 331);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(52, 20);
            this.label17.TabIndex = 26;
            this.label17.Text = "Brand";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(846, 625);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(40, 20);
            this.label18.TabIndex = 31;
            this.label18.Text = "0.00";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(846, 732);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(40, 20);
            this.label19.TabIndex = 32;
            this.label19.Text = "0.00";
            // 
            // OrderForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1304, 862);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnSaveOrder);
            this.Controls.Add(this.btnClearAll);
            this.Controls.Add(this.dgvCat);
            this.Controls.Add(this.nudDiscount);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.flpProduct);
            this.Controls.Add(this.flpCategory);
            this.Controls.Add(this.flpBrand);
            this.Controls.Add(this.flpVehicle);
            this.Controls.Add(this.Staff);
            this.Controls.Add(this.groupBox1);
            this.Name = "OrderForm";
            this.Text = "OrderForm";
            this.Load += new System.EventHandler(this.OrderForm_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.Staff.ResumeLayout(false);
            this.Staff.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDiscount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCat)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox Staff;
        private System.Windows.Forms.RadioButton rdbExitCustomer;
        private System.Windows.Forms.ComboBox cboSelectCustomer;
        private System.Windows.Forms.RadioButton rdbNewCustomer;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.TextBox textPhone;
        private System.Windows.Forms.TextBox textEmail;
        private System.Windows.Forms.TextBox textCity;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.ComboBox cboStore;
        private System.Windows.Forms.ComboBox cboOrderStaff;
        private System.Windows.Forms.ComboBox cboOrderStatus;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.FlowLayoutPanel flpVehicle;
        private System.Windows.Forms.FlowLayoutPanel flpProduct;
        private System.Windows.Forms.FlowLayoutPanel flpCategory;
        private System.Windows.Forms.FlowLayoutPanel flpBrand;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.NumericUpDown nudDiscount;
        private System.Windows.Forms.DataGridView dgvCat;
        private System.Windows.Forms.Button btnClearAll;
        private System.Windows.Forms.Button btnSaveOrder;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.DateTimePicker dtpOrderDate;
    }
}