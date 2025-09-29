using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 上位机框架.弹窗_模板
{
    public partial class CustomDialog : Form
    {
        public CustomDialog()
        {
            InitializeComponent();
        }

        // 自定义事件，在确认按钮点击时触发
        public event EventHandler ConfirmClicked;


        private void buttonyes_Click(object sender, EventArgs e)
        {
            ConfirmClicked?.Invoke(this, EventArgs.Empty);

            // 关闭对话框
            this.Close();
        }

        private void buttonno_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
