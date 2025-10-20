# Municipal Service Web Application
Project Overview

The Municipal Service Web Application is a C# Web Forms application designed to help residents report local issues, view upcoming events, and track the status of their service requests. The app features an intuitive interface with essential capabilities, such as issue reporting, status tracking, and event management.

It integrates various data structures like AVL Trees and Max Heaps to efficiently handle service requests based on priority and request ID. The app is built with ASP.NET Web Forms, making use of a ListView control to interact with and display service request data.

Implementation Report
1. Compilation, Running, and Usage
Compilation

Prerequisites:

Microsoft Visual Studio (Community/Professional Edition) or any IDE that supports C#.

.NET Framework 4.7 or higher (Recommended: .NET 5 or .NET 6 for newer versions of C#).

Ensure Windows OS for Windows Forms projects or use Mono for other platforms.

Steps to Compile:

Open the MunicipalServiceApplication3.sln project file in Visual Studio.

From the Solution Explorer, right-click on the solution and select Build Solution.

Ensure that there are no errors after building the project. If errors occur, check the Output window for more details.

Steps to Run:

After the successful build, click Start (Green Play button) in Visual Studio or press F5.

The application will launch, displaying the Main Form with options like Report Issues, Local Events, and Service Request Status.

Clicking on Service Request Status will take you to the service request page, where you can add new requests, edit or delete requests, and view their status.

Usage

Main Form:

Allows users to navigate to different sections of the Municipal Services Application: Report Issues, Local Events, and Service Request Status.

Service Request Status Form:

Displays a list of service requests with columns such as Request ID, Description, Status, and Priority.

Users can add a new request, edit an existing request, or view request details.

The Add New Service Request button opens the ServiceRequestForm, allowing the user to create a new service request.

Each request can be edited by selecting it and clicking the Edit button.

The Back button allows users to return to the main form or the previous page.

2. Data Structures Implementation and Explanation

The application uses several data structures to efficiently manage, display, and update service requests:

1. Binary Search Tree (BST) - ServiceRequestAVL:

Role: The AVL Tree (a self-balancing binary search tree) stores and maintains service requests in sorted order based on their Request ID.

Contribution to Efficiency:

Searching: AVL Tree enables search operations in O(log N) time, making it much faster than linear searches.

Insertion/Deletion: Operations occur in O(log N) time, improving overall efficiency.


2. Max Heap - ServiceRequestMaxHeap:

Role: The Max Heap prioritizes service requests based on their status (e.g., "High", "Medium", "Low").

Contribution to Efficiency:

Priority Queue: Helps efficiently manage the most urgent service requests, ensuring that high-priority issues are handled first.


3. ListView:

Role: The ListView control in the Windows Forms Application is used to display and interact with the list of service requests.

Contribution to Efficiency:

The ListView allows the user to view, sort, and filter service requests. It also provides interactive features like selecting, editing, and adding new requests.

Project Completion Report
1. Completion of the Project

The Municipal Services Application is complete and meets all major requirements outlined in the project:

Main Form: Provides navigation to Report Issues, Local Events, and Service Request Status sections.

Service Request Status:

Users can view, add, edit, and delete service requests.

Sorting and prioritization are implemented using AVL Tree (for sorted order by Request ID) and Max Heap (for prioritizing by status).

Back and Add New Service Request buttons enhance navigation.

2. Challenges Faced

Challenge 1: Data Structure Integration:

Solution: The AVL Tree efficiently manages sorted requests by Request ID, while the Max Heap prioritizes them by status. Both structures are updated simultaneously for optimal performance.

Challenge 2: Handling User Input and Validation:

Solution: Input validation ensures that all fields are filled correctly (e.g., Request ID as a numeric value), preventing errors when saving a service request.

Challenge 3: Ensuring User-Friendly Navigation:

Solution: The interface was designed with intuitive navigation features, including Back and Add New Service Request buttons, ensuring smooth transitions between forms.

3. Key Learnings

Data Structure Implementation: Gained experience in implementing AVL Trees and Max Heaps, improving my understanding of sorting, searching, and prioritization techniques.

Windows Forms Development: Improved skills in creating interactive forms and handling user input with controls like ListView and Button.

Error Handling and Validation: Learned to handle input validation and error management effectively to prevent runtime issues.

UI/UX Design: Developed insights into creating a user-friendly interface that balances usability and functionality.

Technology Recommendations
1. Additional Technologies to Enhance Functionality:

Database Integration (SQL Server / SQLite):

Recommendation: Integrate a relational database (e.g., SQL Server or SQLite) for persistent storage and better performance at scale.

Justification: Databases provide better persistence and scalability compared to in-memory data structures like AVL Tree or Max Heap.

Web API Integration:

Recommendation: Develop a Web API using ASP.NET Core to allow cross-platform use and real-time updates.

Justification: A Web API enables access to the application on web and mobile platforms, offering real-time data synchronization.

Cloud Integration (Azure / AWS):

Recommendation: Use cloud platforms like Azure or AWS for centralized data management and high availability.

Justification: Cloud storage supports scalability and secure data management.

Responsive UI using WPF or UWP:

Recommendation: Migrate from Windows Forms to WPF or UWP for more modern, responsive interfaces.

Justification: WPF/UWP supports rich UI designs and cross-device compatibility.

Conclusion

The Municipal Service Application provides a fully functional solution for managing and tracking service requests. The use of AVL Trees and Max Heaps ensures efficient handling of requests by ID and priority. Key learnings from this project include data structure implementation, Windows Forms development, error handling, and UI/UX design. Moving forward, the integration of databases, cloud services, and APIs would further enhance the application's performance and scalability.
