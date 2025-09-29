using HslCommunication.BasicFramework;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using 上位机框架.自定义控件;

namespace 上位机框架.弹窗
{
    public partial class Heatcurve6 : Form
    {
        public Heatcurve6()
        {
            InitializeComponent();
            UserFunction();
        }

        private float[] pv = new float[0];
        private float[] sv = new float[0];
        private float[] ot = new float[0];
        private DateTime[] times = new DateTime[0];


        private async void UserFunction()//将数据生成数组间隔存放到内存
        {
            await Task.Run(async () =>
            {
                while (true)
                {
                    if (FormMain.dataget)
                    {
                        string data1 = "I实际温度六", data2 = "M当前控温六", data3 = "PID_OUT六";//曲线数据源，来自字典

                        SoftBasic.AddArrayData(ref times, new DateTime[] { DateTime.Now }, 36000);
                        SoftBasic.AddArrayData(ref pv, new float[] { float.Parse(FormMain.Dic[data1]) }, 36000);
                        SoftBasic.AddArrayData(ref sv, new float[] { float.Parse(FormMain.Dic[data2]) }, 36000);
                        SoftBasic.AddArrayData(ref ot,new float[] { (float.Parse(FormMain.Dic[data3]))/276 }, 36000);

                       

                    }

                    await Task.Delay(1000);
                }
            });
        }



      



          
               
           private void timer1_Tick(object sender, EventArgs e)
           {
            hslCurveHistory1.SetLeftCurve("当前温度", pv, Color.DodgerBlue, HslControls.CurveStyle.Curve);
            hslCurveHistory1.SetRightCurve("当前控温", sv, Color.Tomato, HslControls.CurveStyle.Curve);
            hslCurveHistory1.SetRightCurve("输出比例", ot, Color.Yellow, HslControls.CurveStyle.Curve);
            hslCurveHistory1.SetDateTimes(times);

            hslCurveHistory1.ScrollToRight();
        }




        bool bt1 = true;
        private void button1_Click(object sender, EventArgs e)
        {
            if (bt1) { bt1 = false;button1.Text = "停止更新"; }
            else { bt1 = true; button1.Text = "更新中"; }
        }

        protected override void OnVisibleChanged(EventArgs e)//窗口控件显示时，定时器事件启动，不显示时，定时器事件停止
                                                             //定时器来更新UI,不需要后台一直更新显示的情况下适用此方式，优化性能？
        {                                                     //子窗口显示后启用定时器的方式更新UI控件，仍然产生了全局定时器，可能影响性能
            base.OnVisibleChanged(e);

            if (this.Visible & bt1)
            {
                // 当控件在前台显示时启动更新
                timer1.Start();
            }
            else
            {
                // 当控件不在前台显示时停止更新
                timer1.Stop();
            }
        }

        
    }
}
