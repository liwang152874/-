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
using 上位机框架.自定义控件;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;
using S7.Net;

namespace 上位机框架.弹窗_模板
{
    public partial class Heating : UserControl
    {
        public Heating()
        {
            InitializeComponent();
           

        }

        public string name
        {
            get { return groupBox1.Text; }
            set { groupBox1.Text = value; }
        }
       public string temp
        {
            get { return labeltemp.Text; }
            set { labeltemp.Text = value; }
        }

        //public string temp ;
        // public bool start = false;
        public bool startstate = false;
        //public bool stop = false;
        public string tempset, rate, limit;
        public string buttonstartadress, buttonstopadress, texttempadress, textrateadress, textlimitadress;
        //public string temptype,ratetype;
        public int tempmin, tempmax,ratemin,ratemax,limitmin,limitmax;
        public Plc plc;

        private void Heating_Load(object sender, EventArgs e)
        {

           // groupBox1.BackColor = Color.LightBlue;
           
            //tempset= textBoxtemp.Text;
            //rate= textBoxrate.Text;
            //limit=textBoxlimit.Text;

            Ctr.ButtonReset(buttonstart, buttonstartadress, plc);
            Ctr.ButtonReset(buttonstop, buttonstopadress, plc);

            Ctr.TxtBox(textBoxtemp, texttempadress, plc, "real", tempmin, tempmax);
            Ctr.TxtBox(textBoxrate, textrateadress, plc, "real", ratemin, ratemax);
            Ctr.TxtBox(textBoxlimit, textlimitadress, plc, "real", limitmin, limitmax);

        }
    }
}
