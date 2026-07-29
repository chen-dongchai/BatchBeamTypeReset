namespace BatchTypeReset
{
    partial class Form1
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
            this.filterwork = new System.Windows.Forms.Button();
            this.levelcheck = new System.Windows.Forms.CheckBox();
            this.typecheck = new System.Windows.Forms.CheckBox();
            this.keywordcheck = new System.Windows.Forms.CheckBox();
            this.fliterchooselab = new System.Windows.Forms.Label();
            this.floorlist = new System.Windows.Forms.CheckedListBox();
            this.typelist = new System.Windows.Forms.CheckedListBox();
            this.keywordtxt = new System.Windows.Forms.TextBox();
            this.typechoooselab = new System.Windows.Forms.Label();
            this.checkedtypelist = new System.Windows.Forms.CheckedListBox();
            this.resetwork = new System.Windows.Forms.Button();
            this.typechoose = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.straightchange = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // filterwork
            // 
            this.filterwork.Location = new System.Drawing.Point(189, 501);
            this.filterwork.Name = "filterwork";
            this.filterwork.Size = new System.Drawing.Size(154, 40);
            this.filterwork.TabIndex = 0;
            this.filterwork.Text = "获取对应梁";
            this.filterwork.UseVisualStyleBackColor = true;
            this.filterwork.Click += new System.EventHandler(this.button1_Click);
            // 
            // levelcheck
            // 
            this.levelcheck.AutoSize = true;
            this.levelcheck.Location = new System.Drawing.Point(38, 121);
            this.levelcheck.Name = "levelcheck";
            this.levelcheck.Size = new System.Drawing.Size(133, 22);
            this.levelcheck.TabIndex = 2;
            this.levelcheck.Text = " 按楼层筛选";
            this.levelcheck.UseVisualStyleBackColor = true;
            this.levelcheck.CheckedChanged += new System.EventHandler(this.levelcheck_CheckedChanged);
            // 
            // typecheck
            // 
            this.typecheck.AutoSize = true;
            this.typecheck.Location = new System.Drawing.Point(38, 283);
            this.typecheck.Name = "typecheck";
            this.typecheck.Size = new System.Drawing.Size(124, 22);
            this.typecheck.TabIndex = 3;
            this.typecheck.Text = "按类型筛选";
            this.typecheck.UseVisualStyleBackColor = true;
            this.typecheck.CheckedChanged += new System.EventHandler(this.typecheck_CheckedChanged);
            // 
            // keywordcheck
            // 
            this.keywordcheck.AutoSize = true;
            this.keywordcheck.Location = new System.Drawing.Point(38, 443);
            this.keywordcheck.Name = "keywordcheck";
            this.keywordcheck.Size = new System.Drawing.Size(214, 22);
            this.keywordcheck.TabIndex = 4;
            this.keywordcheck.Text = "使用类型的关键词筛选";
            this.keywordcheck.UseVisualStyleBackColor = true;
            this.keywordcheck.CheckedChanged += new System.EventHandler(this.keywordcheck_CheckedChanged);
            // 
            // fliterchooselab
            // 
            this.fliterchooselab.AutoSize = true;
            this.fliterchooselab.Location = new System.Drawing.Point(44, 56);
            this.fliterchooselab.Name = "fliterchooselab";
            this.fliterchooselab.Size = new System.Drawing.Size(152, 18);
            this.fliterchooselab.TabIndex = 5;
            this.fliterchooselab.Text = "筛选需要更改的梁";
            this.fliterchooselab.Click += new System.EventHandler(this.fliterchoose_Click);
            // 
            // floorlist
            // 
            this.floorlist.FormattingEnabled = true;
            this.floorlist.Location = new System.Drawing.Point(177, 121);
            this.floorlist.Name = "floorlist";
            this.floorlist.Size = new System.Drawing.Size(455, 104);
            this.floorlist.TabIndex = 6;
            this.floorlist.SelectedIndexChanged += new System.EventHandler(this.floorlist_SelectedIndexChanged);
            // 
            // typelist
            // 
            this.typelist.FormattingEnabled = true;
            this.typelist.Location = new System.Drawing.Point(177, 283);
            this.typelist.Name = "typelist";
            this.typelist.Size = new System.Drawing.Size(455, 104);
            this.typelist.TabIndex = 7;
            // 
            // keywordtxt
            // 
            this.keywordtxt.Location = new System.Drawing.Point(300, 441);
            this.keywordtxt.Name = "keywordtxt";
            this.keywordtxt.Size = new System.Drawing.Size(254, 28);
            this.keywordtxt.TabIndex = 8;
            // 
            // typechoooselab
            // 
            this.typechoooselab.AutoSize = true;
            this.typechoooselab.Location = new System.Drawing.Point(826, 56);
            this.typechoooselab.Name = "typechoooselab";
            this.typechoooselab.Size = new System.Drawing.Size(206, 18);
            this.typechoooselab.TabIndex = 10;
            this.typechoooselab.Text = "选择一个梁类型作为模板";
            // 
            // checkedtypelist
            // 
            this.checkedtypelist.FormattingEnabled = true;
            this.checkedtypelist.Location = new System.Drawing.Point(673, 108);
            this.checkedtypelist.Name = "checkedtypelist";
            this.checkedtypelist.Size = new System.Drawing.Size(526, 104);
            this.checkedtypelist.TabIndex = 11;
            // 
            // resetwork
            // 
            this.resetwork.Location = new System.Drawing.Point(988, 441);
            this.resetwork.Name = "resetwork";
            this.resetwork.Size = new System.Drawing.Size(201, 70);
            this.resetwork.TabIndex = 17;
            this.resetwork.Text = "修改该类型参数并替换";
            this.resetwork.UseVisualStyleBackColor = true;
            this.resetwork.Click += new System.EventHandler(this.resetwork_Click);
            // 
            // typechoose
            // 
            this.typechoose.Location = new System.Drawing.Point(862, 252);
            this.typechoose.Name = "typechoose";
            this.typechoose.Size = new System.Drawing.Size(139, 53);
            this.typechoose.TabIndex = 18;
            this.typechoose.Text = "确认选择";
            this.typechoose.UseVisualStyleBackColor = true;
            this.typechoose.Click += new System.EventHandler(this.typechoose_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(815, 395);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(224, 18);
            this.label1.TabIndex = 19;
            this.label1.Text = "数量较多时会加载较长时间";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(522, 596);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(188, 18);
            this.label2.TabIndex = 20;
            this.label2.Text = "使用前建议先保存文件";
            // 
            // straightchange
            // 
            this.straightchange.Location = new System.Drawing.Point(706, 441);
            this.straightchange.Name = "straightchange";
            this.straightchange.Size = new System.Drawing.Size(194, 70);
            this.straightchange.TabIndex = 21;
            this.straightchange.Text = "直接替换为该类型";
            this.straightchange.UseVisualStyleBackColor = true;
            this.straightchange.Click += new System.EventHandler(this.straightchange_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1246, 623);
            this.Controls.Add(this.straightchange);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.typechoose);
            this.Controls.Add(this.resetwork);
            this.Controls.Add(this.checkedtypelist);
            this.Controls.Add(this.typechoooselab);
            this.Controls.Add(this.keywordtxt);
            this.Controls.Add(this.typelist);
            this.Controls.Add(this.floorlist);
            this.Controls.Add(this.fliterchooselab);
            this.Controls.Add(this.keywordcheck);
            this.Controls.Add(this.typecheck);
            this.Controls.Add(this.levelcheck);
            this.Controls.Add(this.filterwork);
            this.Name = "Form1";
            this.Text = " ";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button filterwork;
        private System.Windows.Forms.CheckBox levelcheck;
        private System.Windows.Forms.CheckBox typecheck;
        private System.Windows.Forms.CheckBox keywordcheck;
        private System.Windows.Forms.Label fliterchooselab;
        private System.Windows.Forms.CheckedListBox floorlist;
        private System.Windows.Forms.CheckedListBox typelist;
        private System.Windows.Forms.TextBox keywordtxt;
        private System.Windows.Forms.Label typechoooselab;
        private System.Windows.Forms.CheckedListBox checkedtypelist;
        private System.Windows.Forms.Button resetwork;
        private System.Windows.Forms.Button typechoose;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button straightchange;
    }
}

