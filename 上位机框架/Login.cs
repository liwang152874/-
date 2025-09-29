using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 上位机框架
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
           

        }

        #region 自制窗口标题拖动和最小化关闭
        //自制图片最小化关闭窗口
        private void Button1_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void Button2_Click(object sender, EventArgs e)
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
        public static Dictionary<int, Tuple<string, string>> Users = new Dictionary<int, Tuple<string, string>>()
        {
                 { 1, Tuple.Create("user","123456") },
                 { 2, Tuple.Create("admin", "123456") },
                 { 3, Tuple.Create("expert","123456") }
        };



        //string expert = "expert", codeexpert = "123456";
        //string admin = "admin",codeadmin="123456";
        //string user = "user", codeuser = "123456";

        public static int level = 0;
        private void login()
        {
            bool found = false;
            foreach (var user in Users)
            {
                if (textBox1.Text == user.Value.Item1 && textBox2.Text == user.Value.Item2)
                {
                    level = user.Key;
                    found = true;
                    break;
                }
            }

            if (found)
            {
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("密码错误！");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            login();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (level <1 )
            {
                Application.Exit();
            }
            else { this.Close(); }
            
            
        }

        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                login();
            }




        }

    }
}
