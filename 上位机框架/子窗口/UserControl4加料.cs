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
using 上位机框架.弹窗_模板;
using 上位机框架.自定义控件;

namespace 上位机框架.子窗口
{
    public partial class UserControl4加料 : UserControl
    {
        public UserControl4加料()
        {
            InitializeComponent();

            newform();
        }

        private static Heatcurve4 q4;


        void newform()
        {
            q4 = new Heatcurve4();

            panel1.Controls.Clear();
            q4.TopLevel = false;

            panel1.Controls.Add(q4);
            q4.Show();
        }

        private void button25_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();
            panel1.Controls.Add(q4);
            q4.Show();
        }

        private void UserControl4加料_Load(object sender, EventArgs e)
        {
            try
            {
                //这里写按钮事件
                Ctr.ButtonOnoff(button加料机启用, "DB1.DBX590.0", FormMain.plc1);

                Ctr.TxtBox(textBox温度设置, "DB1.DBD520", FormMain.plc1, "real", 0, 300);
                Ctr.TxtBox(textBox升温速率, "DB1.DBD516", FormMain.plc1, "real", 0, 500);
                Ctr.TxtBox(textBox加热功率, "DB1.DBD582", FormMain.plc1, "real", 0, 99);
                Ctr.TxtBox(textBox镁锭重量, "DB1.DBD1270", FormMain.plc1, "real", 0, 99);
                Ctr.TxtBox(textBox铸件重量, "DB1.DBD1266", FormMain.plc1, "real", 0, 999);

                Ctr.ButtonReset(button开启加热, "DB1.DBX590.1", FormMain.plc1);
                Ctr.ButtonReset(button关闭加热, "DB1.DBX590.2", FormMain.plc1);
                Ctr.ButtonReset(button开启加料机, "DB1.DBX1206.1", FormMain.plc1);
                Ctr.ButtonReset(button关闭加料机, "DB1.DBX1206.3", FormMain.plc1);
                Ctr.ButtonReset(button清零, "DB1.DBX1250.4", FormMain.plc1);
                Ctr.ButtonReset(button手动液位满, "DB1.DBX1250.2", FormMain.plc1);
                Ctr.ButtonReset(button手动加料, "DB1.DBX1205.1", FormMain.plc1);
                Ctr.ButtonReset(button手动正转, "DB1.DBX1200.0", FormMain.plc1);
                Ctr.ButtonReset(button手动反转, "DB1.DBX1200.1", FormMain.plc1);
                Ctr.ButtonReset(button手动上, "DB1.DBX1204.7", FormMain.plc1);
                Ctr.ButtonReset(button手动下, "DB1.DBX1204.6", FormMain.plc1);

                Ctr.ButtonOnoff(button手动左, "DB1.DBX1205.2", FormMain.plc1);
                Ctr.ButtonOnoff(button手动右, "DB1.DBX1205.3", FormMain.plc1);
                Ctr.ButtonOnoff(button手动夹, "DB1.DBX1205.0", FormMain.plc1);

                Ctr.ButtonOnoff(button加锭机构启用, "DB1.DBX1205.7", FormMain.plc1);

                Task.Run(async () =>
                {
                    while (true)
                    {
                        if (FormMain.dataget)
                        {
                         
                            this.Invoke(new Action(() =>
                            {
                                //读变量循环更新按钮颜色
                                Ctr.ButtonColor(button加料机启用, bool.Parse(FormMain.Dic["H启用四"]));

                                textBox温度设置.Text = FormMain.Dic["D温度设置四"];
                                textBox升温速率.Text = FormMain.Dic["D升温速率四"];
                                textBox加热功率.Text = FormMain.Dic["D加热功率设置四"];
                                textBox镁锭重量.Text = FormMain.Dic["D加锭重量"];
                                textBox铸件重量.Text = FormMain.Dic["D成品件重"];

                                label加料计算.Text = FormMain.Dic["M需要加料次数"];
                                label加锭统计.Text = FormMain.Dic["M加锭次数统计"];
                                label加料机温度.Text = FormMain.Dic["I实际温度四"];

                                Ctr.LabelColor(label手动开启, bool.Parse(FormMain.Dic["I启停旋钮"]));
                                Ctr.LabelColor(label滑道1, bool.Parse(FormMain.Dic["I滑道行程开关1"]));
                                Ctr.LabelColor(label滑道2, bool.Parse(FormMain.Dic["I滑道行程开关2"]));
                                Ctr.LabelColor(label翻斗中, bool.Parse(FormMain.Dic["I翻斗平检测"]));
                                Ctr.LabelColor(label气缸上, bool.Parse(FormMain.Dic["I拉升气缸上位"]));
                                Ctr.LabelColor(label气缸下, bool.Parse(FormMain.Dic["I拉升气缸下位"]));
                                Ctr.LabelColor(label夹松开, bool.Parse(FormMain.Dic["I夹持气缸开位"]));
                                Ctr.LabelColor(label加料机正转, bool.Parse(FormMain.Dic["Q上料电机正转"]));

                                Ctr.ButtonColor(button开启加热, bool.Parse(FormMain.Dic["M开启读四"]));
                                Ctr.ButtonColor(button关闭加热, bool.Parse(FormMain.Dic["H关闭四"]));
                                Ctr.ButtonColor(button开启加料机, bool.Parse(FormMain.Dic["M加料开启自动中"]));
                                Ctr.ButtonColor(button关闭加料机, bool.Parse(FormMain.Dic["H加料关闭"]));
                                Ctr.ButtonColor(button清零, bool.Parse(FormMain.Dic["H复位加锭次数"]));
                                Ctr.ButtonColor(button手动液位满, bool.Parse(FormMain.Dic["H手动液位满"]));
                                Ctr.ButtonColor(button手动加料, bool.Parse(FormMain.Dic["H手动加料1次"]));
                                Ctr.ButtonColor(button手动正转, bool.Parse(FormMain.Dic["I手动正转按钮"]));
                                Ctr.ButtonColor(button手动反转, bool.Parse(FormMain.Dic["I手动反转按钮"]));
                                Ctr.ButtonColor(button手动上, bool.Parse(FormMain.Dic["H手动气缸上"]));
                                Ctr.ButtonColor(button手动下, bool.Parse(FormMain.Dic["H手动气缸下"]));

                                Ctr.ButtonColor(button手动左, bool.Parse(FormMain.Dic["H手动翻斗左"]));
                                Ctr.ButtonColor(button手动右, bool.Parse(FormMain.Dic["H手动翻斗右"]));
                                Ctr.ButtonColor(button手动夹, bool.Parse(FormMain.Dic["H手动气缸夹"]));

                                Ctr.ButtonColor(button加锭机构启用, bool.Parse(FormMain.Dic["H启用加锭机0启用"]));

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
