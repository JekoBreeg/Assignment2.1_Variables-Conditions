namespace FantasyCharacterCreator
{
    partial class FantasyCharacterCreator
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
            this.btnCreate = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lblCharacterName = new System.Windows.Forms.Label();
            this.lblCharacterAge = new System.Windows.Forms.Label();
            this.grpCharacterInfo = new System.Windows.Forms.GroupBox();
            this.cmbClass = new System.Windows.Forms.ComboBox();
            this.lblOutput = new System.Windows.Forms.Label();
            this.txtCharacterName = new System.Windows.Forms.TextBox();
            this.txtCharacterAge = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.grpCharacterInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnCreate
            // 
            this.btnCreate.BackColor = System.Drawing.SystemColors.Info;
            this.btnCreate.Location = new System.Drawing.Point(27, 145);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(75, 23);
            this.btnCreate.TabIndex = 0;
            this.btnCreate.Text = "Create";
            this.btnCreate.UseVisualStyleBackColor = false;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.SystemColors.Info;
            this.btnReset.Location = new System.Drawing.Point(140, 145);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(75, 23);
            this.btnReset.TabIndex = 1;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // lblCharacterName
            // 
            this.lblCharacterName.AutoSize = true;
            this.lblCharacterName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblCharacterName.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblCharacterName.Location = new System.Drawing.Point(6, 18);
            this.lblCharacterName.Name = "lblCharacterName";
            this.lblCharacterName.Size = new System.Drawing.Size(70, 25);
            this.lblCharacterName.TabIndex = 2;
            this.lblCharacterName.Text = "Name:";
            // 
            // lblCharacterAge
            // 
            this.lblCharacterAge.AutoSize = true;
            this.lblCharacterAge.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblCharacterAge.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblCharacterAge.Location = new System.Drawing.Point(22, 59);
            this.lblCharacterAge.Name = "lblCharacterAge";
            this.lblCharacterAge.Size = new System.Drawing.Size(54, 25);
            this.lblCharacterAge.TabIndex = 3;
            this.lblCharacterAge.Text = "Age:";
            // 
            // grpCharacterInfo
            // 
            this.grpCharacterInfo.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.grpCharacterInfo.Controls.Add(this.lblOutput);
            this.grpCharacterInfo.Controls.Add(this.label1);
            this.grpCharacterInfo.Controls.Add(this.txtCharacterAge);
            this.grpCharacterInfo.Controls.Add(this.btnReset);
            this.grpCharacterInfo.Controls.Add(this.cmbClass);
            this.grpCharacterInfo.Controls.Add(this.btnCreate);
            this.grpCharacterInfo.Controls.Add(this.lblCharacterName);
            this.grpCharacterInfo.Controls.Add(this.txtCharacterName);
            this.grpCharacterInfo.Controls.Add(this.lblCharacterAge);
            this.grpCharacterInfo.Location = new System.Drawing.Point(207, 41);
            this.grpCharacterInfo.Name = "grpCharacterInfo";
            this.grpCharacterInfo.Size = new System.Drawing.Size(307, 359);
            this.grpCharacterInfo.TabIndex = 4;
            this.grpCharacterInfo.TabStop = false;
            this.grpCharacterInfo.Text = "Character Info";
            this.grpCharacterInfo.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // cmbClass
            // 
            this.cmbClass.FormattingEnabled = true;
            this.cmbClass.Items.AddRange(new object[] {
            "Warrior",
            "Mage",
            "Cleric",
            "Rogue",
            "Ranger"});
            this.cmbClass.Location = new System.Drawing.Point(94, 101);
            this.cmbClass.Name = "cmbClass";
            this.cmbClass.Size = new System.Drawing.Size(121, 24);
            this.cmbClass.TabIndex = 5;
            // 
            // lblOutput
            // 
            this.lblOutput.BackColor = System.Drawing.SystemColors.HighlightText;
            this.lblOutput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblOutput.Location = new System.Drawing.Point(11, 188);
            this.lblOutput.Name = "lblOutput";
            this.lblOutput.Size = new System.Drawing.Size(215, 122);
            this.lblOutput.TabIndex = 6;
            // 
            // txtCharacterName
            // 
            this.txtCharacterName.Location = new System.Drawing.Point(94, 18);
            this.txtCharacterName.Name = "txtCharacterName";
            this.txtCharacterName.Size = new System.Drawing.Size(100, 22);
            this.txtCharacterName.TabIndex = 7;
            // 
            // txtCharacterAge
            // 
            this.txtCharacterAge.Location = new System.Drawing.Point(94, 59);
            this.txtCharacterAge.Name = "txtCharacterAge";
            this.txtCharacterAge.Size = new System.Drawing.Size(100, 22);
            this.txtCharacterAge.TabIndex = 8;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(8, 101);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 25);
            this.label1.TabIndex = 7;
            this.label1.Text = "Class:";
            // 
            // FantasyCharacterCreator
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.grpCharacterInfo);
            this.Name = "FantasyCharacterCreator";
            this.Text = "FantasyCharacterCreator";
            this.grpCharacterInfo.ResumeLayout(false);
            this.grpCharacterInfo.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblCharacterName;
        private System.Windows.Forms.Label lblCharacterAge;
        private System.Windows.Forms.GroupBox grpCharacterInfo;
        private System.Windows.Forms.ComboBox cmbClass;
        private System.Windows.Forms.Label lblOutput;
        private System.Windows.Forms.TextBox txtCharacterName;
        private System.Windows.Forms.TextBox txtCharacterAge;
        private System.Windows.Forms.Label label1;
    }
}

