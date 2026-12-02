namespace MVCConsoleApp.WindowsForm
{
    internal static class Program
    {
        // Needed by Windows Forms.
        [STAThread]
        // The program starts here.
        static void Main()
        {
            // Standard setup of a Windows Forms program.
            ApplicationConfiguration.Initialize();

            // Open the main window. The program ends when this window is closed.
            Application.Run(new FormPerson());
        }
    }
}
