
namespace WorkDB_Epimahov
{
    partial class Admin_frm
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.Login = new System.Windows.Forms.TextBox();
            this.Pass = new System.Windows.Forms.TextBox();
            this.Role = new System.Windows.Forms.TextBox();
            this.Add = new System.Windows.Forms.Button();
            this.user_tblBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.user_tblDataGridView = new System.Windows.Forms.DataGridView();
            this.Save = new System.Windows.Forms.Button();
            this.AllBlocks = new System.Windows.Forms.Button();
            this.Block = new System.Windows.Forms.Button();
            this.CheckAll = new System.Windows.Forms.Button();
            this.RemoveAllBlocks = new System.Windows.Forms.Button();
            this.BlockOnPeriod = new System.Windows.Forms.Button();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.TodayGates = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.user_tblBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.user_tblDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(32, 22);
            this.label1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(153, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Имя пользователя";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(32, 52);
            this.label2.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Пароль";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(32, 82);
            this.label3.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Роль";
            // 
            // Login
            // 
            this.Login.Location = new System.Drawing.Point(187, 22);
            this.Login.Margin = new System.Windows.Forms.Padding(5);
            this.Login.Name = "Login";
            this.Login.Size = new System.Drawing.Size(148, 26);
            this.Login.TabIndex = 3;
            // 
            // Pass
            // 
            this.Pass.Location = new System.Drawing.Point(187, 57);
            this.Pass.Margin = new System.Windows.Forms.Padding(5);
            this.Pass.Name = "Pass";
            this.Pass.Size = new System.Drawing.Size(148, 26);
            this.Pass.TabIndex = 4;
            // 
            // Role
            // 
            this.Role.Location = new System.Drawing.Point(187, 91);
            this.Role.Margin = new System.Windows.Forms.Padding(5);
            this.Role.Name = "Role";
            this.Role.Size = new System.Drawing.Size(148, 26);
            this.Role.TabIndex = 5;
            // 
            // Add
            // 
            this.Add.Location = new System.Drawing.Point(35, 122);
            this.Add.Margin = new System.Windows.Forms.Padding(5);
            this.Add.Name = "Add";
            this.Add.Size = new System.Drawing.Size(133, 35);
            this.Add.TabIndex = 6;
            this.Add.Text = "Добавить";
            this.Add.UseVisualStyleBackColor = true;
            this.Add.Click += new System.EventHandler(this.Add_Click);
            // 
            // user_tblBindingSource
            // 
            this.user_tblBindingSource.DataMember = "User_tbl";
            // 
            // user_tblDataGridView
            // 
            this.user_tblDataGridView.AutoGenerateColumns = false;
            this.user_tblDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.user_tblDataGridView.DataSource = this.user_tblBindingSource;
            this.user_tblDataGridView.Location = new System.Drawing.Point(277, 298);
            this.user_tblDataGridView.Margin = new System.Windows.Forms.Padding(2);
            this.user_tblDataGridView.Name = "user_tblDataGridView";
            this.user_tblDataGridView.ReadOnly = true;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.user_tblDataGridView.RowsDefaultCellStyle = dataGridViewCellStyle1;
            this.user_tblDataGridView.Size = new System.Drawing.Size(612, 223);
            this.user_tblDataGridView.TabIndex = 8;
            this.user_tblDataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.user_tblDataGridView_CellContentClick);
            // 
            // Save
            // 
            this.Save.Location = new System.Drawing.Point(201, 122);
            this.Save.Margin = new System.Windows.Forms.Padding(5);
            this.Save.Name = "Save";
            this.Save.Size = new System.Drawing.Size(133, 35);
            this.Save.TabIndex = 9;
            this.Save.Text = "Сохранить";
            this.Save.UseVisualStyleBackColor = true;
            this.Save.Click += new System.EventHandler(this.Save_Click);
            // 
            // AllBlocks
            // 
            this.AllBlocks.Location = new System.Drawing.Point(20, 349);
            this.AllBlocks.Margin = new System.Windows.Forms.Padding(5);
            this.AllBlocks.Name = "AllBlocks";
            this.AllBlocks.Size = new System.Drawing.Size(161, 50);
            this.AllBlocks.TabIndex = 11;
            this.AllBlocks.Text = "Вывести всех заблокированных";
            this.AllBlocks.UseVisualStyleBackColor = true;
            this.AllBlocks.Click += new System.EventHandler(this.AllBlocks_Click);
            // 
            // Block
            // 
            this.Block.Location = new System.Drawing.Point(20, 409);
            this.Block.Margin = new System.Windows.Forms.Padding(5);
            this.Block.Name = "Block";
            this.Block.Size = new System.Drawing.Size(161, 59);
            this.Block.TabIndex = 12;
            this.Block.Text = "Заблокировать/\r\nРазблокировать";
            this.Block.UseVisualStyleBackColor = true;
            this.Block.Click += new System.EventHandler(this.Block_Click);
            // 
            // CheckAll
            // 
            this.CheckAll.Location = new System.Drawing.Point(20, 177);
            this.CheckAll.Margin = new System.Windows.Forms.Padding(5);
            this.CheckAll.Name = "CheckAll";
            this.CheckAll.Size = new System.Drawing.Size(299, 38);
            this.CheckAll.TabIndex = 13;
            this.CheckAll.Text = "Посмотреть всех пользователей";
            this.CheckAll.UseVisualStyleBackColor = true;
            this.CheckAll.Click += new System.EventHandler(this.CheckAll_Click);
            // 
            // RemoveAllBlocks
            // 
            this.RemoveAllBlocks.Location = new System.Drawing.Point(20, 289);
            this.RemoveAllBlocks.Margin = new System.Windows.Forms.Padding(5);
            this.RemoveAllBlocks.Name = "RemoveAllBlocks";
            this.RemoveAllBlocks.Size = new System.Drawing.Size(161, 50);
            this.RemoveAllBlocks.TabIndex = 14;
            this.RemoveAllBlocks.Text = "Разблокировать всех";
            this.RemoveAllBlocks.UseVisualStyleBackColor = true;
            this.RemoveAllBlocks.Click += new System.EventHandler(this.RemoveAllBlocks_Click);
            // 
            // BlockOnPeriod
            // 
            this.BlockOnPeriod.Location = new System.Drawing.Point(353, 22);
            this.BlockOnPeriod.Margin = new System.Windows.Forms.Padding(5);
            this.BlockOnPeriod.Name = "BlockOnPeriod";
            this.BlockOnPeriod.Size = new System.Drawing.Size(230, 59);
            this.BlockOnPeriod.TabIndex = 15;
            this.BlockOnPeriod.Text = "Заблокировать всех, не заходивших в период";
            this.BlockOnPeriod.UseVisualStyleBackColor = true;
            this.BlockOnPeriod.Click += new System.EventHandler(this.BlockOnPeriod_Click);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(353, 94);
            this.dateTimePicker1.Margin = new System.Windows.Forms.Padding(2);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(231, 26);
            this.dateTimePicker1.TabIndex = 16;
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Location = new System.Drawing.Point(353, 123);
            this.dateTimePicker2.Margin = new System.Windows.Forms.Padding(2);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(231, 26);
            this.dateTimePicker2.TabIndex = 17;
            // 
            // TodayGates
            // 
            this.TodayGates.Location = new System.Drawing.Point(20, 225);
            this.TodayGates.Margin = new System.Windows.Forms.Padding(5);
            this.TodayGates.Name = "TodayGates";
            this.TodayGates.Size = new System.Drawing.Size(299, 54);
            this.TodayGates.TabIndex = 18;
            this.TodayGates.Text = "Посмотреть всех пользователей, заходивших сегодня";
            this.TodayGates.UseVisualStyleBackColor = true;
            this.TodayGates.Click += new System.EventHandler(this.TodayGates_Click);
            // 
            // Admin_frm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(947, 550);
            this.Controls.Add(this.TodayGates);
            this.Controls.Add(this.dateTimePicker2);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.BlockOnPeriod);
            this.Controls.Add(this.RemoveAllBlocks);
            this.Controls.Add(this.CheckAll);
            this.Controls.Add(this.Block);
            this.Controls.Add(this.AllBlocks);
            this.Controls.Add(this.Save);
            this.Controls.Add(this.user_tblDataGridView);
            this.Controls.Add(this.Add);
            this.Controls.Add(this.Role);
            this.Controls.Add(this.Pass);
            this.Controls.Add(this.Login);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "Admin_frm";
            this.Text = "Администратор";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Admin_frm_FormClosing);
            this.Load += new System.EventHandler(this.Admin_frm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.user_tblBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.user_tblDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox Login;
        private System.Windows.Forms.TextBox Pass;
        private System.Windows.Forms.TextBox Role;
        private System.Windows.Forms.Button Add;
        private System.Windows.Forms.BindingSource user_tblBindingSource;
    
        private System.Windows.Forms.DataGridView user_tblDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.Button Save;
        private System.Windows.Forms.Button AllBlocks;
        private System.Windows.Forms.Button Block;
        private System.Windows.Forms.Button CheckAll;
        private System.Windows.Forms.Button RemoveAllBlocks;
        private System.Windows.Forms.Button BlockOnPeriod;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.Button TodayGates;
    }
}