using StudentPortal.Data;
using StudentPortal.Forms;

namespace StudentPortal
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // 1. Windows ke modern UI components (buttons, textboxes) ko enable karta hai.
            // Agar ye na likhein, to app Windows 98 jaisi dikhegi.
            Application.EnableVisualStyles();

            // 2. Text rendering ko GDI+ par set karta hai, jo framework mein standard hai.
            Application.SetCompatibleTextRenderingDefault(false);

            // 3. Aapka login form launch karta hai.
            Application.Run(new Forms.StudentSignUp_Form());
            //Application.Run(new Forms.OtherUniversityVerification());
            //Application.Run(new Forms.Login_Form());
            //Application.Run(new Forms.Admin_Dashboard());
            //Application.Run(new Forms.StudentDashboard());
           
            

        }
    }
}

            // Step 1: Define your exact connection string
            // (Replace "YourPassword" with your actual Postgres password)
            //string connectionString = "Host=localhost; Port=5432; Database=TaskPlanner; Username=postgres; Password=admin;";

            //// Step 2: Create the Database object
            //Database db = new Database(connectionString);

            //// Step 3: Run the test
            //bool isConnected = db.TestConnection();

            //if (isConnected)
            //{
            //    // Step 4a: Success! Open the first screen of the app.
            //    // Assuming your first form is named LoginForm
            //    Application.Run(new Login_Form(db));
            //}
            //else
            //{
            //    // Step 4b: Failure! Alert the user and shut down safely.
            //    MessageBox.Show(
            //        "Critical Error: Cannot connect to the database. Please contact IT support.",
            //        "System Boot Failure",
            //        MessageBoxButtons.OK,
            //        MessageBoxIcon.Error
            //    );
            //    // The app will naturally exit here because we did not call Application.Run()
            //}
            //// To customize application configuration such as set high DPI settings or default font,
            //// see https://aka.ms/applicationconfiguration.



        