using HslCommunication.BasicFramework;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using 上位机框架.弹窗;
using 上位机框架.弹窗_模板;
using 上位机框架.自定义控件;

namespace 上位机框架.子窗口
{
    public partial class UserControl3浇管 : UserControl
    {
        public UserControl3浇管()
        {
            InitializeComponent();
           
            newform();

            
        }
        private static Heatcurve1 q1;
        private static Heatcurve2 q2;
        private static Heatcurve3 q3;
        private static Heatcurve4 q4;
        private static Heatcurve5 q5;

        void newform()
        {
             q1 = new Heatcurve1();
             q2 = new Heatcurve2();
             q3 = new Heatcurve3();
            q4 = new Heatcurve4();
            q5 = new Heatcurve5();
            panel1.Controls.Clear();
            q1.TopLevel = false;
            q2.TopLevel = false;
            q3.TopLevel = false;
            q4.TopLevel = false;
            q5.TopLevel = false;
            panel1.Controls.Add(q1);
            q1.Show();
        }
        private void buttontemp1_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();
            panel1.Controls.Add(q1);
            q1.Show();
        }
        private void buttontemp2_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();
            panel1.Controls.Add(q2);
            q2.Show();
        }

        private void buttontemp3_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();
            panel1.Controls.Add(q3);
            q3.Show();
        }
        private void buttontemp4_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();
            panel1.Controls.Add(q4);
            q4.Show();
        }

        private void buttontemp5_Click(object sender, EventArgs e)
        {
            panel1.Controls.Clear();
            panel1.Controls.Add(q5);
            q5.Show();
        }


        protected override void OnVisibleChanged(EventArgs e)//窗口控件显示时，定时器事件启动，不显示时，定时器事件停止
                                                             //定时器来更新UI,不需要后台一直更新显示的情况下适用此方式，优化性能？
        {                                                     //子窗口显示后启用定时器的方式更新UI控件，仍然产生了全局定时器，可能影响性能
            base.OnVisibleChanged(e);

            if (this.Visible)
            {
                // 当控件在前台显示时启动更新
                timer2.Start();
            }
            else
            {
                // 当控件不在前台显示时停止更新
                timer2.Stop();
            }
        }

      
        private void UserControl3浇管_Load(object sender, EventArgs e)
        {
            
            try 
            {
            
            //含事件的方法初始化加载1次
            Ctr.ButtonOnoff(buttonjiaoguan, "DB1.DBX290.0", FormMain.plc1);


            Ctr.ButtonReset(buttonstart1, "DB1.DBX290.1", FormMain.plc1);
            Ctr.ButtonReset(buttonstop1, "DB1.DBX290.2", FormMain.plc1);
            Ctr.TxtBox(textBoxtemp1, "DB1.DBD220", FormMain.plc1, "real", 0, 1000);
            Ctr.TxtBox(textBoxrate1, "DB1.DBD216", FormMain.plc1, "real", 0, 1000);
           

            Ctr.ButtonReset(buttonstart2, "DB1.DBX390.1", FormMain.plc1);
            Ctr.ButtonReset(buttonstop2, "DB1.DBX390.2", FormMain.plc1);
            Ctr.TxtBox(textBoxtemp2, "DB1.DBD320", FormMain.plc1, "real", 0, 1000);
            Ctr.TxtBox(textBoxrate2, "DB1.DBD316", FormMain.plc1, "real", 0, 1000);
           

            Ctr.ButtonReset(buttonstart3, "DB1.DBX490.1", FormMain.plc1);
            Ctr.ButtonReset(buttonstop3, "DB1.DBX490.2", FormMain.plc1);
            Ctr.TxtBox(textBoxtemp3, "DB1.DBD420", FormMain.plc1, "real", 0, 1000);
            Ctr.TxtBox(textBoxrate3, "DB1.DBD416", FormMain.plc1, "real", 0, 1000);

            Ctr.ButtonReset(buttonstart4, "DB1.DBX590.1", FormMain.plc1);
            Ctr.ButtonReset(buttonstop4, "DB1.DBX590.2", FormMain.plc1);
            Ctr.TxtBox(textBoxtemp4, "DB1.DBD520", FormMain.plc1, "real", 0, 1000);
            Ctr.TxtBox(textBoxrate4, "DB1.DBD516", FormMain.plc1, "real", 0, 1000);

            Ctr.ButtonReset(buttonstart5, "DB1.DBX690.1", FormMain.plc1);
            Ctr.ButtonReset(buttonstop5, "DB1.DBX690.2", FormMain.plc1);
            Ctr.TxtBox(textBoxtemp5, "DB1.DBD620", FormMain.plc1, "real", 0, 1000);
            Ctr.TxtBox(textBoxrate5, "DB1.DBD616", FormMain.plc1, "real", 0, 1000);





            Task.Run(async () =>  //
            {
                while (true)
                {
                    if (FormMain.dataget)
                    {
                        ////读变量循环更新按钮颜色
                        //Ctr.ButtonColor(buttonjiaoguan, bool.Parse(FormMain.Dic["H启用一"]));


                        //Ctr.ButtonColor(buttonstart1, bool.Parse(FormMain.Dic["M开启读一"]));
                        //Ctr.ButtonColor(buttonstart2, bool.Parse(FormMain.Dic["M开启读二"]));
                        //Ctr.ButtonColor(buttonstart3, bool.Parse(FormMain.Dic["M开启读三"]));


                        this.Invoke(new Action(() =>
                        {
                            //UI更新的内容 后台异步线程循环
                            Ctr.ButtonColor(buttonjiaoguan, bool.Parse(FormMain.Dic["H启用一"]));


                            Ctr.ButtonColor(buttonstart1, bool.Parse(FormMain.Dic["M开启读一"]));
                            Ctr.ButtonColor(buttonstart2, bool.Parse(FormMain.Dic["M开启读二"]));
                            Ctr.ButtonColor(buttonstart3, bool.Parse(FormMain.Dic["M开启读三"]));


                            labeltemp1.Text = FormMain.Dic["I实际温度一"];
                            textBoxtemp1.Text = FormMain.Dic["D温度设置一"];
                            textBoxrate1.Text = FormMain.Dic["D升温速率一"];
                            

                            labeltemp2.Text = FormMain.Dic["I实际温度二"];
                            textBoxtemp2.Text = FormMain.Dic["D温度设置二"];
                            textBoxrate2.Text = FormMain.Dic["D升温速率二"];
                          

                            labeltemp3.Text = FormMain.Dic["I实际温度三"];
                            textBoxtemp3.Text = FormMain.Dic["D温度设置三"];
                            textBoxrate3.Text = FormMain.Dic["D升温速率三"];

                            labeltemp4.Text = FormMain.Dic["I实际温度四"];
                            textBoxtemp4.Text = FormMain.Dic["D温度设置四"];
                            textBoxrate4.Text = FormMain.Dic["D升温速率四"];

                            labeltemp5.Text = FormMain.Dic["I实际温度五"];
                            textBoxtemp5.Text = FormMain.Dic["D温度设置五"];
                            textBoxrate5.Text = FormMain.Dic["D升温速率五"];



                            labeltempA.Text = labeltemp1.Text;
                            labeltempB.Text = labeltemp2.Text;
                            labeltempC.Text = labeltemp3.Text;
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
