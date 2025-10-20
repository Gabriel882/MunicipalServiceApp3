using MunicipalServiceApp3;
using System;
using System.Windows.Forms;

namespace MunicipalServiceApp3
{
	public partial class ServiceRequestForm : Form
	{
		public ServiceRequest Request { get; set; }

		public ServiceRequestForm(ServiceRequest request = null)
		{
			InitializeComponent();

			if (request != null)
			{
				Request = request;
				txtRequestID.Text = request.RequestID.ToString();
				txtDescription.Text = request.Description;
				cmbStatus.SelectedItem = request.Status;
				cmbPriority.SelectedItem = request.Priority;
			}
			else
			{
				Request = new ServiceRequest(0, "", "Pending", "Low");
			}
		}

		// This is the Load event handler
		private void ServiceRequestForm_Load(object sender, EventArgs e)
		{
			// You can add logic here if needed when the form is loaded.
		}

		private void btnSave_Click(object sender, EventArgs e)
		{
			// Validate the inputs
			if (string.IsNullOrEmpty(txtRequestID.Text) || string.IsNullOrEmpty(txtDescription.Text) || cmbStatus.SelectedItem == null || cmbPriority.SelectedItem == null)
			{
				MessageBox.Show("Please fill in all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return; // Exit the method if any field is empty
			}

			int requestId;
			if (!int.TryParse(txtRequestID.Text, out requestId))
			{
				MessageBox.Show("Please enter a valid Request ID (numeric).", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return; // Exit the method if the Request ID is not a valid integer
			}

			// All fields are valid, proceed to save the service request
			Request.RequestID = requestId;
			Request.Description = txtDescription.Text;
			Request.Status = cmbStatus.SelectedItem.ToString();
			Request.Priority = cmbPriority.SelectedItem.ToString();

			// Close the form after saving
			this.DialogResult = DialogResult.OK;
			this.Close();
		}

		private void btnBack_Click(object sender, EventArgs e)
		{
			// Close the current form (ServiceRequestForm) and return to the previous form (ServiceRequestStatusForm)
			this.Close(); // This closes the ServiceRequestForm and returns to the previous form
		}

	}
}
