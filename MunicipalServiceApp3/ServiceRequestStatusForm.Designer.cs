namespace MunicipalServiceApp3
{
	partial class ServiceRequestStatusForm
	{
		private System.ComponentModel.IContainer components = null;
		private Button btnBack;  // Back Button
		private Button btnAddNewRequest;  // Add New Request Button
		private ListView listViewServiceRequests;
		private ColumnHeader columnHeaderID;
		private ColumnHeader columnHeaderDescription;
		private ColumnHeader columnHeaderStatus;
		private ColumnHeader columnHeaderPriority;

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
			btnBack = new Button();
			btnAddNewRequest = new Button();
			listViewServiceRequests = new ListView();
			columnHeaderID = new ColumnHeader();
			columnHeaderDescription = new ColumnHeader();
			columnHeaderStatus = new ColumnHeader();
			columnHeaderPriority = new ColumnHeader();
			SuspendLayout();
			// 
			// btnBack
			// 
			btnBack.Location = new Point(191, 420);
			btnBack.Name = "btnBack";
			btnBack.Size = new Size(150, 30);
			btnBack.TabIndex = 0;
			btnBack.Text = "Back";
			btnBack.UseVisualStyleBackColor = true;
			btnBack.Click += btnBack_Click;
			// 
			// btnAddNewRequest
			// 
			btnAddNewRequest.Location = new Point(12, 420);
			btnAddNewRequest.Name = "btnAddNewRequest";
			btnAddNewRequest.Size = new Size(150, 30);
			btnAddNewRequest.TabIndex = 1;
			btnAddNewRequest.Text = "Add New Service Request";
			btnAddNewRequest.UseVisualStyleBackColor = true;
			btnAddNewRequest.Click += btnAddNewRequest_Click;
			// 
			// listViewServiceRequests
			// 
			listViewServiceRequests.Columns.AddRange(new ColumnHeader[] { columnHeaderID, columnHeaderDescription, columnHeaderStatus, columnHeaderPriority });
			listViewServiceRequests.FullRowSelect = true;
			listViewServiceRequests.Location = new Point(12, 12);
			listViewServiceRequests.Name = "listViewServiceRequests";
			listViewServiceRequests.Size = new Size(760, 400);
			listViewServiceRequests.TabIndex = 2;
			listViewServiceRequests.UseCompatibleStateImageBehavior = false;
			listViewServiceRequests.View = View.Details;
			listViewServiceRequests.SelectedIndexChanged += listViewServiceRequests_SelectedIndexChanged;
			// 
			// columnHeaderID
			// 
			columnHeaderID.Text = "Request ID";
			columnHeaderID.Width = 100;
			// 
			// columnHeaderDescription
			// 
			columnHeaderDescription.Text = "Description";
			columnHeaderDescription.Width = 400;
			// 
			// columnHeaderStatus
			// 
			columnHeaderStatus.Text = "Status";
			columnHeaderStatus.Width = 150;
			// 
			// columnHeaderPriority
			// 
			columnHeaderPriority.Text = "Priority";
			columnHeaderPriority.Width = 100;
			// 
			// ServiceRequestStatusForm
			// 
			ClientSize = new Size(784, 461);
			Controls.Add(btnAddNewRequest);
			Controls.Add(btnBack);
			Controls.Add(listViewServiceRequests);
			Name = "ServiceRequestStatusForm";
			Text = "Service Request Status";
			ResumeLayout(false);
		}
	}
}
