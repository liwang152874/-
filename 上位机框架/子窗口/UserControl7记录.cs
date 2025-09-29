using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Reflection.Emit;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 上位机框架.子窗口
{
    public partial class UserControl7记录 : UserControl
    {
        public UserControl7记录()
        {
            InitializeComponent();

        }

        

        string connectionString = Data.connectionString; // 未具名文件夹地址时，在bin-debug文件夹下创建

        public void CreateDataLog() // 创建名称为data_log的数据库表格
        {
            string createTableQuery = @"
            CREATE TABLE IF NOT EXISTS data_log (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                时间 DATETIME,
                变量 TEXT,
                值 TEXT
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

        private void LogVariableChange(string variableName, string previousValue, string currentValue)
        {
            string formattedValue = $"{previousValue}→{currentValue}"; // 格式化值为“改前值--改后值”

            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                // 插入到 SQLite 数据库
                string insertQuery = @"
                INSERT INTO data_log (时间, 变量, 值)
                VALUES (@时间, @变量, @值);";
                using (SQLiteCommand command = new SQLiteCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue("@时间", DateTime.Now);
                    command.Parameters.AddWithValue("@变量", variableName);
                    command.Parameters.AddWithValue("@值", formattedValue);

                    command.ExecuteNonQuery();
                }
            }

            // 从数据库重新加载数据到 DataGridView
            LoadDataFromDatabase( DateTime.Today.AddDays(-1), DateTime.Now);
        }

        private void LoadDataFromDatabase(DateTime? startDate = null, DateTime? endDate = null)
        {
            

            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string selectQuery;
                SQLiteCommand command;

                if (startDate.HasValue && endDate.HasValue)
                {
                    selectQuery = "SELECT 时间, 变量, 值 FROM data_log WHERE 时间 BETWEEN @StartDate AND @EndDate ORDER BY 时间 DESC";
                    command = new SQLiteCommand(selectQuery, connection);
                    command.Parameters.AddWithValue("@StartDate", startDate.Value);
                    command.Parameters.AddWithValue("@EndDate", endDate.Value);
                }
                else
                {
                    selectQuery = "SELECT 时间, 变量, 值 FROM data_log ORDER BY 时间 DESC";
                    command = new SQLiteCommand(selectQuery, connection);
                }

                using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(command))
                {
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    // 更新 DataGridView
                    if (this.IsHandleCreated)
                    {
                        this.Invoke(new Action(() =>
                        {
                            // 清空 DataGridView 的列
                            dataGridView1.Columns.Clear();
                            // 自动生成列
                            dataGridView1.AutoGenerateColumns = true;
                            dataGridView1.DataSource = dataTable;

                            // 设置每列的宽度
                            if (dataGridView1.Columns.Count > 0)
                            {
                                dataGridView1.Columns[0].Width = 200; // 设置“时间”列宽度为150
                                dataGridView1.Columns[1].Width = 200; // 设置“变量”列宽度为100
                                dataGridView1.Columns[2].Width = 100; // 设置“值”列宽度为120
                            }
                        }));
                    }
                }
            }
        }

        private void UserFunction()
        {
            // 创建数据库表格
            CreateDataLog();

            // 初始化时从数据库加载数据
            LoadDataFromDatabase(DateTime.Today.AddDays(-1), DateTime.Now);
        }

        private void UserControl7记录_Load(object sender, EventArgs e)
        {
            UserFunction();

            Task.Run(async () => // PLC循环连接和读写数据
            {
                // 定义需要监测的参数列表

                string[] parameterNames = { "M实际悬停频率", "M实际增量频率", "MR_实际浇注时间", "DR_浇注完成延迟设定" };
                string[] previousValues = new string[parameterNames.Length];

                // 初始化初始值
                for (int i = 0; i < parameterNames.Length; i++)
                {
                    previousValues[i] = FormMain.Dic[parameterNames[i]];
                }

                while (true)
                {
                   
                        for (int i = 0; i < parameterNames.Length; i++)
                        {
                            string currentValue = FormMain.Dic[parameterNames[i]];

                            if (currentValue != previousValues[i])
                            {
                                LogVariableChange(parameterNames[i], previousValues[i], currentValue);
                                previousValues[i] = currentValue;
                            }

                            if (this.IsHandleCreated)
                            {
                                this.Invoke(new Action(() =>
                                {
                                    switch (parameterNames[i])
                                    {
                                        case "M实际悬停频率":


                                            break;
                                        case "M实际增量频率":


                                            break;
                                        case "MR_实际浇注时间":


                                            break;
                                        case "DR_浇注完成延迟设定":

                                            break;
                                        //case "D温度设置三":

                                        //    break;
                                        //case "D温度设置三":

                                        //    break;
                                        //case "D温度设置三":

                                        //    break;
                                        //case "D温度设置三":

                                        //    break;
                                        //case "D温度设置三":

                                        //    break;
                                        //case "D温度设置三":

                                        //    break;
                                        //case "D温度设置三":

                                        //    break;
                                        //case "D温度设置三":

                                        //    break;
                                        //case "D温度设置三":

                                        //    break;



                                    }
                                }));
                            }
                        }
                    

                    await Task.Delay(100); // UI刷新间隔
                }
            });
        }


        private void buttonClearData_Click(object sender, EventArgs e)
        {
            // 确认是否清空数据
            DialogResult result = MessageBox.Show("确定要清空数据库中的所有数据吗？", "确认清空", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string deleteQuery = "DELETE FROM data_log";
                    using (SQLiteCommand command = new SQLiteCommand(deleteQuery, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }

                // 重新加载数据到 DataGridView
                LoadDataFromDatabase(DateTime.Today.AddDays(-1), DateTime.Now);
            }


        }

        private void button当前时间_Click(object sender, EventArgs e)
        {
            dateTimePicker2.Value = DateTime.Now;
        }

        private void button数据查询_Click(object sender, EventArgs e)
        {
            LoadDataFromDatabase(dateTimePicker1.Value, dateTimePicker2.Value);
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        
    }
}