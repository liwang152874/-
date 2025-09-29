using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using S7.Net;
using System.Threading;
using System.Collections;
using System.Xml.Linq;
using System.IO;
using S7.Net.Types;
using System.Diagnostics;

namespace 上位机框架
{
    internal class IniToDic
    {

        // 读取数据库连接信息
        string connectionString = ConfigurationManager.ConnectionStrings["MyDBConnection"].ConnectionString;


       
        public  static Dictionary<string, string> plcreadini(Plc plc, string path)
        {
            Dictionary<int, string> iniDataName = new Dictionary<int, string>();
            List<DataItem> dataitemlist = new List<DataItem>();
           Dictionary<string, string> Dic = new Dictionary<string, string>();

            // 读取INI文件 格式 区间（DB1,IB,QB，MB), 变量名,类型,地址
            using (StreamReader sr = new StreamReader("data.ini"))
            {
                string line;
                int count = 0;
                int n = 0;
                int result = 0;
                int readOnce = 18;//测试最大19个参数 240限制

                while ((line = sr.ReadLine()) != null)
                {

                    string[] parts = line.Split(',');

                    if (parts.Length == 4) // 确保有两个部分
                    {
                        count++;
                        n++;
                        string[] adress = parts[3].Split('.');
                        string location = parts[0].Trim();
                        string name = parts[1].Trim();
                        string type = parts[2].Trim();
                        string addressX = adress[0].Trim();
                        string addressY = adress[1].Trim();



                        if (location.Contains("DB"))
                        {
                            int num = int.Parse(location.Substring(2));

                            if (type == "Int" || type == "Word")
                            {
                                DataItem var = new DataItem()
                                {
                                    DataType = DataType.DataBlock,
                                    VarType = VarType.Int,
                                    DB = num,
                                    BitAdr = 0,
                                    Count = 1,
                                    StartByteAdr = int.Parse(addressX),
                                    Value = new object()
                                };

                                dataitemlist.Add(var);

                            }
                            else if (type == "DInt" || type == "DWord")
                            {
                                DataItem var = new DataItem()
                                {
                                    DataType = DataType.DataBlock,
                                    VarType = VarType.DInt,
                                    DB = num,
                                    BitAdr = 0,
                                    Count = 1,
                                    StartByteAdr = int.Parse(addressX),
                                    Value = new object()
                                };

                                dataitemlist.Add(var);
                            }
                            else if (type == "Real")
                            {
                                DataItem var = new DataItem()
                                {
                                    DataType = DataType.DataBlock,
                                    VarType = VarType.Real,
                                    DB = num,
                                    BitAdr = 0,
                                    Count = 1,
                                    StartByteAdr = int.Parse(addressX),
                                    Value = new object()
                                };

                                dataitemlist.Add(var);
                            }
                            else if (type == "Bool")
                            {


                                DataItem var = new DataItem()
                                {
                                    DataType = DataType.DataBlock,
                                    VarType = VarType.Bit,
                                    DB = num,
                                    BitAdr = byte.Parse(addressY),
                                    Count = 1,
                                    StartByteAdr = int.Parse(addressX),
                                    Value = new object()
                                };

                                dataitemlist.Add(var);//将上述定义的PLC读取放入列表，下面使用多点读取 读取这个列表的所有变量

                            }



                        }

                        else if (location.Contains("IB"))
                        {



                            if (type == "Int" || type == "Word")
                            {
                                DataItem var = new DataItem()
                                {
                                    DataType = DataType.Input,
                                    VarType = VarType.Int,
                                    DB = 0,
                                    BitAdr = 0,
                                    Count = 1,
                                    StartByteAdr = int.Parse(addressX),
                                    Value = new object()
                                };

                                dataitemlist.Add(var);

                            }
                            else if (type == "DInt" || type == "DWord")
                            {
                                DataItem var = new DataItem()
                                {
                                    DataType = DataType.Input,
                                    VarType = VarType.DInt,
                                    DB = 0,
                                    BitAdr = 0,
                                    Count = 1,
                                    StartByteAdr = int.Parse(addressX),
                                    Value = new object()
                                };

                                dataitemlist.Add(var);
                            }
                            else if (type == "Real")
                            {
                                DataItem var = new DataItem()
                                {
                                    DataType = DataType.Input,
                                    VarType = VarType.Real,
                                    DB = 0,
                                    BitAdr = 0,
                                    Count = 1,
                                    StartByteAdr = int.Parse(addressX),
                                    Value = new object()
                                };

                                dataitemlist.Add(var);
                            }
                            else if (type == "Bool")
                            {

                                DataItem var = new DataItem()
                                {
                                    DataType = DataType.Input,
                                    VarType = VarType.Bit,
                                    DB = 0,
                                    BitAdr = byte.Parse(addressY),
                                    Count = 1,
                                    StartByteAdr = int.Parse(addressX),
                                    Value = new object()
                                };

                                dataitemlist.Add(var);

                            }

                        }
                        else if (location.Contains("QB"))
                        {

                            if (type == "Int" || type == "Word")
                            {
                                DataItem var = new DataItem()
                                {
                                    DataType = DataType.Output,
                                    VarType = VarType.Int,
                                    DB = 0,
                                    BitAdr = 0,
                                    Count = 1,
                                    StartByteAdr = int.Parse(addressX),
                                    Value = new object()
                                };

                                dataitemlist.Add(var);

                            }
                            else if (type == "DInt" || type == "DWord")
                            {
                                DataItem var = new DataItem()
                                {
                                    DataType = DataType.Output,
                                    VarType = VarType.DInt,
                                    DB = 0,
                                    BitAdr = 0,
                                    Count = 1,
                                    StartByteAdr = int.Parse(addressX),
                                    Value = new object()
                                };

                                dataitemlist.Add(var);
                            }
                            else if (type == "Real")
                            {
                                DataItem var = new DataItem()
                                {
                                    DataType = DataType.Output,
                                    VarType = VarType.Real,
                                    DB = 0,
                                    BitAdr = 0,
                                    Count = 1,
                                    StartByteAdr = int.Parse(addressX),
                                    Value = new object()
                                };

                                dataitemlist.Add(var);
                            }

                            else if (type == "Bool")
                            {


                                DataItem var = new DataItem()
                                {
                                    DataType = DataType.Output,
                                    VarType = VarType.Bit,
                                    DB = 0,
                                    BitAdr = byte.Parse(addressY),
                                    Count = 1,
                                    StartByteAdr = int.Parse(addressX),
                                    Value = new object()
                                };

                                dataitemlist.Add(var);

                            }
                        }

                        else if (location.Contains("MB"))
                        {

                            if (type == "Int" || type == "Word")
                            {
                                DataItem var = new DataItem()
                                {
                                    DataType = DataType.Memory,
                                    VarType = VarType.Int,
                                    DB = 0,
                                    BitAdr = 0,
                                    Count = 1,
                                    StartByteAdr = int.Parse(addressX),
                                    Value = new object()
                                };

                                dataitemlist.Add(var);

                            }
                            else if (type == "DInt" || type == "DWord")
                            {
                                DataItem var = new DataItem()
                                {
                                    DataType = DataType.Memory,
                                    VarType = VarType.DInt,
                                    DB = 0,
                                    BitAdr = 0,
                                    Count = 1,
                                    StartByteAdr = int.Parse(addressX),
                                    Value = new object()
                                };

                                dataitemlist.Add(var);
                            }
                            else if (type == "Real")
                            {
                                DataItem var = new DataItem()
                                {
                                    DataType = DataType.Memory,
                                    VarType = VarType.Real,
                                    DB = 0,
                                    BitAdr = 0,
                                    Count = 1,
                                    StartByteAdr = int.Parse(addressX),
                                    Value = new object()
                                };

                                dataitemlist.Add(var);
                            }

                            else if (type == "Bool")
                            {


                                DataItem var = new DataItem()
                                {
                                    DataType = DataType.Memory,
                                    VarType = VarType.Bit,
                                    DB = 0,
                                    BitAdr = byte.Parse(addressY),
                                    Count = 1,
                                    StartByteAdr = int.Parse(addressX),
                                    Value = new object()
                                };

                                dataitemlist.Add(var);

                            }
                        }

                        if (iniDataName.ContainsKey(count)) //将变量名称和序号存到字典 上面已将将要读的变量值顺序放入list
                        {
                            iniDataName[count] = name;
                        }
                        else
                        {
                            iniDataName.Add(count, name);
                        }



                        if (n >= readOnce)//每次读取的变量数量有限制，到了限制值后进行一次读取
                        {
                            result++;

                            if (result > 0)
                            {
                                //获取列表中指定的列，如第一次读18个，获取0-17，第二次获取18-35...
                                List<DataItem> dataitemlimit = dataitemlist.GetRange(readOnce * (result - 1), Math.Min(readOnce, dataitemlist.Count - readOnce * (result - 1)));
                               
                                   plc.ReadMultipleVars(dataitemlimit);
                                
                                


                            }
                            n = 0;

                        }




                    }
                   
                }


                //文本ini文件读完后，获取每次读18个参数后剩下未读的数据，再最后进行1次读取
                List<DataItem> firstTenItems1 = dataitemlist.GetRange(dataitemlist.Count - count % readOnce, count % readOnce);//读剩余值
                plc.ReadMultipleVars(firstTenItems1);



            }



            foreach (var pair in iniDataName)//遍历存放了变量序号 名称的字典 
            {
                int key = pair.Key;
                string valueFromOriginalDict = pair.Value;

                if (key <= dataitemlist.Count)//如果序号字典的序号小于变量值列表数量，在新字典中，将列表值依次放入字典的value，序号字典的名称放入新字典的key
                {
                    string newValue = dataitemlist[key - 1].Value.ToString();
                    Dic.Add(valueFromOriginalDict, newValue);
                }

            }





            return Dic;
        }
        // 读取 PLC 连接信息










    }
}
