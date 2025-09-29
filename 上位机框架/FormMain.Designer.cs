namespace 上位机框架
{
    partial class FormMain
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            this.panel1 = new System.Windows.Forms.Panel();
            this.buttonhome = new System.Windows.Forms.Button();
            this.button报警 = new System.Windows.Forms.Button();
            this.button参数 = new System.Windows.Forms.Button();
            this.buttonIO监控 = new System.Windows.Forms.Button();
            this.button记录 = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.labelstate = new System.Windows.Forms.Label();
            this.button历史曲线 = new System.Windows.Forms.Button();
            this.button浇注 = new System.Windows.Forms.Button();
            this.button加料 = new System.Windows.Forms.Button();
            this.button浇管 = new System.Windows.Forms.Button();
            this.button熔炉 = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.登录ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.退出ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.切换用户ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label报警计数 = new System.Windows.Forms.Label();
            this.button复位 = new System.Windows.Forms.Button();
            this.labelid = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.hslLanternAlarm1 = new HslControls.HslLanternAlarm();
            this.buttonmin = new System.Windows.Forms.Button();
            this.buttonclose = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(76)))));
            this.panel1.Controls.Add(this.buttonhome);
            this.panel1.Controls.Add(this.button报警);
            this.panel1.Controls.Add(this.button参数);
            this.panel1.Controls.Add(this.buttonIO监控);
            this.panel1.Controls.Add(this.button记录);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.labelstate);
            this.panel1.Controls.Add(this.button历史曲线);
            this.panel1.Controls.Add(this.button浇注);
            this.panel1.Controls.Add(this.button加料);
            this.panel1.Controls.Add(this.button浇管);
            this.panel1.Controls.Add(this.button熔炉);
            this.panel1.ForeColor = System.Drawing.SystemColors.Control;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(170, 800);
            this.panel1.TabIndex = 0;
            // 
            // buttonhome
            // 
            this.buttonhome.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.buttonhome.FlatAppearance.BorderSize = 0;
            this.buttonhome.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.buttonhome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonhome.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.buttonhome.Image = global::上位机框架.Properties.Resources.主页__6_;
            this.buttonhome.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonhome.Location = new System.Drawing.Point(7, 171);
            this.buttonhome.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.buttonhome.Name = "buttonhome";
            this.buttonhome.Size = new System.Drawing.Size(160, 50);
            this.buttonhome.TabIndex = 13;
            this.buttonhome.Text = "主页";
            this.buttonhome.UseVisualStyleBackColor = true;
            this.buttonhome.Click += new System.EventHandler(this.buttonhome_Click);
            // 
            // button报警
            // 
            this.button报警.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button报警.FlatAppearance.BorderSize = 0;
            this.button报警.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button报警.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button报警.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.button报警.Image = global::上位机框架.Properties.Resources.报警1__2_;
            this.button报警.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button报警.Location = new System.Drawing.Point(7, 621);
            this.button报警.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.button报警.Name = "button报警";
            this.button报警.Size = new System.Drawing.Size(160, 50);
            this.button报警.TabIndex = 12;
            this.button报警.Text = "报警";
            this.button报警.UseVisualStyleBackColor = true;
            this.button报警.Click += new System.EventHandler(this.button报警_Click);
            // 
            // button参数
            // 
            this.button参数.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button参数.FlatAppearance.BorderSize = 0;
            this.button参数.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button参数.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button参数.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.button参数.Image = global::上位机框架.Properties.Resources.设置__2_;
            this.button参数.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button参数.Location = new System.Drawing.Point(7, 571);
            this.button参数.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.button参数.Name = "button参数";
            this.button参数.Size = new System.Drawing.Size(160, 50);
            this.button参数.TabIndex = 11;
            this.button参数.Text = "参数";
            this.button参数.UseVisualStyleBackColor = true;
            this.button参数.Click += new System.EventHandler(this.button参数_Click);
            // 
            // buttonIO监控
            // 
            this.buttonIO监控.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.buttonIO监控.FlatAppearance.BorderSize = 0;
            this.buttonIO监控.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.buttonIO监控.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonIO监控.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.buttonIO监控.Image = global::上位机框架.Properties.Resources.监控__2_;
            this.buttonIO监控.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonIO监控.Location = new System.Drawing.Point(7, 521);
            this.buttonIO监控.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.buttonIO监控.Name = "buttonIO监控";
            this.buttonIO监控.Size = new System.Drawing.Size(160, 50);
            this.buttonIO监控.TabIndex = 10;
            this.buttonIO监控.Text = "IO监控";
            this.buttonIO监控.UseVisualStyleBackColor = true;
            this.buttonIO监控.Click += new System.EventHandler(this.buttonIO监控_Click);
            // 
            // button记录
            // 
            this.button记录.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button记录.FlatAppearance.BorderSize = 0;
            this.button记录.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button记录.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button记录.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.button记录.Image = global::上位机框架.Properties.Resources.记录__2_;
            this.button记录.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button记录.Location = new System.Drawing.Point(7, 471);
            this.button记录.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.button记录.Name = "button记录";
            this.button记录.Size = new System.Drawing.Size(160, 50);
            this.button记录.TabIndex = 9;
            this.button记录.Text = "记录";
            this.button记录.UseVisualStyleBackColor = true;
            this.button记录.Click += new System.EventHandler(this.button记录_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(147, 150);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // panel3
            // 
            this.panel3.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.panel3.Location = new System.Drawing.Point(0, 171);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(7, 50);
            this.panel3.TabIndex = 6;
            this.panel3.Visible = false;
            // 
            // labelstate
            // 
            this.labelstate.AutoSize = true;
            this.labelstate.Location = new System.Drawing.Point(12, 770);
            this.labelstate.Name = "labelstate";
            this.labelstate.Size = new System.Drawing.Size(99, 21);
            this.labelstate.TabIndex = 8;
            this.labelstate.Text = "PLC连接中...";
            // 
            // button历史曲线
            // 
            this.button历史曲线.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button历史曲线.FlatAppearance.BorderSize = 0;
            this.button历史曲线.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button历史曲线.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button历史曲线.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.button历史曲线.Image = global::上位机框架.Properties.Resources.曲线__2_;
            this.button历史曲线.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button历史曲线.Location = new System.Drawing.Point(7, 421);
            this.button历史曲线.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.button历史曲线.Name = "button历史曲线";
            this.button历史曲线.Size = new System.Drawing.Size(160, 50);
            this.button历史曲线.TabIndex = 5;
            this.button历史曲线.Text = "历史曲线";
            this.button历史曲线.UseVisualStyleBackColor = true;
            this.button历史曲线.Click += new System.EventHandler(this.button历史曲线_Click);
            // 
            // button浇注
            // 
            this.button浇注.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button浇注.FlatAppearance.BorderSize = 0;
            this.button浇注.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button浇注.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button浇注.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.button浇注.Image = ((System.Drawing.Image)(resources.GetObject("button浇注.Image")));
            this.button浇注.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button浇注.Location = new System.Drawing.Point(7, 371);
            this.button浇注.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.button浇注.Name = "button浇注";
            this.button浇注.Size = new System.Drawing.Size(160, 50);
            this.button浇注.TabIndex = 4;
            this.button浇注.Text = "浇注";
            this.button浇注.UseVisualStyleBackColor = true;
            this.button浇注.Click += new System.EventHandler(this.button浇注_Click);
            // 
            // button加料
            // 
            this.button加料.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button加料.FlatAppearance.BorderSize = 0;
            this.button加料.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button加料.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button加料.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.button加料.Image = ((System.Drawing.Image)(resources.GetObject("button加料.Image")));
            this.button加料.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button加料.Location = new System.Drawing.Point(7, 321);
            this.button加料.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.button加料.Name = "button加料";
            this.button加料.Size = new System.Drawing.Size(160, 50);
            this.button加料.TabIndex = 3;
            this.button加料.Text = "加料";
            this.button加料.UseVisualStyleBackColor = true;
            this.button加料.Click += new System.EventHandler(this.button加料_Click);
            // 
            // button浇管
            // 
            this.button浇管.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button浇管.FlatAppearance.BorderSize = 0;
            this.button浇管.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button浇管.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button浇管.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.button浇管.Image = ((System.Drawing.Image)(resources.GetObject("button浇管.Image")));
            this.button浇管.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button浇管.Location = new System.Drawing.Point(7, 271);
            this.button浇管.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.button浇管.Name = "button浇管";
            this.button浇管.Size = new System.Drawing.Size(160, 50);
            this.button浇管.TabIndex = 2;
            this.button浇管.Text = "浇管";
            this.button浇管.UseVisualStyleBackColor = true;
            this.button浇管.Click += new System.EventHandler(this.button浇管_Click);
            // 
            // button熔炉
            // 
            this.button熔炉.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button熔炉.FlatAppearance.BorderSize = 0;
            this.button熔炉.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button熔炉.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button熔炉.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.button熔炉.Image = ((System.Drawing.Image)(resources.GetObject("button熔炉.Image")));
            this.button熔炉.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button熔炉.Location = new System.Drawing.Point(7, 221);
            this.button熔炉.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.button熔炉.Name = "button熔炉";
            this.button熔炉.Size = new System.Drawing.Size(160, 50);
            this.button熔炉.TabIndex = 1;
            this.button熔炉.Text = "熔炉";
            this.button熔炉.UseVisualStyleBackColor = true;
            this.button熔炉.Click += new System.EventHandler(this.button熔炉_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.AutoSize = false;
            this.menuStrip1.BackColor = System.Drawing.Color.Transparent;
            this.menuStrip1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.menuStrip1.Dock = System.Windows.Forms.DockStyle.None;
            this.menuStrip1.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1,
            this.登录ToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(864, 28);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(167, 40);
            this.menuStrip1.TabIndex = 2;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.AutoSize = false;
            this.toolStripMenuItem1.BackColor = System.Drawing.Color.Transparent;
            this.toolStripMenuItem1.BackgroundImage = global::上位机框架.Properties.Resources.登录;
            this.toolStripMenuItem1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.toolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem2,
            this.toolStripMenuItem3});
            this.toolStripMenuItem1.ForeColor = System.Drawing.Color.Black;
            this.toolStripMenuItem1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(160, 35);
            this.toolStripMenuItem1.Text = "登录";
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(144, 26);
            this.toolStripMenuItem2.Text = "退出登录";
            this.toolStripMenuItem2.Click += new System.EventHandler(this.toolStripMenuItem2_Click);
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.BackColor = System.Drawing.Color.Transparent;
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(144, 26);
            this.toolStripMenuItem3.Text = "切换用户";
            this.toolStripMenuItem3.Click += new System.EventHandler(this.toolStripMenuItem3_Click);
            // 
            // 登录ToolStripMenuItem
            // 
            this.登录ToolStripMenuItem.AutoSize = false;
            this.登录ToolStripMenuItem.BackColor = System.Drawing.Color.Transparent;
            this.登录ToolStripMenuItem.BackgroundImage = global::上位机框架.Properties.Resources.登录;
            this.登录ToolStripMenuItem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.登录ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.退出ToolStripMenuItem,
            this.切换用户ToolStripMenuItem});
            this.登录ToolStripMenuItem.ForeColor = System.Drawing.Color.Black;
            this.登录ToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.登录ToolStripMenuItem.Name = "登录ToolStripMenuItem";
            this.登录ToolStripMenuItem.Size = new System.Drawing.Size(160, 35);
            this.登录ToolStripMenuItem.Text = "登录";
            // 
            // 退出ToolStripMenuItem
            // 
            this.退出ToolStripMenuItem.Name = "退出ToolStripMenuItem";
            this.退出ToolStripMenuItem.Size = new System.Drawing.Size(144, 26);
            this.退出ToolStripMenuItem.Text = "退出登录";
            // 
            // 切换用户ToolStripMenuItem
            // 
            this.切换用户ToolStripMenuItem.BackColor = System.Drawing.Color.Transparent;
            this.切换用户ToolStripMenuItem.Name = "切换用户ToolStripMenuItem";
            this.切换用户ToolStripMenuItem.Size = new System.Drawing.Size(144, 26);
            this.切换用户ToolStripMenuItem.Text = "切换用户";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.panel2.Location = new System.Drawing.Point(170, 65);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1030, 735);
            this.panel2.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(40, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(74, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "介绍页面";
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label3.Location = new System.Drawing.Point(46, 58);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(954, 653);
            this.label3.TabIndex = 1;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.DarkTurquoise;
            this.panel4.Controls.Add(this.label报警计数);
            this.panel4.Controls.Add(this.button复位);
            this.panel4.Controls.Add(this.menuStrip1);
            this.panel4.Controls.Add(this.labelid);
            this.panel4.Controls.Add(this.label5);
            this.panel4.Controls.Add(this.hslLanternAlarm1);
            this.panel4.Controls.Add(this.buttonmin);
            this.panel4.Controls.Add(this.buttonclose);
            this.panel4.Controls.Add(this.label2);
            this.panel4.Location = new System.Drawing.Point(170, 0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(1030, 65);
            this.panel4.TabIndex = 2;
            this.panel4.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panel4_MouseDown);
            this.panel4.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panel4_MouseMove);
            // 
            // label报警计数
            // 
            this.label报警计数.BackColor = System.Drawing.Color.Tomato;
            this.label报警计数.ForeColor = System.Drawing.Color.White;
            this.label报警计数.Location = new System.Drawing.Point(131, 29);
            this.label报警计数.Name = "label报警计数";
            this.label报警计数.Size = new System.Drawing.Size(32, 20);
            this.label报警计数.TabIndex = 178;
            this.label报警计数.Text = "00";
            this.label报警计数.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label报警计数.Click += new System.EventHandler(this.label报警计数_Click);
            // 
            // button复位
            // 
            this.button复位.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.button复位.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button复位.FlatAppearance.BorderSize = 0;
            this.button复位.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button复位.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button复位.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.button复位.ForeColor = System.Drawing.SystemColors.Control;
            this.button复位.Image = global::上位机框架.Properties.Resources.确认框__5_;
            this.button复位.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button复位.Location = new System.Drawing.Point(0, 0);
            this.button复位.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.button复位.Name = "button复位";
            this.button复位.Size = new System.Drawing.Size(109, 65);
            this.button复位.TabIndex = 14;
            this.button复位.Text = "报警复位";
            this.button复位.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button复位.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.button复位.UseVisualStyleBackColor = true;
            this.button复位.MouseDown += new System.Windows.Forms.MouseEventHandler(this.button复位_MouseDown);
            this.button复位.MouseUp += new System.Windows.Forms.MouseEventHandler(this.button复位_MouseUp);
            // 
            // labelid
            // 
            this.labelid.AutoSize = true;
            this.labelid.ForeColor = System.Drawing.Color.White;
            this.labelid.Location = new System.Drawing.Point(811, 41);
            this.labelid.Name = "labelid";
            this.labelid.Size = new System.Drawing.Size(31, 21);
            this.labelid.TabIndex = 177;
            this.labelid.Text = "***";
            this.labelid.TextChanged += new System.EventHandler(this.labelid_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(732, 41);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(90, 21);
            this.label5.TabIndex = 176;
            this.label5.Text = "当前用户：";
            // 
            // hslLanternAlarm1
            // 
            this.hslLanternAlarm1.IsAlarm = true;
            this.hslLanternAlarm1.LightColor = System.Drawing.Color.LightGray;
            this.hslLanternAlarm1.Location = new System.Drawing.Point(127, 9);
            this.hslLanternAlarm1.Name = "hslLanternAlarm1";
            this.hslLanternAlarm1.Size = new System.Drawing.Size(40, 50);
            this.hslLanternAlarm1.TabIndex = 175;
            this.hslLanternAlarm1.Visible = false;
            this.hslLanternAlarm1.Click += new System.EventHandler(this.hslLanternAlarm1_Click);
            // 
            // buttonmin
            // 
            this.buttonmin.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.buttonmin.FlatAppearance.BorderSize = 0;
            this.buttonmin.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.buttonmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonmin.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.buttonmin.Image = ((System.Drawing.Image)(resources.GetObject("buttonmin.Image")));
            this.buttonmin.Location = new System.Drawing.Point(970, 0);
            this.buttonmin.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.buttonmin.Name = "buttonmin";
            this.buttonmin.Size = new System.Drawing.Size(30, 20);
            this.buttonmin.TabIndex = 10;
            this.buttonmin.UseVisualStyleBackColor = true;
            this.buttonmin.Click += new System.EventHandler(this.Buttonmin_Click);
            // 
            // buttonclose
            // 
            this.buttonclose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.buttonclose.FlatAppearance.BorderSize = 0;
            this.buttonclose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.buttonclose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonclose.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.buttonclose.Image = ((System.Drawing.Image)(resources.GetObject("buttonclose.Image")));
            this.buttonclose.Location = new System.Drawing.Point(1000, 0);
            this.buttonclose.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.buttonclose.Name = "buttonclose";
            this.buttonclose.Size = new System.Drawing.Size(30, 20);
            this.buttonclose.TabIndex = 9;
            this.buttonclose.UseVisualStyleBackColor = true;
            this.buttonclose.Click += new System.EventHandler(this.Buttonclose_Click);
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("微软雅黑", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(247, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(475, 46);
            this.label2.TabIndex = 2;
            this.label2.Text = "苏州锦通自动化设备有限公司";
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel4);
            this.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.Name = "FormMain";
            this.Padding = new System.Windows.Forms.Padding(33, 105, 33, 35);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "工控上位机";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button浇注;
        private System.Windows.Forms.Button button加料;
        private System.Windows.Forms.Button button浇管;
        private System.Windows.Forms.Button button熔炉;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button button历史曲线;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label labelstate;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button buttonclose;
        private System.Windows.Forms.Button buttonmin;
        private System.Windows.Forms.Button button报警;
        private System.Windows.Forms.Button button参数;
        private System.Windows.Forms.Button buttonIO监控;
        private System.Windows.Forms.Button button记录;
        private System.Windows.Forms.Button buttonhome;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private HslControls.HslLanternAlarm hslLanternAlarm1;
        private System.Windows.Forms.Label labelid;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem 登录ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 退出ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 切换用户ToolStripMenuItem;
        private System.Windows.Forms.Button button复位;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label报警计数;
    }
}

