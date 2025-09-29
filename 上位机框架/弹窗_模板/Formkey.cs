using HslControls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 上位机框架.弹窗
{
    

        public  partial class Formkey : Form
        {
            //
            // 摘要:
            //     Required designer variable.
            private IContainer components = null;

            private Input hslDigitalInput1;

            //
            // 摘要:
            //     当按ok键触发的信息
            [Browsable(false)]
            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public Action<string> OnOk
            {
                get
                {
                    return hslDigitalInput1.OnOk;
                }
                set
                {
                    hslDigitalInput1.OnOk = value;
                }
            }

            //
            // 摘要:
            //     当前的显示控件，可以用来更改一些属性设计。
            public Input DigitalInput => hslDigitalInput1;

            public Formkey(Action<string> onOk = null)
            {
                InitializeComponent();
                OnOk = onOk;
            }

            //
            // 摘要:
            //     Clean up any resources being used.
            //
            // 参数:
            //   disposing:
            //     true if managed resources should be disposed; otherwise, false.
            protected override void Dispose(bool disposing)
            {
                if (disposing && components != null)
                {
                    components.Dispose();
                }

                base.Dispose(disposing);
            }

        public void label(int valuemin,int valuemax)
        {
            label1.Text = "范围：" + valuemin + "-" + valuemax;
        }




        //
        // 摘要:
        //     Required method for Designer support - do not modify the contents of this method
        //     with the code editor.
        private void InitializeComponent()
            {
            this.hslDigitalInput1 = new Input();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // hslDigitalInput1
            // 
            this.hslDigitalInput1.BackColor = System.Drawing.Color.Linen;
            this.hslDigitalInput1.ButtonColor = System.Drawing.Color.Beige;
            this.hslDigitalInput1.DisplayBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(225)))), ((int)(((byte)(213)))));
            this.hslDigitalInput1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.hslDigitalInput1.EnableNegative = true;
            this.hslDigitalInput1.EnableSpot = true;
            this.hslDigitalInput1.Font = new System.Drawing.Font("微软雅黑", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.hslDigitalInput1.ForeColor = System.Drawing.Color.Black;
            this.hslDigitalInput1.LedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(225)))), ((int)(((byte)(213)))));
            this.hslDigitalInput1.LedForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.hslDigitalInput1.Location = new System.Drawing.Point(0, 27);
            this.hslDigitalInput1.Name = "hslDigitalInput1";
            this.hslDigitalInput1.Size = new System.Drawing.Size(284, 330);
            this.hslDigitalInput1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 27);
            this.label1.TabIndex = 1;
            this.label1.Text = "label1";
            // 
            // Formkey
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(284, 357);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.hslDigitalInput1);
            this.Font = new System.Drawing.Font("微软雅黑", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(292, 347);
            this.Name = "Formkey";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.ResumeLayout(false);
            this.PerformLayout();

            }
    }

    }

