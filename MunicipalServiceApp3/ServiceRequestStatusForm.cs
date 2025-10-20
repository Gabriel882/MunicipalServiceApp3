using MunicipalServiceApp3;
using System;
using System.Windows.Forms;

namespace MunicipalServiceApp3
{
	public partial class ServiceRequestStatusForm : Form
	{
		private ServiceRequestAVL serviceRequestTree;
		private ServiceRequestMaxHeap serviceRequestHeap;

		public ServiceRequestStatusForm()
		{
			InitializeComponent();
			serviceRequestTree = new ServiceRequestAVL();
			serviceRequestHeap = new ServiceRequestMaxHeap();

			// Insert sample data into AVL Tree and Max Heap
			serviceRequestTree.Insert(new ServiceRequest(1, "Water supply issue", "In Progress", "High"));
			serviceRequestTree.Insert(new ServiceRequest(2, "Road repair", "Completed", "Medium"));
			serviceRequestTree.Insert(new ServiceRequest(3, "Waste collection delay", "Pending", "Low"));

			serviceRequestHeap.Insert(new ServiceRequest(1, "Water supply issue", "In Progress", "High"));
			serviceRequestHeap.Insert(new ServiceRequest(2, "Road repair", "Completed", "Medium"));
			serviceRequestHeap.Insert(new ServiceRequest(3, "Waste collection delay", "Pending", "Low"));

			LoadServiceRequests();
		}

		private void LoadServiceRequests()
		{
			listViewServiceRequests.Items.Clear();

			// Use AVL Tree for sorted order
			serviceRequestTree.InOrderTraversal(request =>
			{
				ListViewItem item = new ListViewItem(request.RequestID.ToString());
				item.SubItems.Add(request.Description);
				item.SubItems.Add(request.Status);
				item.SubItems.Add(request.Priority);  // Add Priority column
				listViewServiceRequests.Items.Add(item);
			});
		}

		private void btnAddNewRequest_Click(object sender, EventArgs e)
		{
			// Open the ServiceRequestForm to add a new request
			ServiceRequestForm requestForm = new ServiceRequestForm();
			if (requestForm.ShowDialog() == DialogResult.OK)
			{
				// After saving, you can add the new request to the AVL tree and Max Heap
				ServiceRequest newRequest = requestForm.Request;

				// Insert into AVL Tree and Max Heap
				serviceRequestTree.Insert(newRequest);
				serviceRequestHeap.Insert(newRequest);

				// Reload the service requests
				LoadServiceRequests();
			}
		}

		private void btnBack_Click(object sender, EventArgs e)
		{
			// Close the current form (ServiceRequestStatusForm) and return to the main form
			this.Close(); // This closes the ServiceRequestStatusForm and returns to the previous form
		}

		private void listViewServiceRequests_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (listViewServiceRequests.SelectedItems.Count > 0)
			{
				var selectedItem = listViewServiceRequests.SelectedItems[0];
				var request = new ServiceRequest(
					int.Parse(selectedItem.Text),
					selectedItem.SubItems[1].Text,
					selectedItem.SubItems[2].Text,
					selectedItem.SubItems[3].Text);

				// Open the ServiceRequestForm to edit the selected request
				ServiceRequestForm requestForm = new ServiceRequestForm(request);
				if (requestForm.ShowDialog() == DialogResult.OK)
				{
					// After saving, update the request in the AVL Tree and Max Heap
					serviceRequestTree.Insert(requestForm.Request);
					serviceRequestHeap.Insert(requestForm.Request);

					// Reload the service requests
					LoadServiceRequests();
				}
			}
		}
	}
}
