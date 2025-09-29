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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using 上位机框架.自定义控件;

namespace 上位机框架.子窗口
{
    public partial class UserControl2电炉 : UserControl
    {
        public UserControl2电炉()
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

        private void button曲线10_Click(object sender, EventArgs e)
        {

        }




        private void UserControl2熔炉_Load(object sender, EventArgs e)
        {
            try
            {

           
            //按钮及输入框写入PLC事件触发
            Ctr.ButtonOnoff(button加料室启用, "DB1.DBX690.0", FormMain.plc1);
            Ctr.ButtonOnoff(button浇注室启用, "DB1.DBX890.0", FormMain.plc1);



            Ctr.ButtonReset(button开启5, "DB1.DBX690.1", FormMain.plc1);
            Ctr.ButtonReset(button开启6, "DB1.DBX790.1", FormMain.plc1);
            Ctr.ButtonReset(button开启7, "DB1.DBX890.1", FormMain.plc1);
            Ctr.ButtonReset(button开启8, "DB1.DBX990.1", FormMain.plc1);
            // Ctr.ButtonReset(button开启9, "DB1.DBX690.1", FormMain.plc1);
            //Ctr.ButtonReset(button开启10, "DB1.DBX690.1", FormMain.plc1);


            Ctr.ButtonReset(button关闭5, "DB1.DBX690.2", FormMain.plc1);
            Ctr.ButtonReset(button关闭6, "DB1.DBX790.2", FormMain.plc1);
            Ctr.ButtonReset(button关闭7, "DB1.DBX890.2", FormMain.plc1);
            Ctr.ButtonReset(button关闭8, "DB1.DBX990.2", FormMain.plc1);
            // Ctr.ButtonReset(button关闭9, "DB1.DBX690.2", FormMain.plc1);
            //Ctr.ButtonReset(button关闭10, "DB1.DBX690.2", FormMain.plc1);

            Ctr.TxtBox(textBox温度5, "DB1.DBD620", FormMain.plc1, "real", 0, 900);
            Ctr.TxtBox(textBox温度6, "DB1.DBD720", FormMain.plc1, "real", 0, 750);
            Ctr.TxtBox(textBox温度7, "DB1.DBD820", FormMain.plc1, "real", 0, 900);
            Ctr.TxtBox(textBox温度8, "DB1.DBD920", FormMain.plc1, "real", 0, 750);
            //Ctr.TxtBox(textBox温度9, "DB1.DBD620", FormMain.plc1, "real", 0, 900);
            //Ctr.TxtBox(textBox温度10, "DB1.DBD620", FormMain.plc1, "real", 0, 750);

            Ctr.TxtBox(textBox速率5, "DB1.DBD616", FormMain.plc1, "real", 0, 500);
           // Ctr.TxtBox(textBox速率6, "DB1.DBD716", FormMain.plc1, "real", 0, 500);
            Ctr.TxtBox(textBox速率7, "DB1.DBD816", FormMain.plc1, "real", 0, 500);
            // Ctr.TxtBox(textBox速率8, "DB1.DBD916", FormMain.plc1, "real", 0, 500);
            // Ctr.TxtBox(textBox速率9, "DB1.DBD616", FormMain.plc1, "real", 0, 500);
            // Ctr.TxtBox(textBox速率10, "DB1.DBD616", FormMain.plc1, "real", 0, 500);

            Ctr.TxtBox(textBox功率5, "DB1.DBD682", FormMain.plc1, "real", 0, 99);
            //Ctr.TxtBox(textBox功率6, "DB1.DBD782", FormMain.plc1, "real", 0, 99);
            Ctr.TxtBox(textBox功率7, "DB1.DBD882", FormMain.plc1, "real", 0, 99);
            //Ctr.TxtBox(textBox功率8, "DB1.DBD982", FormMain.plc1, "real", 0, 99);
           // Ctr.TxtBox(textBox功率9, "DB1.DBD682", FormMain.plc1, "real", 0, 99);
           // Ctr.TxtBox(textBox功率10, "DB1.DBD682", FormMain.plc1, "real", 0, 99);





            Task.Run(async() => { 
            while (true)
                {
                    if (FormMain.dataget)
                    {
                       




                        this.Invoke(new Action(() =>
                        {

                            // //读变量循环更新按钮颜色
                            Ctr.ButtonColor(button加料室启用, bool.Parse(FormMain.Dic["H启用五"]));
                            Ctr.ButtonColor(button浇注室启用, bool.Parse(FormMain.Dic["H启用七"]));




                            Ctr.ButtonColor(button开启5, bool.Parse(FormMain.Dic["H开启写五"]));
                            Ctr.ButtonColor(button开启6, bool.Parse(FormMain.Dic["H开启写六"]));
                            Ctr.ButtonColor(button开启7, bool.Parse(FormMain.Dic["H开启写七"]));
                            Ctr.ButtonColor(button开启8, bool.Parse(FormMain.Dic["H开启写八"]));
                            // Ctr.ButtonColor(button开启9, bool.Parse(FormMain.Dic["H开启写九"]));
                            //Ctr.ButtonColor(button开启10, bool.Parse(FormMain.Dic["H开启写十"]));

                            textBox温度5.Text = FormMain.Dic["D温度设置五"];
                            textBox温度6.Text = FormMain.Dic["D温度设置六"];
                            textBox温度7.Text = FormMain.Dic["D温度设置七"];
                            textBox温度8.Text = FormMain.Dic["D温度设置八"];
                            // textBox温度9.Text = FormMain.Dic["D温度设置九"];
                            //textBox温度10.Text = FormMain.Dic["D温度设置十"];
                            label温度5.Text = FormMain.Dic["I实际温度五"];
                            label温度6.Text = FormMain.Dic["I实际温度六"];
                            label温度7.Text = FormMain.Dic["I实际温度七"];
                            // label温度8.Text = FormMain.Dic["I实际温度八"];
                            //label温度9.Text = FormMain.Dic["I实际温度九"];

                            textBox速率5.Text = FormMain.Dic["D升温速率五"];
                           // textBox速率6.Text = FormMain.Dic["D升温速率六"];
                            textBox速率7.Text = FormMain.Dic["D升温速率七"];
                            // textBox速率8.Text = FormMain.Dic["D升温速率八"];
                            // textBox速率9.Text = FormMain.Dic["D升温速率九"];
                            // textBox速率10.Text = FormMain.Dic["D升温速率十"];

                            textBox功率5.Text = FormMain.Dic["D加热功率设置五"];
                           // textBox功率6.Text = FormMain.Dic["D加热功率设置六"];
                            textBox功率7.Text = FormMain.Dic["D加热功率设置七"];
                           // textBox功率8.Text = FormMain.Dic["D加热功率设置八"];
                           // textBox功率9.Text = FormMain.Dic["D加热功率设置九"];
                           // textBox功率10.Text = FormMain.Dic["D加热功率设置十"];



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
