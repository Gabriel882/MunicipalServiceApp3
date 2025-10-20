namespace MunicipalServiceApp3
{
	partial class Form1
	{
		private System.ComponentModel.IContainer components = null;
		private Button btnReportIssues;
		private Button btnLocalEvents;
		private Button btnServiceRequestStatus;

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
			btnReportIssues = new Button();
			btnLocalEvents = new Button();
			btnServiceRequestStatus = new Button();
			SuspendLayout();
			// 
			// btnReportIssues
			// 
			btnReportIssues.Font = new Font("Arial", 12F, FontStyle.Bold);
			btnReportIssues.Location = new Point(50, 50);
			btnReportIssues.Name = "btnReportIssues";
			btnReportIssues.Size = new Size(200, 50);
			btnReportIssues.TabIndex = 0;
			btnReportIssues.Text = "Report Issues";
			btnReportIssues.UseVisualStyleBackColor = true;
			btnReportIssues.Click += btnReportIssues_Click;
			// 
			// btnLocalEvents
			// 
			btnLocalEvents.Font = new Font("Arial", 12F, FontStyle.Bold);
			btnLocalEvents.Location = new Point(50, 120);
			btnLocalEvents.Name = "btnLocalEvents";
			btnLocalEvents.Size = new Size(200, 50);
			btnLocalEvents.TabIndex = 1;
			btnLocalEvents.Text = "Local Events and Announcements";
			btnLocalEvents.UseVisualStyleBackColor = true;
			btnLocalEvents.Click += btnLocalEvents_Click;
			// 
			// btnServiceRequestStatus
			// 
			btnServiceRequestStatus.Font = new Font("Arial", 12F, FontStyle.Bold);
			btnServiceRequestStatus.Location = new Point(50, 190);
			btnServiceRequestStatus.Name = "btnServiceRequestStatus";
			btnServiceRequestStatus.Size = new Size(200, 50);
			btnServiceRequestStatus.TabIndex = 2;
			btnServiceRequestStatus.Text = "Service Request Status";
			btnServiceRequestStatus.UseVisualStyleBackColor = true;
			btnServiceRequestStatus.Click += btnServiceRequestStatus_Click;
			// 
			// Form1
			// 
			ClientSize = new Size(300, 300);
			Controls.Add(btnServiceRequestStatus);
			Controls.Add(btnLocalEvents);
			Controls.Add(btnReportIssues);
			Name = "Form1";
			Text = "Municipal Services App";
			Load += Form1_Load;
			ResumeLayout(false);
		}
	}
}
