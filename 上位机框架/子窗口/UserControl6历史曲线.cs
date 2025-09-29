using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using 上位机框架.自定义控件;

namespace 上位机框架.子窗口
{
    public partial class UserControl6历史曲线 : UserControl
    {
        public UserControl6历史曲线()
        {
            InitializeComponent();
            UserFunction();
            listBox1.SelectedIndex = 0;
            CreateTemperatureTable();
        }

        //string connectionString = "Data Source=E:\\C#learning\\SQLite\\temp.sqlite";
        string connectionString =Data.connectionString;//未具名文件夹地址时，在bin-debug文件夹下创建

        public void CreateTemperatureTable() //创建名称为temp 列为时间 温度1 温度2...数据库表格
        {
            string createTableQuery = @"
            CREATE TABLE IF NOT EXISTS temp (
                时间 DATETIME,
                温度1 TEXT,
                温度2 TEXT,
                温度3 TEXT,
                温度4 TEXT,
                温度5 TEXT,
                温度6 TEXT,
                温度7 TEXT,
                温度8 TEXT,
                温度9 TEXT,
                温度10 TEXT,
                温度11 TEXT,
                温度12 TEXT,
                温度13 TEXT,
                温度14 TEXT,
                温度15 TEXT
            )";

            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                using (SQLiteCommand command = new SQLiteCommand(createTableQuery, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        //数据记录的开始和停止
        bool a = true;
        private void button5_Click(object sender, EventArgs e)
        {
            if (a)
            {
                a = false;
                button5.Text = "已停止记录";
                button5.BackColor = Color.White;
            }
            else
            {
                a = true;
                button5.Text = "数据记录中";
                button5.BackColor = Color.Lime;
            }
        }



        private void UserFunction()//将温度时间循环存入数据库
        {


            Task.Run(async () => //PLC循环连接和读写数据
           {
               while (true)
               {
                   if (a && FormMain.dataget)
                   {
                       using (SQLiteConnection connection = new SQLiteConnection(connectionString)) //using方法结束后可以释放资源
                       {
                           connection.Open();
                           string insertQuery = "INSERT INTO temp  ( 时间,温度1,温度2,温度3) VALUES (@dt,@value1,@value2,@value3)";
                           using (SQLiteCommand command = new SQLiteCommand(insertQuery, connection))
                           {
                               command.Parameters.AddWithValue("@dt", DateTime.Now);
                               command.Parameters.AddWithValue("@value1", FormMain.Dic["I实际温度一"]);
                               command.Parameters.AddWithValue("@value2", FormMain.Dic["I实际温度二"]);
                               command.Parameters.AddWithValue("@value3", FormMain.Dic["I实际温度三"]);


                               command.ExecuteNonQuery();//写指令返回值为写入的行数
                           }
                       }
                   }

                   await Task.Delay(2000);




               }
           });
        }


       
        private void button4_Click(object sender, EventArgs e)//查询数据到曲线显示
        {
            string start = dateTimePicker1.Value.ToString("yyyy-MM-dd HH:mm:ss");
            string end = dateTimePicker2.Value.ToString("yyyy-MM-dd HH:mm:ss");
            var data = listBox1.SelectedIndices;//选择框选中的索引列表
            hslCurveHistory1.RemoveAllCurve();

            //注意时间格式需要设置成这样才能在数据库查询比较 界面显示时分秒需要改format-custom customformat-yyyy-MM-dd HH:mm:ss
           
            var timeList = new List<DateTime>();
            var tempList1 = new List<float>();
            var tempList2 = new List<float>();
            var tempList3 = new List<float>();
            

           
            try
            {
                //基础的读指令，附带方法用来迭代每行数据，可以指定列名列号来提取，行数顺序
                //另外sqldataadapter指令封装了连接数据库，使用时无需再连接，且读出来的是存放内存的数据集
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                   
                    connection.Open();
                    string query = $"SELECT * FROM temp WHERE 时间 >= '{start}' AND 时间 <='{end}'";

                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {

                            while (reader.Read())
                            {
                                DateTime dt = reader.GetDateTime(0);
                                
                                    if (data.Contains(0))//选择的索引列表中包含时，添加数据到数据列表
                                    {
                                        float temp1 = float.Parse(reader.GetString(1));
                                        tempList1.Add(temp1);
                                    }
                                    if (data.Contains(1))
                                    {
                                        float temp2 = float.Parse(reader.GetString(2));
                                        tempList2.Add(temp2);
                                    }
                                   if (data.Contains(2))
                                    {
                                        float temp3 = float.Parse(reader.GetString(3));
                                        tempList3.Add(temp3);
                                    }
                                    // 可以根据需要继续添加其他索引的判断和操作
                                
                                
                                
                               

                                timeList.Add(dt);
                                
                            }
                        }

                    }
                }
                //将数据列表转换成数组
                DateTime[] timeArray = timeList.ToArray();
                float[] temparray1 = tempList1.ToArray();
                float[] temparray2 = tempList2.ToArray();
                float[] temparray3 = tempList3.ToArray();

                hslCurveHistory1.SetLeftCurve("温度1", temparray1, Color.DodgerBlue, HslControls.CurveStyle.Curve,"{0:F1} ℃");
                hslCurveHistory1.SetLeftCurve("温度2", temparray2, Color.Lime, HslControls.CurveStyle.Curve,"{0:F1} ℃");
                hslCurveHistory1.SetLeftCurve("温度3", temparray3, Color.Red, HslControls.CurveStyle.Curve, "{0:F1} ℃");

               

                hslCurveHistory1.SetDateTimes(timeArray);
                hslCurveHistory1.RenderCurveUI();
            }
            catch { }



        }

        private void button3_Click(object sender, EventArgs e)//清空数据
        {

            DialogResult result = MessageBox.Show("确定要执行操作吗？", "确认操作", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            // 根据用户的选择执行相应的操作
            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SQLiteConnection connection = new SQLiteConnection(connectionString)) //using方法结束后可以释放资源
                    {
                        connection.Open();
                        string delQuery = " DELETE FROM temp";
                        using (SQLiteCommand command = new SQLiteCommand(delQuery, connection))
                        {
                            command.ExecuteNonQuery();//写指令返回值为写入的行数
                        }

                        //string DELQuery = "DBCC CHECKIDENT (temp, RESEED, 0)";
                        //using (SqlCommand command = new SqlCommand(DELQuery, connection))
                        //{
                        //    command.ExecuteNonQuery();//写指令返回值为写入的行数
                        //}
                    }
                }
                catch { }
            }

             
        }


        #region 导出datatable到EXCEL
      
        
        private ExcelHelper excelHelper;
        private DataTable ConvertToDataTable( string start, string end)//将数据库指定表格的数据从开始时间到结束时间导出到datatable
        {

            DataTable dataTable = new DataTable();

            dataTable.Columns.Add("时间", typeof(DateTime));//定义datatable的列
            dataTable.Columns.Add("温度1", typeof(float));
            dataTable.Columns.Add("温度2", typeof(float));
            dataTable.Columns.Add("温度3", typeof(float));
            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string query = $"SELECT * FROM temp WHERE 时间 >= '{start}' AND 时间 <='{end}'";

                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())//读取数据库，将数据库的列提取，然后放入datatable的行
                            {
                                DateTime dt = reader.GetDateTime(0);
                                float temp1 = float.Parse(reader.GetString(1));
                                float temp2 = float.Parse(reader.GetString(2));
                                float temp3 = float.Parse(reader.GetString(3));

                                // 添加行数据
                                dataTable.Rows.Add(dt, temp1,temp2,temp3);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            return dataTable;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string start = dateTimePicker1.Value.ToString("yyyy-MM-dd HH:mm:ss");
            string end = dateTimePicker2.Value.ToString("yyyy-MM-dd HH:mm:ss");
           
         
           DataTable dataTable= ConvertToDataTable(start,end);

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Excel Files (*.xlsx)|*.xlsx|All Files (*.*)|*.*";
            saveFileDialog.FilterIndex = 1;
            saveFileDialog.RestoreDirectory = true;

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                // 获取用户选择的文件路径
                string excelFilePath = saveFileDialog.FileName;

                // 创建 ExcelHelper 实例，传入用户选择的文件路径
                excelHelper = new ExcelHelper(excelFilePath);

                // 调用 DataTableToExcel 方法导出数据到 Excel
                string sheetName = "Sheet1";
                bool writeColumnNames = true; // 写入列名
                int rowCount = excelHelper.DataTableToExcel(dataTable, sheetName, writeColumnNames);

                // 检查导出结果
                if (rowCount > 0)
                {
                    MessageBox.Show($"导出成功，共导出 {rowCount} 行数据到 {excelFilePath} 文件中的 {sheetName} 工作表。", "导出成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("导出失败。", "导出失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }
        #endregion

        private void button当前时间_Click(object sender, EventArgs e)
        {
            dateTimePicker2.Value = DateTime.Now;
        }
    }
}
