namespace MunicipalServiceApp3
{
	partial class ServiceRequestForm
	{
		private System.ComponentModel.IContainer components = null;
		private TextBox txtRequestID;
		private TextBox txtDescription;
		private ComboBox cmbStatus;
		private ComboBox cmbPriority;
		private Button btnSave;
		private Button btnBack; // Back Button
		private Label lblRequestID;
		private Label lblDescription;
		private Label lblStatus;
		private Label lblPriority;

		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			this.txtRequestID = new System.Windows.Forms.TextBox();
			this.txtDescription = new System.Windows.Forms.TextBox();
			this.cmbStatus = new System.Windows.Forms.ComboBox();
			this.cmbPriority = new System.Windows.Forms.ComboBox();
			this.btnSave = new System.Windows.Forms.Button();
			this.btnBack = new System.Windows.Forms.Button(); // Initialize the Back button
			this.lblRequestID = new System.Windows.Forms.Label();
			this.lblDescription = new System.Windows.Forms.Label();
			this.lblStatus = new System.Windows.Forms.Label();
			this.lblPriority = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// txtRequestID
			// 
			this.txtRequestID.Location = new System.Drawing.Point(120, 30);
			this.txtRequestID.Name = "txtRequestID";
			this.txtRequestID.Size = new System.Drawing.Size(200, 20);
			this.txtRequestID.TabIndex = 0;
			// 
			// txtDescription
			// 
			this.txtDescription.Location = new System.Drawing.Point(120, 70);
			this.txtDescription.Name = "txtDescription";
			this.txtDescription.Size = new System.Drawing.Size(200, 20);
			this.txtDescription.TabIndex = 1;
			// 
			// cmbStatus
			// 
			this.cmbStatus.FormattingEnabled = true;
			this.cmbStatus.Items.AddRange(new object[] {
			"Pending",
			"In Progress",
			"Completed"});
			this.cmbStatus.Location = new System.Drawing.Point(120, 110);
			this.cmbStatus.Name = "cmbStatus";
			this.cmbStatus.Size = new System.Drawing.Size(200, 21);
			this.cmbStatus.TabIndex = 2;
			// 
			// cmbPriority
			// 
			this.cmbPriority.FormattingEnabled = true;
			this.cmbPriority.Items.AddRange(new object[] {
			"Low",
			"Medium",
			"High"});
			this.cmbPriority.Location = new System.Drawing.Point(120, 150);
			this.cmbPriority.Name = "cmbPriority";
			this.cmbPriority.Size = new System.Drawing.Size(200, 21);
			this.cmbPriority.TabIndex = 3;
			// 
			// btnSave
			// 
			this.btnSave.Location = new System.Drawing.Point(120, 190);
			this.btnSave.Name = "btnSave";
			this.btnSave.Size = new System.Drawing.Size(100, 30);
			this.btnSave.TabIndex = 4;
			this.btnSave.Text = "Save";
			this.btnSave.UseVisualStyleBackColor = true;
			this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
			// 
			// btnBack
			// 
			this.btnBack.Location = new System.Drawing.Point(230, 190); // Position the Back button
			this.btnBack.Name = "btnBack";
			this.btnBack.Size = new System.Drawing.Size(100, 30);
			this.btnBack.TabIndex = 5;
			this.btnBack.Text = "Back";
			this.btnBack.UseVisualStyleBackColor = true;
			this.btnBack.Click += new System.EventHandler(this.btnBack_Click); // Add event handler for Back button
																			   // 
																			   // lblRequestID
																			   // 
			this.lblRequestID.AutoSize = true;
			this.lblRequestID.Location = new System.Drawing.Point(40, 30);
			this.lblRequestID.Name = "lblRequestID";
			this.lblRequestID.Size = new System.Drawing.Size(58, 13);
			this.lblRequestID.TabIndex = 6;
			this.lblRequestID.Text = "Request ID";
			// 
			// lblDescription
			// 
			this.lblDescription.AutoSize = true;
			this.lblDescription.Location = new System.Drawing.Point(40, 70);
			this.lblDescription.Name = "lblDescription";
			this.lblDescription.Size = new System.Drawing.Size(60, 13);
			this.lblDescription.TabIndex = 7;
			this.lblDescription.Text = "Description";
			// 
			// lblStatus
			// 
			this.lblStatus.AutoSize = true;
			this.lblStatus.Location = new System.Drawing.Point(40, 110);
			this.lblStatus.Name = "lblStatus";
			this.lblStatus.Size = new System.Drawing.Size(37, 13);
			this.lblStatus.TabIndex = 8;
			this.lblStatus.Text = "Status";
			// 
			// lblPriority
			// 
			this.lblPriority.AutoSize = true;
			this.lblPriority.Location = new System.Drawing.Point(40, 150);
			this.lblPriority.Name = "lblPriority";
			this.lblPriority.Size = new System.Drawing.Size(38, 13);
			this.lblPriority.TabIndex = 9;
			this.lblPriority.Text = "Priority";
			// 
			// ServiceRequestForm
			// 
			this.ClientSize = new System.Drawing.Size(380, 240);
			this.Controls.Add(this.lblPriority);
			this.Controls.Add(this.lblStatus);
			this.Controls.Add(this.lblDescription);
			this.Controls.Add(this.lblRequestID);
			this.Controls.Add(this.btnSave);
			this.Controls.Add(this.cmbPriority);
			this.Controls.Add(this.cmbStatus);
			this.Controls.Add(this.txtDescription);
			this.Controls.Add(this.txtRequestID);
			this.Controls.Add(this.btnBack); // Add the Back button to the form
			this.Name = "ServiceRequestForm";
			this.Text = "Service Request";
			this.Load += new System.EventHandler(this.ServiceRequestForm_Load);
			this.ResumeLayout(false);
			this.PerformLayout();
		}
	}
}
