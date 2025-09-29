using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using 上位机框架.弹窗_模板;
using 上位机框架.自定义控件;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace 上位机框架.子窗口
{
    public partial class UserControl9参数 : UserControl
    {
        public UserControl9参数()
        {
            InitializeComponent();



        }



        private async void buttonini_Click(object sender, EventArgs e)
        {


            DialogResult result = MessageBox.Show("确定要执行操作吗？", "确认操作", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            // 根据用户的选择执行相应的操作
            if (result == DialogResult.Yes)
            {
                try
                {
                    FormMain.plc1.Write("M6.0", true);

                    // 等待1秒
                    await Task.Delay(1000);

                    // 1秒后将变量设置为 false
                    FormMain.plc1.Write("M6.0", false);
                }
                catch { }

            }

        }



        private void UserControl9参数_Load(object sender, EventArgs e)
        {

            try
            {

                Ctr.TxtBox(textBoxDuandian1, "DB1.DBD228", FormMain.plc1, "real", 0, 750);
                Ctr.TxtBox(textBoxXiangling1, "DB1.DBD204", FormMain.plc1, "real", 0, 750);
                Ctr.TxtBox(textBoxDuanjiechuqi1, "DB1.DBD200", FormMain.plc1, "real", 0, 750);
                Ctr.TxtBox(textBoxYichangshijian1, "DB1.DBD8000", FormMain.plc1, "real", 0, 999);
                Ctr.TxtBox(textBoxYichangwendu1, "DB1.DBD212", FormMain.plc1, "real", 0, 10);
                Ctr.TxtBox(textBoxGonglv1, "DB1.DBD282", FormMain.plc1, "real", 0, 90); ;

                Ctr.TxtBox(textBoxDuandian4, "DB1.DBD528", FormMain.plc1, "real", 0, 300);
                Ctr.TxtBox(textBoxXiangling4, "DB1.DBD504", FormMain.plc1, "real", 0, 300);
                Ctr.TxtBox(textBoxDuanjiechuqi4, "DB1.DBD500", FormMain.plc1, "real", 0, 350);
                Ctr.TxtBox(textBoxYichangshijian4, "DB1.DBD8004", FormMain.plc1, "real", 0, 999);
                Ctr.TxtBox(textBoxYichangwendu4, "DB1.DBD512", FormMain.plc1, "real", 0, 10);

                Ctr.TxtBox(textBoxkaimenyanchi, "DB1.DBD8012", FormMain.plc1, "real", 0, 99);
                Ctr.TxtBox(textBoxkaimenshijian, "DB1.DBD8016", FormMain.plc1, "real", 0, 99);
                Ctr.TxtBox(textBoxzhuandongchaoshi, "DB1.DBD8008", FormMain.plc1, "real", 0, 999);
                Ctr.TxtBox(textBoxfandoupingshijian, "DB1.DBD8020", FormMain.plc1, "real", 0, 99);

                Ctr.TxtBox(textBoxDuandian5, "DB1.DBD628", FormMain.plc1, "real", 0, 900);
                Ctr.TxtBox(textBoxXiangling5, "DB1.DBD604", FormMain.plc1, "real", 0, 900);
                Ctr.TxtBox(textBoxDuandian6, "DB1.DBD728", FormMain.plc1, "real", 0, 750);
                Ctr.TxtBox(textBoxXiangling6, "DB1.DBD704", FormMain.plc1, "real", 0, 750);
                Ctr.TxtBox(textBoxDuandian7, "DB1.DBD828", FormMain.plc1, "real", 0, 900);
                Ctr.TxtBox(textBoxXiangling7, "DB1.DBD804", FormMain.plc1, "real", 0, 900);
                Ctr.TxtBox(textBoxDuandian8, "DB1.DBD928", FormMain.plc1, "real", 0, 750);
                Ctr.TxtBox(textBoxXiangling8, "DB1.DBD904", FormMain.plc1, "real", 0, 750);
                Ctr.TxtBox(textBoxqiehuan1, "DB1.DBD1516", FormMain.plc1, "real", 0, 750);

                Ctr.TxtBox(textBoxbaohuqi, "DB1.DBD1050", FormMain.plc1, "real", 300, 400);

                Ctr.TxtBox(textBoxqiehuan2, "DB1.DBD1516", FormMain.plc1, "real", 0, 750);
                Ctr.TxtBox(textBoxdianhuoyanchi, "DB1.DBD8032", FormMain.plc1, "real", 0, 999);
                Ctr.TxtBox(textBoxmeiyexihuo, "DB1.DBD1374", FormMain.plc1, "real", 0, 750);
                Ctr.TxtBox(textBoxmeiyexiangling, "DB1.DBD1378", FormMain.plc1, "real", 0, 750);
                Ctr.TxtBox(textBoxmeiyewencha, "DB1.DBD1362", FormMain.plc1, "real", 0, 15);
                Ctr.TxtBox(textBoxjiaomeiyechaowen, "DB1.DBD1366", FormMain.plc1, "real", 0, 10);
                Ctr.TxtBox(textBoxjiameiyechaowen, "DB1.DBD11370", FormMain.plc1, "real", 0, 10);
                Ctr.TxtBox(textBoxshaozuigonglv, "DB1.DBD1346", FormMain.plc1, "real", 0, 99);
                Ctr.TxtBox(textBoxic40, "DB1.DBD1350", FormMain.plc1, "real", 40, 99);
                Ctr.TxtBox(textBoxaquanzhong, "DB1.DBD1354", FormMain.plc1, "real", 0, 1);
                Ctr.TxtBox(textBoxbquanzhong, "DB1.DBD1358", FormMain.plc1, "real", 0, 1);
                // Ctr.TxtBox(textBoxcquanzhong, "DB1.DBD1516", FormMain.plc1, "real", 0, 750);
                Ctr.TxtBox(textBoxwendushangxian, "DB1.DBD1398", FormMain.plc1, "real", 0, 950);


                Ctr.ButtonOnoff(button单双烧嘴切换, "DB1.DBX1327.5", FormMain.plc1);
                Ctr.ButtonOnoff(button换向阀开启, "DB1.DBX1327.6", FormMain.plc1);


                Ctr.ButtonOnoff(button模拟温度达到, "M6.5", FormMain.plc1);





                Task.Run(async () =>
                    {
                        while (true)
                        {
                            if (FormMain.dataget)
                            {


                                this.Invoke(new Action(() =>
                                {
                                    textBoxDuandian1.Text = FormMain.Dic["D超温断电温度一"];
                                    textBoxXiangling1.Text = FormMain.Dic["D超温响铃温度一"];
                                    textBoxDuanjiechuqi1.Text = FormMain.Dic["D超温断接触器温度一"];
                                    textBoxYichangshijian1.Text = FormMain.Dic["DR_加热异常温差时间入口"];
                                    textBoxYichangwendu1.Text = FormMain.Dic["D异常观察温度一"];
                                    textBoxGonglv1.Text = FormMain.Dic["D加热功率设置一"];

                                    textBoxDuandian4.Text = FormMain.Dic["D超温断电温度四"];
                                    textBoxXiangling4.Text = FormMain.Dic["D超温响铃温度四"];
                                    textBoxDuanjiechuqi4.Text = FormMain.Dic["D超温断接触器温度四"];
                                    textBoxYichangshijian4.Text = FormMain.Dic["DR_加热异常温差时间预热"];
                                    textBoxYichangwendu4.Text = FormMain.Dic["D异常观察温度四"];

                                    textBoxkaimenyanchi.Text = FormMain.Dic["DR_开料门延迟时间"];
                                    textBoxkaimenshijian.Text = FormMain.Dic["DR_开料门时间"];
                                    textBoxzhuandongchaoshi.Text = FormMain.Dic["DR_上料转动超时时间"];
                                    textBoxfandoupingshijian.Text = FormMain.Dic["DR_翻斗平异常时间"];

                                    textBoxDuandian5.Text = FormMain.Dic["D超温断电温度五"];
                                    textBoxXiangling5.Text = FormMain.Dic["D超温响铃温度五"];
                                    textBoxDuandian6.Text = FormMain.Dic["D超温断电温度六"];
                                    textBoxXiangling6.Text = FormMain.Dic["D超温响铃温度六"];
                                    textBoxDuandian7.Text = FormMain.Dic["D超温断电温度七"];
                                    textBoxXiangling7.Text = FormMain.Dic["D超温响铃温度七"];
                                    textBoxDuandian8.Text = FormMain.Dic["D超温断电温度八"];
                                    textBoxXiangling8.Text = FormMain.Dic["D超温响铃温度八"];
                                    textBoxqiehuan1.Text = FormMain.Dic["D_炉膛镁液控温切换温度"];

                                    textBoxbaohuqi.Text = FormMain.Dic["D保护气开启温度"];

                                    textBoxqiehuan2.Text = FormMain.Dic["D_炉膛镁液控温切换温度"];
                                    textBoxdianhuoyanchi.Text = FormMain.Dic["DR_炉膛点火延迟时间"];
                                    textBoxmeiyexihuo.Text = FormMain.Dic["D_浇铸室镁液超温熄火温"];
                                    textBoxmeiyexiangling.Text = FormMain.Dic["D_浇铸室镁液超温警铃温"];
                                    textBoxmeiyewencha.Text = FormMain.Dic["D_加料室镁液过低超温"];
                                    textBoxjiaomeiyechaowen.Text = FormMain.Dic["D_浇注镁液超温温度"];
                                    textBoxjiameiyechaowen.Text = FormMain.Dic["D_加料镁液超温温度"];
                                    textBoxshaozuigonglv.Text = FormMain.Dic["D_熔炉加热功率"];
                                    textBoxic40.Text = FormMain.Dic["D_IC40最低输出"];
                                    textBoxaquanzhong.Text = FormMain.Dic["D_炉膛A温度权重"];
                                    textBoxbquanzhong.Text = FormMain.Dic["D_炉膛B温度权重"];
                                    textBoxcquanzhong.Text = FormMain.Dic["M_炉膛热电偶C权重"];
                                    textBoxwendushangxian.Text = FormMain.Dic["D_第一段升温上限"];



                                    Ctr.ButtonColor(button单双烧嘴切换, bool.Parse(FormMain.Dic["H_双烧嘴模式0双1单"]));
                                    Ctr.ButtonColor(button换向阀开启, bool.Parse(FormMain.Dic["H_双烧嘴0左1右"]));


                                    Ctr.ButtonColor(button模拟温度达到, bool.Parse(FormMain.Dic["H模拟温度达到"]));





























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

