using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.ComponentModel;

namespace 上位机框架.自定义控件
{
    internal class Arrow : Control
    {
        // 箭头方向枚举
        public enum ArrowDirection
        {
            Up,
            Down,
            Left,
            Right
        }

        // 箭头方向属性
        private ArrowDirection _direction = ArrowDirection.Right;
        public ArrowDirection Direction
        {
            get { return _direction; }
            set
            {
                _direction = value;
                Invalidate(); // 触发重绘
            }
        }

        // 箭头颜色属性
        private Color _arrowColor = Color.Lime;
        public Color ArrowColor
        {
            get { return _arrowColor; }
            set
            {
                _arrowColor = value;
                Invalidate(); // 触发重绘
            }
        }

        // 构造函数
        public Arrow()
        {
            this.Size = new Size(20,20); // 默认大小
            this.DoubleBuffered = true; // 启用双缓冲，减少闪烁
        }

        // 重写 OnPaint 方法，绘制箭头
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // 获取绘图表面
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias; // 抗锯齿

            // 计算箭头的大小和位置
            int arrowWidth = this.Width / 2;
            int arrowHeight = this.Height / 2;
            PointF[] arrowPoints = GetArrowPoints(arrowWidth, arrowHeight);

            // 绘制箭头
            using (Brush brush = new SolidBrush(_arrowColor))
            {
                g.FillPolygon(brush, arrowPoints);
            }
        }

        // 根据方向计算箭头的点
        private PointF[] GetArrowPoints(int width, int height)
        {
            PointF[] points;

            switch (_direction)
            {
                case ArrowDirection.Up:
                    points = new PointF[]
                    {
                    new PointF(this.Width / 2, 0), // 顶点
                    new PointF(0, this.Height),    // 左下角
                    new PointF(this.Width, this.Height) // 右下角
                    };
                    break;
                case ArrowDirection.Down:
                    points = new PointF[]
                    {
                    new PointF(this.Width / 2, this.Height), // 底点
                    new PointF(0, 0),                       // 左上角
                    new PointF(this.Width, 0)               // 右上角
                    };
                    break;
                case ArrowDirection.Left:
                    points = new PointF[]
                    {
                    new PointF(0, this.Height / 2), // 左点
                    new PointF(this.Width, 0),       // 右上角
                    new PointF(this.Width, this.Height) // 右下角
                    };
                    break;
                case ArrowDirection.Right:
                    points = new PointF[]
                    {
                    new PointF(this.Width, this.Height / 2), // 右点
                    new PointF(0, 0),                        // 左上角
                    new PointF(0, this.Height)              // 左下角
                    };
                    break;
                default:
                    points = new PointF[0];
                    break;
            }

            return points;
        }

        // 重写 OnResize 方法，调整箭头大小
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Invalidate(); // 触发重绘
        }
    }
}
