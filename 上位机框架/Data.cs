using S7.Net.Types;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 上位机框架
{
    internal class Data
    {
        public static BitArray plcbool { get; set; }
        public static ushort[] plcword{get;set;}
        public static uint[] plcdword { get;set;}
        public static float[] plcreal {  get;set;}
        public static BitArray plcin { get;set;}
        public static BitArray plcout { get;set;}

        public static byte[] plcbyte { get;set;}

        public static Dictionary<string, string> iniData = new Dictionary<string, string>();


        //plc和上位机交互变量 M E I Q     H D
        bool M_Bheat = plcbool[0];
        float M_Btemperature1 = plcreal[0];

        bool H_start = plcbool[1];
        uint D_settemperature1 = plcdword[0];

        // uint aa = PlcInfo.ByteToDint(plcbyte, 0);

       public static int W = 1030, L = 735,L1=635;
       public static  string connectionString = "Data Source=data.sqlite";//未具名文件夹地址时，在bin-debug文件夹下创建


    }


}
