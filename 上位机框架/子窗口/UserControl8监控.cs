using S7.Net;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace 上位机框架.子窗口
{
    public partial class UserControl8监控 : UserControl
    {
        public UserControl8监控()
        {
            InitializeComponent();




            int a = 0;
            int b = 0;


            //在flowlayoutpanel里添加checkbox，checkbox定义了I0.0-I5.7
            for (int i = 0; i < 6; i++)//字节地址
            {
                for (int n = 0; n < 8; n++)//位地址
                {

                    System.Windows.Forms.CheckBox checkBox = new System.Windows.Forms.CheckBox();
                    checkBox.Text = nameIN[a];
                    // checkBox.Text = "I" + i.ToString() + "." + n.ToString();
                    checkBox.Name = "监控I" + i.ToString() + "." + n.ToString();
                    checkBox.Width = 135;
                    checkBox.Height = 30;
                    checkBox.Appearance = Appearance.Button;
                    checkBox.FlatStyle = FlatStyle.Flat;
                    checkBox.FlatAppearance.CheckedBackColor = Color.Lime;
                    flowLayoutPanel1.Controls.Add(checkBox);
                    a++;
                }

            }
            //添加Q0.0 -Q5.7
            for (int i = 0; i < 6; i++)
            {
                for (int n = 0; n < 8; n++)
                {

                    System.Windows.Forms.CheckBox checkBox = new System.Windows.Forms.CheckBox();
                    checkBox.Text = nameOUT[b];
                    // checkBox.Text = "Q" + i.ToString() + "." + n.ToString();
                    checkBox.Name = "监控Q" + i.ToString() + "." + n.ToString();
                    checkBox.Width = 135;
                    checkBox.Height = 30;
                    checkBox.Appearance = Appearance.Button;
                    checkBox.FlatStyle = FlatStyle.Flat;
                    checkBox.FlatAppearance.CheckedBackColor = Color.Lime;
                    flowLayoutPanel2.Controls.Add(checkBox);
                    b++;
                }

            }
            //添加模拟量0-7
            for (int i = 0; i < 8; i++)
            {
                System.Windows.Forms.Label label = new System.Windows.Forms.Label();

                label.Text = "AI" + i.ToString();
                label.Name = "AI" + i.ToString();
                label.Width = 140;
                label.Height = 30;
                flowLayoutPanel3.Controls.Add(label);

            }
            for (int i = 0; i < 8; i++)
            {
                System.Windows.Forms.Label label = new System.Windows.Forms.Label();

                label.Text = "AQ" + i.ToString();
                label.Name = "AQ" + i.ToString();
                label.Width = 140;
                label.Height = 30;
                flowLayoutPanel3.Controls.Add(label);

            }


        }

        //定义实际的符号名称
        string[] nameIN = { "I0.0",
"I0.1",
"I0.2",
"I0.3",
"I0.4",
"I0.5",
"I0.6",
"I0.7",
"I1.0",
"I1.1",
"I1.2",
"I1.3",
"I1.4",
"I1.5",
"I1.6",
"I1.7",
"I2.0",
"I2.1",
"I2.2",
"I2.3",
"I2.4",
"I2.5",
"I2.6",
"I2.7",
"I3.0",
"I3.1",
"I3.2",
"I3.3",
"I3.4",
"I3.5",
"I3.6",
"I3.7",
"I4.0",
"I4.1",
"I4.2",
"I4.3",
"I4.4",
"I4.5",
"I4.6",
"I4.7",
"I5.0",
"I5.1",
"I5.2",
"I5.3",
"I5.4",
"I5.5",
"I5.6",
"I5.7", };

        string[] nameOUT = { "	Q0.0	"   ,
"	Q0.1	"    ,
"	Q0.2	"    ,
"	Q0.3	"    ,
"	Q0.4	"    ,
"	Q0.5	"    ,
"	Q0.6	"    ,
"	Q0.7	"    ,
"	Q1.0	"    ,
"	Q1.1	"    ,
"	Q1.2	"    ,
"	Q1.3	"    ,
"	Q1.4	"    ,
"	Q1.5	"    ,
"	Q1.6	"    ,
"	Q1.7	"    ,
"	Q2.0	"    ,
"	Q2.1	"    ,
"	Q2.2	"    ,
"	Q2.3	"    ,
"	Q2.4	"    ,
"	Q2.5	"    ,
"	Q2.6	"    ,
"	Q2.7	"    ,
"	Q3.0	"    ,
"	Q3.1	"    ,
"	Q3.2	"    ,
"	Q3.3	"    ,
"	Q3.4	"    ,
"	Q3.5	"    ,
"	Q3.6	"    ,
"	Q3.7	"    ,
"	Q4.0	"    ,
"	Q4.1	"    ,
"	Q4.2	"    ,
"	Q4.3	"    ,
"	Q4.4	"    ,
"	Q4.5	"    ,
"	Q4.6	"    ,
"	Q4.7	"    ,
"	Q5.0	"    ,
"	Q5.1	"    ,
"	Q5.2	"    ,
"	Q5.3	"    ,
"	Q5.4	"    ,
"	Q5.5	"    ,
"	Q5.6	"    ,
"	Q5.7	"    ,
 };


        private void UserControl8_Load(object sender, EventArgs e)
        {



            Task.Run(async() => //开启新的UI控件刷新循环线程
           {
               while (true)
               {

                   if (FormMain.dataget)
                   {
                       #region 批量读写PLC变量并放入自定义变量
                       try
                       {
                           //task任务是循环执行的任务，且完成后停顿200ms，在task内的invoke内将读取的数据循环放入控件，因为1控件循环更新，2只有task内invoke才能操作主线程控件
                           this.Invoke(new Action(() =>//在分支线程操作主线程UI控件
                        {
                            foreach (Control item in flowLayoutPanel1.Controls)
                            {
                                for (int i = 0; i < 6; i++)
                                {

                                    for (int n = 0; n < 8; n++)
                                    {
                                        if (((System.Windows.Forms.CheckBox)item).Name == "监控I" + i.ToString() + "." + n.ToString())
                                            ((System.Windows.Forms.CheckBox)item).Checked = FormMain.IN[i].SelectBit(n);

                                    }
                                }

                            }

                            foreach (Control item in flowLayoutPanel2.Controls)
                            {
                                for (int i = 0; i < 6; i++)
                                {

                                    for (int n = 0; n < 8; n++)
                                    {

                                        if (((System.Windows.Forms.CheckBox)item).Name == "监控Q" + i.ToString() + "." + n.ToString())
                                            ((System.Windows.Forms.CheckBox)item).Checked = FormMain.OUT[i].SelectBit(n);
                                    }
                                }

                            }

                            foreach (Control item in flowLayoutPanel3.Controls)
                            {
                                for (int i = 0; i < 8; i++)
                                {
                                    if
                                         (((System.Windows.Forms.Label)item).Name == "AI" + i.ToString())
                                        ((System.Windows.Forms.Label)item).Text =$"AI{i}:"+ FormMain.AI[i].ToString();


                                }
                                for (int i = 0; i < 8; i++)
                                {
                                    if
                                         (((System.Windows.Forms.Label)item).Name == "AQ" + i.ToString())
                                        ((System.Windows.Forms.Label)item).Text =$"AQ{i}:"+ FormMain.AQ[i].ToString();


                                }

                            }


                            #endregion



                        }));

                       }
                       catch (Exception)
                       {

                       }
                   }

                  await Task.Delay(200);
               }
           });
        }


    }
}
