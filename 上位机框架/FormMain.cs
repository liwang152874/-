using S7.Net;
using S7.Net.Types;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection.Emit;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using 上位机框架.子窗口;
using 上位机框架.自定义控件;

namespace 上位机框架
{
    public partial class FormMain : Form
    {

        public FormMain()
        {
            InitializeComponent();
            //主窗口创建时，同时创建了其他子窗口，并且实例化子窗口，子窗口构造器就会执行，注意子窗口的load事件不会执行。
            //子窗口要实现的功能，写到方法，在构造器调用，即可实现打开主窗口，执行所有的子窗口功能。
            //cancellationTokenSource = new CancellationTokenSource();//创建取消异步任务的对象

            userControl1 = new UserControl1主页();
            userControl2 = new UserControl2电炉();
            userControl3 = new UserControl3浇管();
            userControl4 = new UserControl4加料();
            userControl5 = new UserControl5浇注();
            userControl6 = new UserControl6历史曲线();
            userControl7 = new UserControl7记录();
            userControl8 = new UserControl8监控();
            userControl9 = new UserControl9参数();
            userControlalarm = new UserControlalarm();
            userControl燃气 = new UserControl燃气();



        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)//关窗前关闭所有异步任务，防止异常
        {

            Application.Exit();



        }
        //创建子窗口，并在必要时初始化时实例化调用，需要后台一直运行的，先取得数据再运行，如报警曲线等

        public UserControl1主页 userControl1;
        public UserControl2电炉 userControl2;
        public UserControl3浇管 userControl3;
        public UserControl4加料 userControl4;
        public UserControl5浇注 userControl5;
        public UserControl6历史曲线 userControl6;
        public UserControl7记录 userControl7;
        public UserControl8监控 userControl8;
        public UserControl9参数 userControl9;
        public UserControlalarm userControlalarm;
        public UserControl燃气 userControl燃气;



        #region 自制窗口标题拖动和最小化关闭
        //自制图片最小化关闭窗口
        private void Buttonmin_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void Buttonclose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        //panel事件中绑定以下两个动作，实现鼠标在panel拖动窗口
        private Point mpoint;
        private void panel4_MouseDown(object sender, MouseEventArgs e)
        {
            mpoint = new Point(e.X, e.Y);
        }
        private void panel4_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Location = new Point(this.Location.X + e.X - mpoint.X, this.Location.Y + e.Y - mpoint.Y);
            }
        }

        #endregion

        #region 窗口切换

        private void OpenUserControl(UserControl user)
        {


            this.panel2.Controls.Clear();
            this.panel2.Controls.Add(user);
            user.Show();
        }
        private void ShowBar(Button bt)
        {
            this.panel3.Visible = true;
            this.panel3.Location = new Point(bt.Location.X - 7, bt.Location.Y);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

            this.panel2.Controls.Clear();
            this.panel3.Visible = false;
            this.panel2.Controls.Add(label1);
            this.panel2.Controls.Add(label3);
        }

        private void hslLanternAlarm1_Click(object sender, EventArgs e)
        {

            this.panel3.Visible = true;
            this.panel3.Location = new Point(button报警.Location.X - 7, button报警.Location.Y);
            OpenUserControl(userControlalarm);

        }
        private void label报警计数_Click(object sender, EventArgs e)
        {
            this.panel3.Visible = true;
            this.panel3.Location = new Point(button报警.Location.X - 7, button报警.Location.Y);
            OpenUserControl(userControlalarm);
        }

        private void buttonhome_Click(object sender, EventArgs e)
        {

            OpenUserControl(userControl1);
            ShowBar(sender as Button);
        }

        private void button熔炉_Click(object sender, EventArgs e)
        {

            // OpenUserControl(userControl2);
            OpenUserControl(userControl燃气);
            ShowBar(sender as Button);
        }



        private void button浇管_Click(object sender, EventArgs e)
        {

            OpenUserControl(userControl3);
            ShowBar(sender as Button);
        }

        private void button加料_Click(object sender, EventArgs e)
        {

            OpenUserControl(userControl4);
            ShowBar(sender as Button);
        }

        private void button浇注_Click(object sender, EventArgs e)
        {

            OpenUserControl(userControl5);
            ShowBar(sender as Button);
        }
        private void button历史曲线_Click(object sender, EventArgs e)
        {

            OpenUserControl(userControl6);
            ShowBar(sender as Button);
        }

        private void button记录_Click(object sender, EventArgs e)
        {

            OpenUserControl(userControl7);
            ShowBar(sender as Button);
        }

        private void buttonIO监控_Click(object sender, EventArgs e)
        {

            OpenUserControl(userControl8);
            ShowBar(sender as Button);
        }

        private void button参数_Click(object sender, EventArgs e)
        {

            OpenUserControl(userControl9);
            ShowBar(sender as Button);
        }

        private void button报警_Click(object sender, EventArgs e)
        {

            OpenUserControl(userControlalarm);
            ShowBar(sender as Button);
        }










        #endregion

        public static bool dataget = false;
        public static ushort[] erword;
        public static byte[] IN;
        public static byte[] OUT;
        public static ushort[] AI;
        public static ushort[] AQ;
        public static string state;

        //新建PLC 并将PLC配置文件的变量循环读到字典DIC
        static string plcIP = ConfigurationManager.AppSettings["PLC_IP"];
        string path = ConfigurationManager.AppSettings["path"];
        public static Plc plc1 = new Plc(CpuType.S7200Smart, plcIP, 0, 1);
        public static Dictionary<string, string> Dic = new Dictionary<string, string>();

        private async void FormMain_Load(object sender, EventArgs e) //所有窗口加载的循环时间都用异步线程
        {
            //开启时先加载报警窗口，再关闭后加载主页，为了能够统计报警控件的行数
            this.panel2.Controls.Clear();
            this.panel2.Controls.Add(userControlalarm);
            userControlalarm.Show();
            this.panel2.Controls.Clear();
           // this.panel2.Controls.Add(userControl1);
            //userControl1.Show();

            this.panel2.Controls.Add(label1);
            this.panel2.Controls.Add(label3);

            Login login = new Login();
            login.ShowDialog();
            user();
            //expert();

            // UI更新不会卡顿，但整个while循环仍然是执行完成循环1次，故耗时操作会影响UI更新频率
            //await plc(); //耗时操作时，调用新的异步任务方法                                       
            //UI();
            await Task.WhenAll(Task.Run(async () => await plc()), UI());

        }

        async Task plc()
        {

            while (true)
            {
                Stopwatch stopwatch = new Stopwatch();
                stopwatch.Start();



                try
                {
                    // 连接 PLC
                    if (!plc1.IsConnected)
                    {
                        state = "PLC连接中...";
                        dataget = false;

                        plc1.Open();

                    }

                    // 读取寄存器中的数据
                    else
                    {
                        state = "PLC连接成功！";
                        Dic = IniToDic.plcreadini(plc1, path);

                        erword = (ushort[])plc1.Read(DataType.DataBlock, 1, 3300, VarType.Word, 10);

                        IN = (byte[])plc1.Read(DataType.Input, 0, 0, VarType.Byte, 8);
                        OUT = (byte[])plc1.Read(DataType.Output, 0, 0, VarType.Byte, 8);
                        AI = (ushort[])plc1.Read(DataType.Input, 0, 16, VarType.Word, 8);
                        AQ = (ushort[])plc1.Read(DataType.Output, 0, 32, VarType.Word, 8);
                        dataget = true;//dataget定义在读取字典后，避免变量未完成读取时进行后续操作，凡是读取字典变量的操作都加dataget条件

                        for (int i = 1; i < 6; i++)
                        {
                            Console.WriteLine(IN[i]);
                        }
                    }


                }
                catch (Exception ex)
                {

                    Console.WriteLine("读取 PLC 数据时出现异常：" + ex.Message);

                }
                stopwatch.Stop();
                // 输出执行时间
                Console.WriteLine("程序执行时间： " + stopwatch.Elapsed + "数量：" + Dic.Count);
                // 显示字典内容
                foreach (var variable in Dic)
                {
                    // Console.WriteLine($"{variable.Key}: {variable.Value}");
                }


                await Task.Delay(0);
            }



        }

        async Task UI()
        {

            while (true)
            {
                this.Invoke(new Action(() =>//在分支线程操作主线程UI控件
                {
                    try
                    {
                        labelstate.Text = state;
                        

                        if (Login.level != 0)
                        {
                            labelid.Text = Login.Users[Login.level].Item1;
                        }

                       
                        if (dataget && Dic["M_系统报警中"] == "True")
                        {
                            hslLanternAlarm1.Visible = true;
                            label报警计数.Visible = true;
                            label报警计数.Text = userControlalarm.GetDataGridViewRowCount().ToString();
                        }
                        else
                        {
                            label报警计数.Visible = false;
                            hslLanternAlarm1.Visible = false;
                        }
                       
                    }
                    catch { }

                }));
                await Task.Delay(100);
            }



        }

        #region //权限等级 对应的操作

        private void labelid_TextChanged(object sender, EventArgs e)
        {
            if (Login.level > 0)
            {
                user();
            }


             if (Login.level > 1)
            {
                admin();
            }

            if (Login.level > 2)
           
            {
                expert();
            }
            
        }



        //最高权限3 expert 123456 无限制
        //2级 admin 不允许修改工艺参数
        void expert()
        {
            userControl1.Enabled = true;
            userControl2.Enabled = true;
            userControl3.Enabled = true;
            userControl4.Enabled = true;
            userControl5.Enabled = true;
            userControl6.Enabled = true;
            userControl7.Enabled = true;
            userControl8.Enabled = true;
            userControl9.Enabled = true;
            userControl燃气.Enabled = true;
            userControlalarm.Enabled = true;
        }
        void admin()
        {
            userControl1.Enabled = true;
            userControl2.Enabled = true;
            userControl3.Enabled = true;
            userControl4.Enabled = true;
            userControl5.Enabled = true;
            userControl6.Enabled = true;
            userControl7.Enabled = true;
            userControl8.Enabled = true;
            userControl9.Enabled = true;
            userControl燃气.Enabled = true;
            userControlalarm.Enabled = true;

            userControl9.Enabled = false;
        }
        //1级 user 只能读
        void user()
        {
            userControl1.Enabled = false;
            userControl2.Enabled = false;
            userControl3.Enabled = false;
            userControl4.Enabled = false;
            userControl5.Enabled = false;
            userControl6.Enabled = false;
            userControl7.Enabled = false;
            userControl8.Enabled = false;
            userControl9.Enabled = false;
            userControl燃气.Enabled = false;
            userControlalarm.Enabled = false;


        }

        #endregion

        #region 登录账号
        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Login.level = 1;
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.ShowDialog();
        }

        #endregion



        #region 全局复位按钮
        private void button复位_MouseDown(object sender, MouseEventArgs e)
        {
            try
            {
                plc1.Write("M6.4", true);
            }
            catch { }
        }

        private void button复位_MouseUp(object sender, MouseEventArgs e)
        {
            try
            {
                plc1.Write("M6.4", false);
            }
            catch { }
        }


        #endregion
    }
}
