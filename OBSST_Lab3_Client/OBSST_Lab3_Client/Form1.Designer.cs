namespace OBSST_Lab3_Client
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBoxMassage = new TextBox();
            buttonSend = new Button();
            listBoxLog = new ListBox();
            labelStatus = new Label();
            SuspendLayout();
            // 
            // textBoxMassage
            // 
            textBoxMassage.Location = new Point(12, 415);
            textBoxMassage.Name = "textBoxMassage";
            textBoxMassage.Size = new Size(445, 23);
            textBoxMassage.TabIndex = 0;
            // 
            // buttonSend
            // 
            buttonSend.Enabled = false;
            buttonSend.Location = new Point(477, 373);
            buttonSend.Name = "buttonSend";
            buttonSend.Size = new Size(255, 65);
            buttonSend.TabIndex = 1;
            buttonSend.Text = "button1";
            buttonSend.UseVisualStyleBackColor = true;
            buttonSend.Click += buttonSend_Click;
            // 
            // listBoxLog
            // 
            listBoxLog.FormattingEnabled = true;
            listBoxLog.Location = new Point(12, 12);
            listBoxLog.Name = "listBoxLog";
            listBoxLog.Size = new Size(445, 394);
            listBoxLog.TabIndex = 2;
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Location = new Point(477, 326);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(38, 15);
            labelStatus.TabIndex = 3;
            labelStatus.Text = "label1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelStatus);
            Controls.Add(listBoxLog);
            Controls.Add(buttonSend);
            Controls.Add(textBoxMassage);
            Name = "Form1";
            Text = "Form1";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxMassage;
        private Button buttonSend;
        private ListBox listBoxLog;
        private Label labelStatus;
    }
}
