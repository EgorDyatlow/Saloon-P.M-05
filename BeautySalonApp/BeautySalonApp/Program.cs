using System;
using System.Windows.Forms;
namespace BeautySalonApp;
static class Program
{
    [STAThread]
    static void Main()
    {
        AppDomain.CurrentDomain.SetData("DataDirectory", AppContext.BaseDirectory);
        ApplicationConfiguration.Initialize();
        System.Windows.Forms.Application.Run(new LoginForm());
    }
}
