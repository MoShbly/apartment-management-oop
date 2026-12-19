namespace ApartmentManagement.Desktop;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        System.Windows.Forms.Application.Run(new Form { Text = "Apartman Arıza ve Talep Takip Sistemi" });
    }
}
