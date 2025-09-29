using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using 上位机框架.自定义控件;
using System.Data.SQLite;
using System.IO;
using System.Text.RegularExpressions;
using System.Diagnostics;
using NPOI.SS.Formula.Functions;

namespace 上位机框架.子窗口

////////////////报警原理//////////////////////////
//手动创建alarmlist.ini配置 id，报警文本 程序将报警文本转换成textdictionay
//将报警文本列表textdictionay读取,并在自动创建data.sqlite中创建表格alarmlist中列出textdictionay内容
//将报警word数组转换成id号，且将word中的plc位变量对应起来，成为字典dic
//创建dictemp字典内容为dic，所有位变量初始false，保存上一次的dic进行对比

//////////////报警用法///////////////////////////
//手动创建alarmlist.ini配置 id，报警文本
//plc中报警位变量全部映射到新的报警word数组中，和上述的报警文本列表顺序id对应
//如V290.4--V3300.0 V290.5--V3300.1 报警数组即VW3300开始的10个word 160个报警


{
    public partial class UserControlalarm : UserControl
    {
        public UserControlalarm()
        {
            InitializeComponent();

            CreateAlarmTables(connectionString);

            //读取alarmlist.ini文件，并插入到sqlite中的alarmlist表格中
            InsertDataFromIni("alarmlist.ini");

            FetchDataFromDatabase(textDictionary);//将存在数据库的报警文本库读出到报警文本字典中，键和报警word对应 文本将和bool值对应

            //转换后的的id文本报警列表为字典textdictionay 控制台显示，即显示手动建的alarmlist.ini文件
            foreach (var variable in textDictionary)
            {
                Console.WriteLine($"{variable.Key}: {variable.Value}");
            }

            errorcurrent.Columns.Add("id", typeof(int));
            errorcurrent.Columns.Add("时间", typeof(System.DateTime));
            errorcurrent.Columns.Add("类型", typeof(bool));
            errorcurrent.Columns.Add("文本", typeof(string));

            panel2.Visible = true;
            panel1.Visible = false;

            //窗口加载后循环读报警变量和对比变量
            UserFunction();


            
        }

        //读取alarmlist.ini文件，并插入到sqlite中的alarmlist表格中
        public void InsertDataFromIni(string iniFilePath)
        {
            // 读取INI文件的内容
            List<string> lines = new List<string>();
            using (StreamReader reader = new StreamReader(iniFilePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    lines.Add(line);
                }
            }

            // 解析每一行数据并插入到数据库中
            string insertQuery = @"
            INSERT INTO alarmlist (id, 状态, 文本)
            VALUES (@id, @status, @text)";

            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                using (SQLiteCommand command = new SQLiteCommand(insertQuery, connection))
                {
                    foreach (string line in lines)
                    {
                        // 使用正则表达式匹配INI文件中的id、状态和文本
                        System.Text.RegularExpressions.Match match = Regex.Match(line, @"(\d+)\s+(\d+)\s+(.+)");

                        if (match.Success)
                        {
                            // 提取匹配到的数据
                            int id = int.Parse(match.Groups[1].Value);
                            int status = int.Parse(match.Groups[2].Value);
                            string text = match.Groups[3].Value;

                            // 设置参数并执行插入操作
                            command.Parameters.Clear();
                            command.Parameters.AddWithValue("@id", id);
                            command.Parameters.AddWithValue("@status", status);
                            command.Parameters.AddWithValue("@text", text);
                            command.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        //创建sqlite数据库表格 分别为alarmlist alarmhistory
        public void CreateAlarmTables(string connectionString)//在设定的数据库创建表格
        {
            string createAlarmListTableQuery = @"
            CREATE TABLE IF NOT EXISTS alarmlist (
                id INTEGER  ,
                状态 BIT ,
                文本 TEXT 
            )";

            

            string createAlarmHistoryTableQuery = @"
            CREATE TABLE IF NOT EXISTS alarmhistory (
                id INTEGER ,
                触发时间 DATETIME ,
                结束时间 DATETIME ,
                类型 BIT,
                文本 TEXT 
            )";
         
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                string checkTableExistsQuery = "SELECT name FROM sqlite_master WHERE type='table' AND name='alarmlist'";
                using (SQLiteCommand checkCommand = new SQLiteCommand(checkTableExistsQuery, connection))
                {
                    object result = checkCommand.ExecuteScalar();
                    if (result != null)
                    {
                        // 清空 alarmlist 表的数据
                        string truncateQuery = "DELETE FROM alarmlist";
                        using (SQLiteCommand truncateCommand = new SQLiteCommand(truncateQuery, connection))
                        {
                            truncateCommand.ExecuteNonQuery();
                            Debug.WriteLine("alarmlist 表数据已清空");
                        }
                    }
                }

                // 创建 alarmlist 表格
                using (SQLiteCommand command1 = new SQLiteCommand(createAlarmListTableQuery, connection))
                {
                    command1.ExecuteNonQuery();
                }

                // 创建 alarmhistory 表格
                using (SQLiteCommand command2 = new SQLiteCommand(createAlarmHistoryTableQuery, connection))
                {
                    command2.ExecuteNonQuery();
                }
            }

           
        }

        //新建实时报警表格，内存中存放 项目为报警控件中的列 id 时间 类型 文本
        DataTable errorcurrent = new DataTable();

        //SQLserver string connectionString = "Data Source=QHRG\\WINCC;Initial Catalog=winform;User ID=sa;Password=12345678";
        string connectionString = Data.connectionString;

        Dictionary<int, bool> dic = new Dictionary<int, bool>();//报警word字典 形式1，true 2,false....
        Dictionary<int, string> textDictionary = new Dictionary<int, string>();//报警文本列表字典 形式1，浇管入口跳闸 2，浇管入口断线....
        Dictionary<int, bool> dictemp = new Dictionary<int, bool>();//新建临时字典存储上一次的报警字典，同dic


        //将报警文本建立成键值对存数据库，读数据库存入字典中
        //从数据库alarmlist中按id文本读取然后建成字典textdictionary，即ini文件中建id文本的报警文本列表，然后把这些文本列表读进sqlite数据库
        void FetchDataFromDatabase(Dictionary<int, string> dictionary)
        {

            //SQLserver using (SqlConnection connection = new SqlConnection(connectionString))
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                string query = "SELECT id, 文本 FROM alarmlist";
                //SQLserver  SqlCommand command = new SqlCommand(query, connection);
                SQLiteCommand command = new SQLiteCommand(query, connection);

                connection.Open();
                //SQLserver SqlDataReader reader = command.ExecuteReader();
                SQLiteDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    int id = Convert.ToInt32(reader["id"]);
                    string text = reader["文本"].ToString();
                    dictionary[id] = text;

                }
            }
        }


        //将报警word数组分解成 ID和bool值的字典，如1，true 2,false....
        //给出报警数组,输出字典：每个位的状态,以二进制顺序排，不能word的位排，西门子word内位排列非顺序
        //低位到高位排列word[0]1-16 word[1]17-32 以此类推
        //将当前报警字数组分解成报警字典，序号和值 word中字节倒序后，位再倒序 结果字典0-15（0.0-1.7） 16-32（2.0-3.7）
        void erToDic(ushort[] x, Dictionary<int, bool> idStatus)
        {
            int m;
            for (m = 0; m < x.Length; m++)
            {
                string binary = Convert.ToString(x[m], 2).PadLeft(16, '0');//将一个整数数组x的第m个元素转换为16位二进制字符串，并在左侧用零填充，以确保字符串长度为16位
                binary = binary.Substring(8) + binary.Substring(0, 8); //前8位移到后面重新组合

                for (int i = 15; i >= 0; i--)
                {
                    int key = i + 1 + 16 * m;
                    // 检查每一位是否为1
                    if (idStatus.ContainsKey(key)) //检查是否存在键 存在时，只添加值，不存在时，键和值一起添加
                    {
                        if (binary[15 - i] == '1') idStatus[key] = true;
                        else idStatus[key] = false;
                    }
                    else
                    {
                        if (binary[15 - i] == '1') idStatus.Add(i + 1 + 16 * m, true);
                        else idStatus.Add(i + 1 + 16 * m, false);
                    }
                }
            }


        }




        private void button1_Click(object sender, EventArgs e)//清空历史报警
        {
            DialogResult result = MessageBox.Show("确定要执行操作吗？", "确认操作", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            // 根据用户的选择执行相应的操作
            if (result == DialogResult.Yes)
            {
                try
                {
                    //SQLserver using (SqlConnection connection = new SqlConnection(connectionString)) //using方法结束后可以释放资源
                    using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                    {
                        connection.Open();
                        string delQuery = " DELETE FROM alarmhistory WHERE id>0";
                        using (SQLiteCommand command = new SQLiteCommand(delQuery, connection))
                        {
                            command.ExecuteNonQuery();//写指令返回值为写入的行数
                        }


                    }
                }
                catch { }

            }


           
        }

        private void button2_Click(object sender, EventArgs e)//添加1条历史报警测试
        {
            //注意时间格式需要设置成这样才能在数据库查询比较 界面显示时分秒需要改format-custom customformat-yyyy-MM-dd HH:mm:ss
            string start = dateTimePicker1.Value.ToString("yyyy-MM-dd HH:mm:ss");
            string end = dateTimePicker2.Value.ToString("yyyy-MM-dd HH:mm:ss");

            DataTable dataTable = new DataTable();

            //基础的读指令，附带方法用来迭代每行数据，可以指定列名列号来提取，行数顺序
            //另外sqldataadapter指令封装了连接数据库，使用时无需再连接，且读出来的是存放内存的数据集
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                string query = $"SELECT * FROM alarmhistory WHERE 触发时间 >= '{start}' AND 触发时间 <='{end}'";

                // 创建 SqlDataAdapter 和 DataTable
                //SQLserver SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, connection);


                // 使用 SqlDataAdapter 填充 DataTable
                adapter.Fill(dataTable);

                // 将 DataTable 绑定到 DataGridView
                dataGridView2.DataSource = dataTable;
            }



        }

        private void button当前时间_Click(object sender, EventArgs e)
        {
            dateTimePicker2.Value = DateTime.Now;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            panel1.Visible = true;
            panel2.Visible = false;
            button3.BackColor = Color.FromArgb(192, 192, 255);
            button4.BackColor = Color.White;

        }

        private void button4_Click(object sender, EventArgs e)
        {
            panel2.Visible = true;
            panel1.Visible = false;

            button4.BackColor = Color.FromArgb(192, 192, 255);
            button3.BackColor = Color.White;
        }


        private void UserFunction()
        {

            int a = 0;
            Task.Run(async () =>
            {
                while (true)
                {
                    await Alarm(a);

                    await Task.Delay(10);
                }
            });
        }

        async Task Alarm(int a)
        {

            await Task.Run(() =>
            {
                if (FormMain.dataget && a == 0)//如果报警字读到，则进行分解和初始化
                {
                    a = 1;
                    erToDic(FormMain.erword, dic);// 初始化1，将当前报警字数组分解成报警字典，0-15（0.0-1.7） 16-32（2.0-3.7）

                    foreach (var variable in dic)
                    {
                       // Console.WriteLine($"dic:{variable.Key}: {variable.Value}"); //dic内容显示，形式1，true 2,false....
                    }

                    foreach (var key in dic.Keys) //初始化 把报警字典键放入临时字典 值全部false
                    {
                        if (!dictemp.ContainsKey(key))
                        {
                            dictemp.Add(key, false);
                        }


                    }
                }
                if (FormMain.dataget && a == 1)//如果报警字读到，则进行分解和初始化
                {


                    erToDic(FormMain.erword, dic);//循环更新报警word

                    foreach (var pair in dic)//遍历报警word，和临时报警word对比

                    {
                        int key = pair.Key;
                        bool value = pair.Value;
                        bool value2;
                        if (dictemp.TryGetValue(key, out value2))//临时报警word含有报警word的键时，进行对比
                        {
                            if (!value == value2)//报警word和临时报警word不同时
                            {
                                if (value)//报警word由0-1变化时
                                {
                                    //记录此时时间 键值 以及键值对应的报警字典文本 实时报警将记录存放内存的datatable 历史报警记录将记录存放数据库
                                    System.DateTime dt = System.DateTime.Now;
                                    int id = key;
                                    string rememberedString = textDictionary.ContainsKey(key) ? textDictionary[key] : "none";//如果报警word字典有，但报警文本字典没有就显示none

                                    errorcurrent.Rows.Add(id, dt, true, rememberedString);// 报警触发时存入内存的datatable（实时报警）

                                    //SQLserver using (SqlConnection connection = new SqlConnection(connectionString))
                                    using (SQLiteConnection connection = new SQLiteConnection(connectionString))//将报警触发存放入数据库
                                    {
                                        connection.Open();
                                        string insertQuery = "insert into alarmhistory (id,触发时间,类型,文本) values (@id,@time,@chufa,@text)";//报警触发时，新建1条数据
                                        using (SQLiteCommand command = new SQLiteCommand(insertQuery, connection))
                                        {
                                            command.Parameters.AddWithValue("@id", id);
                                            command.Parameters.AddWithValue("@time", dt);
                                            command.Parameters.AddWithValue("@text", rememberedString);
                                            command.Parameters.AddWithValue("@chufa", true);
                                            command.ExecuteNonQuery();//写指令返回值为写入的行数
                                        }

                                    }
                                }
                                else//报警word由1-0变化时
                                {
                                    System.DateTime dt = System.DateTime.Now;
                                    int id = key;
                                    string rememberedString = textDictionary.ContainsKey(key) ? textDictionary[key] : "none";

                                    DataRow[] rowdelete = errorcurrent.Select($"id={id}");//报警恢复时从datatable删除（实时报警）
                                    foreach (DataRow row in rowdelete) { row.Delete(); }

                                    using (SQLiteConnection connection = new SQLiteConnection(connectionString)) //将报警恢复存入数据库
                                    {
                                        connection.Open();
                                        string insertQuery = "update  alarmhistory set 结束时间=@time,类型=@chufa where id=@id";//报警恢复时，从触发的那条数据上更新项
                                        using (SQLiteCommand command = new SQLiteCommand(insertQuery, connection))
                                        {
                                            command.Parameters.AddWithValue("@id", id);
                                            command.Parameters.AddWithValue("@time", dt);
                                            command.Parameters.AddWithValue("@chufa", false);

                                            command.ExecuteNonQuery();//写指令返回值为写入的行数
                                        }

                                    }
                                }
                            }
                        }


                    }

                    foreach (var kvp in dic)//当前循环比较完后，将报警word字典全部放入临时报警字典
                    {
                        dictemp[kvp.Key] = kvp.Value;
                    }



                }

            });
        }//报警检测，实时报警存入datatable 历史报警存数据库



        void datagridview(DataTable dataTable)//更新datatable到datagridview
        {

            // 在 UI 线程上更新 DataGridView
            this.Invoke(new Action(() =>
            {
                DataTable dataTableCopy = dataTable.Copy();//！！！重要：在副本上进行绑定，如果绑定本体可能出现本体实时变化中值为空报错
                dataGridView1.DataSource = null; // 清空数据源


                if (FormMain.dataget && dataTableCopy != null && dataTableCopy.Rows.Count > 0)
                {

                    dataGridView1.DataSource = dataTableCopy;
                }

            }));
        }





        private void UserControlalarm_Load(object sender, EventArgs e)//报警UI加载时显示，未加载时存在报警dic内存
        {
            try
            {

            
           
            Task.Run(async () =>
            {
                while (true)
                {
                    this.Invoke(new Action(() =>
                    {

                        datagridview(errorcurrent);

                        ////注意时间格式需要设置成这样才能在数据库查询比较 界面显示时分秒需要改format-custom customformat-yyyy-MM-dd HH:mm:ss
                        //string start = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd HH:mm:ss");
                        //string end = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                        //DataTable dataTable = new DataTable();

                        ////基础的读指令，附带方法用来迭代每行数据，可以指定列名列号来提取，行数顺序
                        ////另外sqldataadapter指令封装了连接数据库，使用时无需再连接，且读出来的是存放内存的数据集
                        //using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                        //{
                        //    string query = $"SELECT * FROM alarmhistory WHERE 触发时间 >= '{start}' AND 触发时间 <='{end}'";

                        //    // 创建 SqlDataAdapter 和 DataTable
                        //    //SQLserver SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                        //    SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, connection);


                        //    // 使用 SqlDataAdapter 填充 DataTable
                        //    adapter.Fill(dataTable);

                        //    // 将 DataTable 绑定到 DataGridView
                        //    dataGridView2.DataSource = dataTable;
                        //}



                    }));


                    await Task.Delay(500); // UI刷新间隔


                }
            });

            }
            catch { }
        }


        public int GetDataGridViewRowCount()
        {
            return dataGridView1.Rows.Count-1;
        }

        
    }
}

