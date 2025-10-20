namespace MunicipalServiceApp3
{
	public class ServiceRequest
	{
		public int RequestID { get; set; }
		public string Description { get; set; }
		public string Status { get; set; }
		public string Priority { get; set; }
		public DateTime CreatedDate { get; set; }
		public DateTime? StatusChangedDate { get; set; }

		// Constructor
		public ServiceRequest(int requestId, string description, string status, string priority = "Low")
		{
			RequestID = requestId;
			Description = description;
			Status = status;
			Priority = priority;
			CreatedDate = DateTime.Now; // Set created date to current date/time
			StatusChangedDate = null; // Initially, status change date is null
		}
	}
}
