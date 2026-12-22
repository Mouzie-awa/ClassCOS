using System.Xml;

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
            //初始化文件路径
            string dir = Path.Combine(Application.StartupPath, "config");
            string TemplatePath = Path.Combine(dir, "Template.json");
            string SettingPath = Path.Combine(dir, "Setting.json");
            string TempPath = Path.Combine(dir, "Temp.json");

            //初始化文件夹
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            //初始化设置文件
            if ((!File.Exists(SettingPath)))
            {
                Global.ClassSizeX = 12;
                Global.ClassSizeY = 12;
                Global.WriteSetting("Setting.json");
            }
            else Global.ReadSetting("Setting.json");

            //初始化模板文件
            if (!File.Exists(TemplatePath))
            {
                //创建模板列表
                List<string> seatList = new List<string>();
                //初始化模板列表
                for (int i = 0; i < Global.ClassSizeY; i++)
                {
                    for (int j = 0; j < Global.ClassSizeX; j++)
                    {
                        seatList.Add("Aisle");
                    }
                }
                //存入数据
                Global.WriteData(seatList, "Template.json");
            }
            //删除临时文件
            if (File.Exists(TempPath)) File.Delete(TempPath);

        }
    }
}