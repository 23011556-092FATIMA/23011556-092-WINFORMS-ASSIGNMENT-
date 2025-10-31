using QuizApplication;

public static class Program
{
    public static string UserName = "";
    public static int Score = 0;

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new LoginForm());
    }
}
