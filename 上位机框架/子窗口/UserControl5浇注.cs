using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using 上位机框架.自定义控件;

namespace 上位机框架.子窗口
{
    public partial class UserControl5浇注 : UserControl
    {
        public UserControl5浇注()
        {
            InitializeComponent();
           
            
        }



        private void UserControl5浇注_Load(object sender, EventArgs e)
        {
            

            try
            {


                //封装的按钮方法要在初始化或加载时启用事件。
                Ctr.ButtonReset(button悬停开启, "DB1.DBX1102.3", FormMain.plc1);
                Ctr.ButtonReset(button悬停关闭, "DB1.DBX1102.4", FormMain.plc1);
                Ctr.ButtonReset(button手动浇注, "DB1.DBX1102.1", FormMain.plc1);
                Ctr.ButtonReset(button转液开启, "DB1.DBX4300.0", FormMain.plc1);
                Ctr.ButtonReset(button转液停止, "DB1.DBX4300.1", FormMain.plc1);
                Ctr.ButtonReset(button手动转液, "DB1.DBX4300.4", FormMain.plc1);
                Ctr.ButtonReset(button参数确认, "DB1.DBX1103.1", FormMain.plc1);
                Ctr.ButtonReset(button清零, "DB1.DBX1102.6", FormMain.plc1);


                Ctr.TxtBox(textBox搅拌时间, "DB1.DBD4020", FormMain.plc1, "real", 0, 999);
                Ctr.TxtBox(textBox停止时间, "DB1.DBD4024", FormMain.plc1, "real", 0, 999);
                Ctr.TxtBox(textBox转液时间, "DB1.DBD4320", FormMain.plc1, "real", 0, 99);
                Ctr.TxtBox(textBox悬停频率, "DB1.DBD1146", FormMain.plc1, "real", 0, 20);
                Ctr.TxtBox(textBox增量频率, "DB1.DBD1150", FormMain.plc1, "real", 0, 50);
                Ctr.TxtBox(textBox浇注时间, "DB1.DBD8040", FormMain.plc1, "real", 0, 5);
                Ctr.TxtBox(textBox延迟时间, "DB1.DBD8044", FormMain.plc1, "real", 0, 10);
                Ctr.TxtBox(textBox悬停温度, "DB1.DBD1106", FormMain.plc1, "real", 600,650);
                Ctr.TxtBox(textBox浇注温度, "DB1.DBD1110", FormMain.plc1, "real", 640,660);
                Ctr.TxtBox(textBox浇注时间上限, "DB1.DBD8048", FormMain.plc1, "real", 0, 10);
                Ctr.TxtBox(textBox浇注间隔时间, "DB1.DBD8052", FormMain.plc1, "real", 0, 99);

                Ctr.ButtonOnoff(button浇注模式, "DB1.DBX1105.5", FormMain.plc1);
                Ctr.ButtonOnoff(button搅拌开启, "DB1.DBX4030.0", FormMain.plc1);



                Task.Run(async () =>
                {
                    while (true)
                    {
                        if (FormMain.dataget)
                        {
                            this.Invoke(new Action(() =>//在分支线程操作主线程UI控件
                            {
                                Ctr.ButtonColor(button悬停开启, bool.Parse(FormMain.Dic["M开启悬停读"]));
                                Ctr.ButtonColor(button悬停关闭, bool.Parse(FormMain.Dic["H关闭悬停按钮"]));
                                Ctr.ButtonColor(button手动浇注, bool.Parse(FormMain.Dic["H手动浇注按钮"]));
                                Ctr.ButtonColor(button转液开启, bool.Parse(FormMain.Dic["M_转液开启读"]));
                                Ctr.ButtonColor(button转液停止, bool.Parse(FormMain.Dic["H_转液关闭"]));
                                Ctr.ButtonColor(button手动转液, bool.Parse(FormMain.Dic["H_手动转液"]));
                                Ctr.ButtonColor(button参数确认, bool.Parse(FormMain.Dic["H悬停频率设定确认"]));
                                Ctr.ButtonColor(button清零, bool.Parse(FormMain.Dic["H复位次数"]));


                                textBox搅拌时间.Text = FormMain.Dic["D搅拌时间"];
                                textBox停止时间.Text = FormMain.Dic["D搅拌停止时间"];
                                textBox转液时间.Text = FormMain.Dic["D_转液时间设定"];
                                textBox悬停频率.Text = FormMain.Dic["D悬停频率设定值"];
                                textBox增量频率.Text = FormMain.Dic["D增量频率设定值"];
                                textBox浇注时间.Text = FormMain.Dic["DR_浇注时间设定"];
                                textBox延迟时间.Text = FormMain.Dic["DR_浇注完成延迟设定"];
                                textBox悬停温度.Text = FormMain.Dic["D悬停开启最低温度"];
                                textBox浇注温度.Text = FormMain.Dic["D镁液最低浇注温度"];
                                textBox浇注时间上限.Text = FormMain.Dic["DR_浇注时间上限"];
                                textBox浇注间隔时间.Text = FormMain.Dic["DR_浇注间隔时间"];

                                Ctr.LabelColor(label浇注指示, bool.Parse(FormMain.Dic["M浇注STAT"]));
                                Ctr.LabelColor(label搅拌指示, bool.Parse(FormMain.Dic["M_促熔泵运转中"]));
                                Ctr.LabelColor(label转液指示, bool.Parse(FormMain.Dic["M_自动转液中"]));
                                Ctr.LabelColor(label悬停温度, bool.Parse(FormMain.Dic["M屏显浇管允许浇注"]));
                                Ctr.LabelColor(label浇注温度, bool.Parse(FormMain.Dic["M镁液浇注温度达到"]));
                                Ctr.LabelColor(label压机急停, bool.Parse(FormMain.Dic["M屏幕显示压机急停"]));
                                Ctr.LabelColor(label手动浇注,! bool.Parse(FormMain.Dic["H浇注0手动1自动"]));
                                Ctr.LabelColor(label自动浇注, bool.Parse(FormMain.Dic["H浇注0手动1自动"]));
                                Ctr.LabelColor(label压机自动, bool.Parse(FormMain.Dic["M屏幕显示自动浇注"]));
                                Ctr.LabelColor(label射料准备完成, bool.Parse(FormMain.Dic["M屏幕显示允许浇注信号"]));
                                Ctr.LabelColor(label锤头后限, bool.Parse(FormMain.Dic["M屏幕显示锤后限"]));
                                Ctr.LabelColor(label浇注间隔, bool.Parse(FormMain.Dic["M浇注间隔"]));

                                label浇管入口.Text = FormMain.Dic["M_炉膛吹扫倒计时"];
                                label浇管中段.Text = FormMain.Dic["M_炉膛综合温度"];
                                label浇管出口.Text = FormMain.Dic["M_炉膛控温累加次数"];
                                label浇注室镁液.Text = FormMain.Dic["M_炉膛升温控温温度"];
                                label实际悬停频率.Text = FormMain.Dic["M实际悬停频率"];
                                label实际增量频率.Text = FormMain.Dic["M实际增量频率"];
                                label实际运行频率.Text = FormMain.Dic["M实际运行频率"];
                                label实际浇注时间.Text = FormMain.Dic["MR_实际浇注时间"];
                                label实际浇注频率.Text = FormMain.Dic["M实际浇注频率"];
                                label累积次数.Text = FormMain.Dic["M总浇注次数"];
                                label本班次数.Text = FormMain.Dic["M班组浇注次数"];

                                Ctr.ButtonColor(button浇注模式, bool.Parse(FormMain.Dic["H浇注0手动1自动"]));
                                Ctr.ButtonColor(button搅拌开启, bool.Parse(FormMain.Dic["H_促熔泵开启旋钮"]));

                                
                                
                            }));
                            await Task.Delay(100);
                        }
                    }
                });
            }
            catch { }




        }
    }
}
