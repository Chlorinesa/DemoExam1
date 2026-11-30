namespace ComfortProducts
{
    partial class WorkshopsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dataGridViewWorkshops = new System.Windows.Forms.DataGridView();
            this.lblTotalTime = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewWorkshops)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewWorkshops
            // 
            this.dataGridViewWorkshops.AllowUserToAddRows = false;
            this.dataGridViewWorkshops.AllowUserToDeleteRows = false;
            this.dataGridViewWorkshops.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewWorkshops.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(223)))), ((int)(((byte)(255)))));
            this.dataGridViewWorkshops.ColumnHeadersHeight = 29;
            this.dataGridViewWorkshops.Location = new System.Drawing.Point(16, 69);
            this.dataGridViewWorkshops.Name = "dataGridViewWorkshops";
            this.dataGridViewWorkshops.ReadOnly = true;
            this.dataGridViewWorkshops.RowHeadersWidth = 51;
            this.dataGridViewWorkshops.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewWorkshops.Size = new System.Drawing.Size(660, 300);
            this.dataGridViewWorkshops.TabIndex = 0;
            // 
            // lblTotalTime
            // 
            this.lblTotalTime.AutoSize = true;
            this.lblTotalTime.Font = new System.Drawing.Font("Candara", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalTime.Location = new System.Drawing.Point(190, 18);
            this.lblTotalTime.Name = "lblTotalTime";
            this.lblTotalTime.Size = new System.Drawing.Size(294, 24);
            this.lblTotalTime.TabIndex = 1;
            this.lblTotalTime.Text = "Общее время изготовления: 0 ч.";
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(223)))), ((int)(((byte)(255)))));
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Location = new System.Drawing.Point(16, 12);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(150, 38);
            this.btnBack.TabIndex = 2;
            this.btnBack.Text = "Назад";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // WorkshopsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(684, 411);
            this.Controls.Add(this.dataGridViewWorkshops);
            this.Controls.Add(this.lblTotalTime);
            this.Controls.Add(this.btnBack);
            this.Font = new System.Drawing.Font("Candara", 10F);
            this.Name = "WorkshopsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Цеха";
            this.Load += new System.EventHandler(this.WorkshopsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewWorkshops)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.DataGridView dataGridViewWorkshops;
        private System.Windows.Forms.Label lblTotalTime;
        private System.Windows.Forms.Button btnBack;
    }
}