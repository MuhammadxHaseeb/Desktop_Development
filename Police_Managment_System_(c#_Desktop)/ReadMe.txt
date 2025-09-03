# Police Management System

🚀 How to Run

NOTE:
	Either Follow the steps to run or you can Watch the video.

1. Open in Visual Studio

   - Open `Policetutor.sln` in Visual Studio (not VS Code).
   - Ensure you have.NET Framework (Windows Forms) installed.

2. Database Setup

   - Inside the project, you will find the database file:

     ```
     Database/FinalTry
     ```
   - Open SQL Server Management Studio (SSMS) or SQL Server Object Explorer in Visual Studio.
   - Attach the `FinalTry.mdf` file to your SQL Server instance.

4. Update Connection String

   - Open `Connnection.cs` in the Data Layer.
   - Update the connection string with your SQL Server instance name and the attached database path, e.g.:

     ```csharp
     SqlConnection con = new SqlConnection(
         "Data Source=YOUR_SERVER_NAME;Initial Catalog=FinalTry;Integrated Security=True;Encrypt=False"
     );
     ```
   - Replace `YOUR_SERVER_NAME` with your local SQL Server instance (e.g., `DESKTOP-XXXX\\SQLEXPRESS`).

5. Run the Project

   - Press **F5** or click **Start Debugging** in Visual Studio.
   - Login using default credentials:

     - Admin: `Admin`
     - Password: `Password`

						------------------------------------------------------

