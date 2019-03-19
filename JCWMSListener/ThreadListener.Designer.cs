namespace JCWMSListener
{
    partial class ThreadListener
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
            this.components = new System.ComponentModel.Container();
            this.Listener = new System.Windows.Forms.Timer(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.LcNum = new DevExpress.XtraEditors.LabelControl();
            this.dgThreadInfo = new System.Windows.Forms.DataGridView();
            this.ThreadID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ThreadName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LbDurTime = new DevExpress.XtraEditors.LabelControl();
            this.LcDay = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.LcMinute = new DevExpress.XtraEditors.LabelControl();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.LcHour = new DevExpress.XtraEditors.LabelControl();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.LcSecond = new DevExpress.XtraEditors.LabelControl();
            this.labelControl5 = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.dgThreadInfo)).BeginInit();
            this.SuspendLayout();
            // 
            // Listener
            // 
            this.Listener.Enabled = true;
            this.Listener.Interval = 1000;
            this.Listener.Tick += new System.EventHandler(this.Listener_Tick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(17, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(147, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "JCWMS实时线程数：";
            // 
            // LcNum
            // 
            this.LcNum.Location = new System.Drawing.Point(170, 15);
            this.LcNum.Name = "LcNum";
            this.LcNum.Size = new System.Drawing.Size(8, 18);
            this.LcNum.TabIndex = 1;
            this.LcNum.Text = "0";
            // 
            // dgThreadInfo
            // 
            this.dgThreadInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgThreadInfo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ThreadID,
            this.ThreadName});
            this.dgThreadInfo.Location = new System.Drawing.Point(20, 78);
            this.dgThreadInfo.Name = "dgThreadInfo";
            this.dgThreadInfo.RowTemplate.Height = 27;
            this.dgThreadInfo.Size = new System.Drawing.Size(425, 777);
            this.dgThreadInfo.TabIndex = 2;
            // 
            // ThreadID
            // 
            this.ThreadID.HeaderText = "线程ID";
            this.ThreadID.Name = "ThreadID";
            // 
            // ThreadName
            // 
            this.ThreadName.HeaderText = "线程描述";
            this.ThreadName.Name = "ThreadName";
            this.ThreadName.Width = 200;
            // 
            // LbDurTime
            // 
            this.LbDurTime.Location = new System.Drawing.Point(20, 45);
            this.LbDurTime.Name = "LbDurTime";
            this.LbDurTime.Size = new System.Drawing.Size(75, 18);
            this.LbDurTime.TabIndex = 3;
            this.LbDurTime.Text = "运行时间：";
            // 
            // LcDay
            // 
            this.LcDay.Location = new System.Drawing.Point(86, 45);
            this.LcDay.Name = "LcDay";
            this.LcDay.Size = new System.Drawing.Size(0, 18);
            this.LcDay.TabIndex = 4;
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(125, 46);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(15, 18);
            this.labelControl2.TabIndex = 5;
            this.labelControl2.Text = "天";
            // 
            // LcMinute
            // 
            this.LcMinute.Location = new System.Drawing.Point(199, 46);
            this.LcMinute.Name = "LcMinute";
            this.LcMinute.Size = new System.Drawing.Size(0, 18);
            this.LcMinute.TabIndex = 8;
            // 
            // labelControl4
            // 
            this.labelControl4.Location = new System.Drawing.Point(178, 46);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(15, 18);
            this.labelControl4.TabIndex = 7;
            this.labelControl4.Text = "时";
            // 
            // LcHour
            // 
            this.LcHour.Location = new System.Drawing.Point(145, 46);
            this.LcHour.Name = "LcHour";
            this.LcHour.Size = new System.Drawing.Size(0, 18);
            this.LcHour.TabIndex = 6;
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(227, 46);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(15, 18);
            this.labelControl1.TabIndex = 9;
            this.labelControl1.Text = "分";
            // 
            // LcSecond
            // 
            this.LcSecond.Location = new System.Drawing.Point(248, 46);
            this.LcSecond.Name = "LcSecond";
            this.LcSecond.Size = new System.Drawing.Size(0, 18);
            this.LcSecond.TabIndex = 10;
            // 
            // labelControl5
            // 
            this.labelControl5.Location = new System.Drawing.Point(279, 46);
            this.labelControl5.Name = "labelControl5";
            this.labelControl5.Size = new System.Drawing.Size(15, 18);
            this.labelControl5.TabIndex = 11;
            this.labelControl5.Text = "秒";
            // 
            // ThreadListener
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(457, 867);
            this.Controls.Add(this.labelControl5);
            this.Controls.Add(this.LcSecond);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.LcMinute);
            this.Controls.Add(this.labelControl4);
            this.Controls.Add(this.LcHour);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.LcDay);
            this.Controls.Add(this.LbDurTime);
            this.Controls.Add(this.dgThreadInfo);
            this.Controls.Add(this.LcNum);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "ThreadListener";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "JCWMS服务线程查看";
            this.Load += new System.EventHandler(this.ThreadListener_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgThreadInfo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer Listener;
        private System.Windows.Forms.Label label1;
        private DevExpress.XtraEditors.LabelControl LcNum;
        private System.Windows.Forms.DataGridView dgThreadInfo;
        private System.Windows.Forms.DataGridViewTextBoxColumn ThreadID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ThreadName;
        private DevExpress.XtraEditors.LabelControl LbDurTime;
        private DevExpress.XtraEditors.LabelControl LcDay;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl LcMinute;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.LabelControl LcHour;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl LcSecond;
        private DevExpress.XtraEditors.LabelControl labelControl5;

    }
}

