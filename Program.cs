namespace ClassCOS
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            //初始化文件
            InitializeFile();
            //初始化应用程序配置
            ApplicationConfiguration.Initialize();
            //启动应用程序
            Application.Run(new Main());
        }
        
        static void InitializeFile()
        {
            //初始化文件夹和文件
            string dir = Path.Combine(Application.StartupPath, "config");
            string TemplatePath = Path.Combine(dir, "Template.json");
            string DataPath = Path.Combine(dir, "Data.json");
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            if ((!Directory.Exists(TemplatePath)))
            {
                File.Create(TemplatePath).Dispose();
            }
            if ((!Directory.Exists(DataPath)))
            {
                File.Create(DataPath).Dispose();
            }
        }
    }
}