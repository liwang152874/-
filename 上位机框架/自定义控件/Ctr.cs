using HslControls;
using NPOI.SS.Formula.Functions;
using S7.Net;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using 上位机框架.弹窗;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace 上位机框架.自定义控件
{
    public static class Ctr
    {

        //以下方法均由事件驱动，调用时在窗口load加载事件调用即可。


        //通用复位按钮方法，按下变色，写plc变量，松开白色，恢复plc变量
        public static void ButtonReset(System.Windows.Forms.Button button, string address, Plc plc)
        {
            button.MouseDown += (sender, e) =>
            {
                button.BackColor = Color.FromArgb(192, 192, 255);
                try { plc.Write(address, true); }
                catch { }

            };

            button.MouseUp += (sender, e) =>
            {
                button.BackColor = Color.White;

                try { plc.Write(address, false); }
                catch { }
            };
        }


        //通用切换按钮方法，切换按钮需要定义静态bool变量存储按钮的状态 按一次绿色 写变量1 按一次灰色 写变量0
        //checkbox改属性 autosize：fasle appearance:button flatstyle:flat  可选flatappearance.bordersize:0 backcolor:gray
        public static void ButtonOnoff(System.Windows.Forms.Button button, string address, Plc plc)
        {


            button.Click += (sender, e) =>
            {
              

                try
                {
                    bool b = plc.Read(address) == null ? false : Convert.ToBoolean(plc.Read(address));
                    plc.Write(address, !b);// 写入 PLC 中的状态
                   // b = !b;
                }


                catch { };


            };


        }

       




        //通用输入框方法，限制输入框类型和大小
        public static void TxtBox(System.Windows.Forms.TextBox textbox, string adress, Plc plc, string type, int valuemin, int valuemax)
        {

            textbox.Click += (sender, e) =>
            {
                Formkey formkey = new Formkey();

                formkey.OnOk = m =>
                {
                    textbox.Text = m;
                    formkey.Close();
                };
                if (type == "int")//此数据类型为PLC的 即int16位整数类型 dint32位 不同于计算机int32位 
                {
                    formkey.DigitalInput.EnableNegative = false;                // 禁用负号
                    formkey.DigitalInput.EnableSpot = false;                    // 禁用小数点
                    formkey.DigitalInput.InputCheck = m =>                      // 添加验证100-200的范围
                    {
                        ushort value = ushort.Parse(m);
                        if (value >= valuemin && value <= valuemax)
                        {
                            try { plc.Write(adress, value); }

                            catch { }
                            return true;
                        }
                        return false;
                    };
                }

                if (type == "dint")//注意这里默认16位整数类型 不支持32位整数
                {
                    formkey.DigitalInput.EnableNegative = false;                // 禁用负号
                    formkey.DigitalInput.EnableSpot = false;                    // 禁用小数点
                    formkey.DigitalInput.InputCheck = m =>                      // 添加验证100-200的范围
                    {
                        int value = int.Parse(m);
                        if (value >= valuemin && value <= valuemax)
                        {
                            try { plc.Write(adress, value); }

                            catch { }
                            return true;
                        }
                        return false;
                    };
                }

                if (type == "real")
                {

                    formkey.DigitalInput.InputCheck = m =>                      // 添加验证100-200的范围
                    {
                        float value = float.Parse(m);
                        if (value >= valuemin && value <= valuemax)
                        {
                            try { plc.Write(adress, value); }

                            catch { }
                            return true;
                        }
                        return false;
                    };
                }

                formkey.label(valuemin, valuemax);

                formkey.ShowDialog();

            };



        }

        //复合功能按钮：复位按钮+显示状态，由于按钮和输入框都是事件驱动，显示按钮又是UI循环更新，无法在此兼顾
        public static void ButtonColor(System.Windows.Forms.Button button, bool b)//UI线程循环调用，按钮颜色绑定变量
        {
            if (b)
            {
                if (button.BackgroundImage !=null)
                {
                    button.BackgroundImage = Properties.Resources.on;
                }
                else
                button.BackColor = Color.Lime;

            }
            else
            {
                if (button.BackgroundImage != null)
                {
                    button.BackgroundImage = Properties.Resources.off;
                }
                else

                    button.BackColor = Color.White;
            }

           
                    



        }
        //public static void ButtonColor(HslSwitch button, bool b)//UI线程循环调用，按钮颜色绑定变量
        //{
        //    if (b)
        //    {
                
        //        button.SwitchStatus = true;

        //    }
        //    else
        //    {
        //        button.SwitchStatus = false;
        //    }

        //}



        //label背景颜色绑定变量，循环中调用
        public static void LabelColor(System.Windows.Forms.Label label, bool b)//UI线程循环调用，文本颜色绑定变量
        {
            if (b)
            {
                label.BackColor = Color.Lime;
            }
            else
            {
                label.BackColor = Color.White;
            }

        }
    }
}

