using S7.Net;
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
using 上位机框架.弹窗;
using 上位机框架.自定义控件;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace 上位机框架.子窗口
{
    public partial class UserControl1主页 : UserControl
    {
        public UserControl1主页()
        {
            InitializeComponent();




        }






        private void UserControl1_Load(object sender, EventArgs e)
        {
            try
            {


                //封装的按钮方法要在初始化或加载时启用事件。
               



                Task.Run(async () =>
           {
               while (true)
               {
                   if (FormMain.dataget)
                   {                     
                       this.Invoke(new Action(() =>//在分支线程操作主线程UI控件
                       {
                           Ctr.LabelColor(labelpump1, bool.Parse(FormMain.Dic["Q浇注变频器启动"]));
                           Ctr.LabelColor(labelpump2, bool.Parse(FormMain.Dic["M_自动转液中"]));
                           Ctr.LabelColor(labelpump3, bool.Parse(FormMain.Dic["M_促熔泵运转中"]));

                           labeltemp1.Text = FormMain.Dic["I实际温度一"];
                           labeltemp2.Text = FormMain.Dic["I实际温度二"];
                           labeltemp3.Text = FormMain.Dic["I实际温度三"];
                           labeltemp4.Text = FormMain.Dic["I实际温度四"];
                           labeltemp5.Text = FormMain.Dic["I实际温度五"];
                           labeltemp6.Text = FormMain.Dic["I实际温度六"];
                           labeltemp7.Text = FormMain.Dic["I实际温度七"];
                           labeltemp8.Text = FormMain.Dic["I实际温度八"];

                          



                       }));
                       await Task.Delay(1);
                   }



               }
           });
        }
            catch { }
        }

    }
}
