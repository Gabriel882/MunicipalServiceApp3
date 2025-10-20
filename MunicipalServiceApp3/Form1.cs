using MunicipalServiceApp3;
using System;
using System.Windows.Forms;

namespace MunicipalServiceApp3
{
	public partial class Form1 : Form
	{
		public Form1()
		{
			InitializeComponent();
		}

		// This is the event handler for the Load event of the form
		private void Form1_Load(object sender, EventArgs e)
		{
			// Code to initialize the form when it loads
			// If no specific initialization is needed, this can be left empty
		}

		private void btnReportIssues_Click(object sender, EventArgs e)
		{
			MessageBox.Show("Implemented in Part 1", "Report Issues", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}

		private void btnLocalEvents_Click(object sender, EventArgs e)
		{
			MessageBox.Show("Implemented in Part 2", "Local Events", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}

		private void btnServiceRequestStatus_Click(object sender, EventArgs e)
		{
			ServiceRequestStatusForm statusForm = new ServiceRequestStatusForm();
			statusForm.Show();
		}
	}
}
