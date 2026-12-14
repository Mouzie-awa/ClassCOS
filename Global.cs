using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace ClassCOS
{
    public static class Global
    {
        public static int ClassSizeX = 0;
        public static int ClassSizeY = 0;

        public class Seat
        {
            public int X=0;
            public int Y=0;
            public string State="";
        }

        public static void WriteData(List <Seat>In,string FileName)
        {
            //定义json变量
            var json = new JsonObject();
            //存入单元格数据
            {
                int num = 0;
                for (int i = 0; i < ClassSizeX; i++)
                {
                    for (int j = 0; j < ClassSizeY; j++)
                    {
                        //初始化单元名
                        json[num.ToString()] = new JsonObject();
                        json[num.ToString()]["X"] = In[num].X;
                        json[num.ToString()]["Y"] = In[num].Y;
                        json[num.ToString()]["State"] = In[num].State;
                        num++;
                    }
                }
            }
            //设置绝对路径
            string dir = Path.Combine(Application.StartupPath, "config");
            //设置文件路径
            string path = Path.Combine(dir, FileName);
            //创建config文件夹
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            //将json数据写入文件
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            File.WriteAllText(path, json.ToJsonString(options));
        }
        public static void ReadData(List <Seat>In,string FileName)
        {
            //清除List
            In.Clear();
            //设置绝对路径
            string dir = Path.Combine(Application.StartupPath, "config");
            //设置文件路径
            string path = Path.Combine(dir, FileName);

            string GetFile_S = File.ReadAllText(path);//读取

            JsonNode? GetFile_J = JsonNode.Parse(GetFile_S);//解析

            //提取单元格数据
            {
                int num = 0;
                for (int i = 0; i < ClassSizeX; i++)
                {
                    for (int j = 0; j < ClassSizeY; j++)
                    {
                        In.Add(new Seat {
                            X = GetFile_J[num.ToString()]["X"].GetValue<int>(),
                            Y = GetFile_J[num.ToString()]["Y"].GetValue<int>(),
                            State = GetFile_J[num.ToString()]["State"].GetValue<string>() 
                        });
                        num++;
                    }
                }
            }
        }

        public static void WriteSetting(string FileName)
        {
            //定义json变量
            var json = new JsonObject();
            //存入班级尺寸
            json["ClassSizeX"] = ClassSizeX;
            json["ClassSizeY"] = ClassSizeY;
            //设置绝对路径
            string dir = Path.Combine(Application.StartupPath, "config");
            //设置文件路径
            string path = Path.Combine(dir, FileName);
            //创建config文件夹
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            //将json数据写入文件
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            File.WriteAllText(path, json.ToJsonString(options));
        }
        public static void ReadSetting(string FileName)
        {
            //设置绝对路径
            string dir = Path.Combine(Application.StartupPath, "config");
            //设置文件路径
            string path = Path.Combine(dir, FileName);

            string GetFile_S = File.ReadAllText(path);//读取

            JsonNode? GetFile_J = JsonNode.Parse(GetFile_S);//解析

            //提取班级尺寸
            ClassSizeX = GetFile_J["ClassSizeX"].GetValue<int>();
            ClassSizeY = GetFile_J["ClassSizeY"].GetValue<int>();
        }
    }
}