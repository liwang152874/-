using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using 上位机框架.弹窗;
using 上位机框架.自定义控件;

namespace 上位机框架.子窗口
{
    public partial class UserControl燃气 : UserControl
    {
        public UserControl燃气()
        {
            InitializeComponent();
            newform();
        }

        private static Heatcurve5 q5;
        private static Heatcurve6 q6;
        private static Heatcurve7 q7;
        private static Heatcurve8 q8;

        void newform()
        {
            q5 = new Heatcurve5();
            q6 = new Heatcurve6();
            q7 = new Heatcurve7();
            q8 = new Heatcurve8();

            panel1.Controls.Clear();
            q5.TopLevel = false;
            q6.TopLevel = false;
            q7.TopLevel = false;
            q8.TopLevel = false;

            panel1.Controls.Add(q5);
            q5.Show();
        }
        private void button曲线5_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();
            panel1.Controls.Add(q5);
            q5.Show();
        }
        private void button曲线6_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();
            panel1.Controls.Add(q6);
            q6.Show();
        }

        private void button曲线7_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();
            panel1.Controls.Add(q7);
            q7.Show();

        }

        private void button曲线8_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();
            panel1.Controls.Add(q8);
            q8.Show();
        }

        private void button曲线9_Click(object sender, EventArgs e)
        {

        }

        private void UserControl燃气_Load(object sender, EventArgs e)
        {
            try
            {


                //按钮及输入框写入PLC事件触发

                Ctr.TxtBox(textBox炉膛温度, "DB1.DBD1330", FormMain.plc1, "real", 0, 900);
                Ctr.TxtBox(textBox镁液温度, "DB1.DBD1334", FormMain.plc1, "real", 0, 750);
                Ctr.TxtBox(textBox升温速率温度, "DB1.DBD1338", FormMain.plc1, "real", 0, 15);
                Ctr.TxtBox(textBox升温速率时间, "DB1.DBD8036", FormMain.plc1, "real", 6, 50);
                Ctr.TxtBox(textBox左燃烧时间, "DB1.DBD8028", FormMain.plc1, "real", 0, 999);
                Ctr.TxtBox(textBox右燃烧时间, "DB1.DBD8024", FormMain.plc1, "real", 0, 999);

                Ctr.ButtonReset(button开启风机, "DB1.DBX1327.7", FormMain.plc1);
                Ctr.ButtonReset(button关闭风机, "DB1.DBX1328.0", FormMain.plc1);
                Ctr.ButtonReset(button炉膛升温, "DB1.DBX1328.1", FormMain.plc1);
                Ctr.ButtonReset(button镁液控温, "DB1.DBX1328.2", FormMain.plc1);
                Ctr.ButtonReset(button关闭加热, "DB1.DBX1328.3", FormMain.plc1);







                Task.Run(async () =>
                {
                    while (true)
                    {
                        if (FormMain.dataget)
                        {





                            this.Invoke(new Action(() =>
                            {

                                // //读变量循环更新按钮颜色

                                textBox炉膛温度.Text = FormMain.Dic["D_炉膛升温设定值"];
                                textBox镁液温度.Text = FormMain.Dic["D_浇铸室镁液温度设定值"];
                                textBox升温速率温度.Text = FormMain.Dic["D_炉膛升温速率单位温度"];
                                textBox升温速率时间.Text = FormMain.Dic["DR_燃气升温速率时间"];
                                textBox左燃烧时间.Text = FormMain.Dic["DR_左燃烧时间"];
                                textBox右燃烧时间.Text = FormMain.Dic["DR_右燃烧时间"];

                                Ctr.ButtonColor(button开启风机, bool.Parse(FormMain.Dic["Q_风机开启接触器"]));
                                Ctr.ButtonColor(button关闭风机, bool.Parse(FormMain.Dic["H_关闭风机"]));
                                Ctr.ButtonColor(button炉膛升温, bool.Parse(FormMain.Dic["M_炉膛控温读"]));
                                Ctr.ButtonColor(button镁液控温, bool.Parse(FormMain.Dic["M_镁液控温读"]));
                                Ctr.ButtonColor(button关闭加热, bool.Parse(FormMain.Dic["H_关闭控温"]));


                                Ctr.LabelColor(label大风吹扫, bool.Parse(FormMain.Dic["M_大风吹扫中"]));
                                Ctr.LabelColor(label请求点火, bool.Parse(FormMain.Dic["M_烧嘴点火中"]));
                                Ctr.LabelColor(label左换向阀, bool.Parse(FormMain.Dic["Q_左热空气换向阀"]));   
                                Ctr.LabelColor(label右换向阀, bool.Parse(FormMain.Dic["Q_右热空气换向阀"]));
                                Ctr.LabelColor(label左点火, bool.Parse(FormMain.Dic["Q_左烧嘴点火器"]));
                                Ctr.LabelColor(label右点火, bool.Parse(FormMain.Dic["Q_右烧嘴点火器"]));
                                Ctr.LabelColor(label左火焰, bool.Parse(FormMain.Dic["I_左火焰正常"]));
                                Ctr.LabelColor(label右火焰, bool.Parse(FormMain.Dic["I_右火焰正常"]));

                                label吹扫剩余时间.Text = FormMain.Dic["M_炉膛吹扫倒计时"];
                                label综合温度.Text = FormMain.Dic["M_炉膛综合温度"];
                                label控温基准.Text = FormMain.Dic["M_炉膛升温初始值"];
                                label累加次数.Text = FormMain.Dic["M_炉膛控温累加次数"];
                                label炉膛控温.Text = FormMain.Dic["M_炉膛升温控温温度"];
                                label镁液温度.Text = FormMain.Dic["I_浇铸室镁液温度"];
                                label镁液控温.Text = FormMain.Dic["M_镁液升温控温温度"];
                                label加镁液限制.Text = FormMain.Dic["M_加料室镁液限制温度"];
                                label炉膛熄火.Text = FormMain.Dic["M_炉膛超温熄火温度"];
                                label炉膛响铃.Text = FormMain.Dic["M_炉膛超温警铃温度"];
                                label加镁液熄火.Text = FormMain.Dic["M_加料室镁液熄火温度"];
                                label加镁液响铃.Text = FormMain.Dic["M_加料室镁液警铃温度"];
                                label浇镁液熄火.Text = FormMain.Dic["D_浇铸室镁液超温熄火温"];
                                label浇镁液响铃.Text = FormMain.Dic["D_浇铸室镁液超温警铃温"];
                                label炉膛A.Text = FormMain.Dic["I_炉膛热电偶A温度"];
                                label炉膛B.Text = FormMain.Dic["I_炉膛热电偶B温度"];
                                label炉膛C.Text = FormMain.Dic["I_炉膛热电偶C温度"];
                                label加料室镁液.Text = FormMain.Dic["I_加料室镁液温度"];
                                label浇注室镁液.Text = FormMain.Dic["I_浇铸室镁液温度"];



                            }));

                        }





                        await Task.Delay(100);
                    }

                });
            }
            catch { }

        }

        
    }
}

