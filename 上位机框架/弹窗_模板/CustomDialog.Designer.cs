namespace 上位机框架.弹窗_模板
{
    partial class CustomDialog
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.buttonyes = new System.Windows.Forms.Button();
            this.buttonno = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // buttonyes
            // 
            this.buttonyes.Location = new System.Drawing.Point(79, 156);
            this.buttonyes.Name = "buttonyes";
            this.buttonyes.Size = new System.Drawing.Size(75, 23);
            this.buttonyes.TabIndex = 0;
            this.buttonyes.Text = "YES";
            this.buttonyes.UseVisualStyleBackColor = true;
            this.buttonyes.Click += new System.EventHandler(this.buttonyes_Click);
            // 
            // buttonno
            // 
            this.buttonno.Location = new System.Drawing.Point(237, 155);
            this.buttonno.Name = "buttonno";
            this.buttonno.Size = new System.Drawing.Size(75, 23);
            this.buttonno.TabIndex = 1;
            this.buttonno.Text = "NO";
            this.buttonno.UseVisualStyleBackColor = true;
            this.buttonno.Click += new System.EventHandler(this.buttonno_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(119, 68);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 12);
            this.label1.TabIndex = 2;
            this.label1.Text = "确认初始化参数吗？";
            // 
            // 弹窗
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(389, 254);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonno);
            this.Controls.Add(this.buttonyes);
            this.Name = "弹窗";
            this.Text = "弹窗";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonyes;
        private System.Windows.Forms.Button buttonno;
        private System.Windows.Forms.Label label1;
    }
}