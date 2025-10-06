namespace DairyManagementSystem
{
    partial class ReportMenuForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) { components.Dispose(); } base.Dispose(disposing); }
        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.btnMilkReport = new System.Windows.Forms.Button();
            this.btnSalesReport = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnMilkReport
            // 
            this.btnMilkReport.BackColor = System.Drawing.Color.DarkGreen;
            this.btnMilkReport.FlatAppearance.BorderSize = 0;
            this.btnMilkReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMilkReport.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMilkReport.ForeColor = System.Drawing.Color.White;
            this.btnMilkReport.Location = new System.Drawing.Point(54, 98);
            this.btnMilkReport.Name = "btnMilkReport";
            this.btnMilkReport.Size = new System.Drawing.Size(325, 68);
            this.btnMilkReport.TabIndex = 0;
            this.btnMilkReport.Text = "Milk Collection Report";
            this.btnMilkReport.UseVisualStyleBackColor = false;
            this.btnMilkReport.Click += new System.EventHandler(this.btnMilkReport_Click);
            // 
            // btnSalesReport
            // 
            this.btnSalesReport.BackColor = System.Drawing.Color.DarkGreen;
            this.btnSalesReport.FlatAppearance.BorderSize = 0;
            this.btnSalesReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalesReport.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalesReport.ForeColor = System.Drawing.Color.White;
            this.btnSalesReport.Location = new System.Drawing.Point(54, 189);
            this.btnSalesReport.Name = "btnSalesReport";
            this.btnSalesReport.Size = new System.Drawing.Size(325, 68);
            this.btnSalesReport.TabIndex = 1;
            this.btnSalesReport.Text = "Sales Report";
            this.btnSalesReport.UseVisualStyleBackColor = false;
            this.btnSalesReport.Click += new System.EventHandler(this.btnSalesReport_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkGreen;
            this.label1.Location = new System.Drawing.Point(47, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(262, 37);
            this.label1.TabIndex = 2;
            this.label1.Text = "Select a Report to View";
            // 
            // ReportMenuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Beige;
            this.ClientSize = new System.Drawing.Size(434, 311);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSalesReport);
            this.Controls.Add(this.btnMilkReport);
            this.Name = "ReportMenuForm";
            this.Text = "Report Menu";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion
        private System.Windows.Forms.Button btnMilkReport;
        private System.Windows.Forms.Button btnSalesReport;
        private System.Windows.Forms.Label label1;
    }
}