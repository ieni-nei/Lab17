namespace Lab17
{
    partial class ChatClient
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
            txtName = new TextBox();
            txtMessage = new TextBox();
            txtHost = new TextBox();
            txtPort = new TextBox();
            btnConnect = new Button();
            btnSend = new Button();
            btnDisconnect = new Button();
            rtbChat = new RichTextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Location = new Point(86, 159);
            txtName.Name = "txtName";
            txtName.Size = new Size(249, 23);
            txtName.TabIndex = 0;
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(86, 196);
            txtMessage.Multiline = true;
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(249, 114);
            txtMessage.TabIndex = 1;
            // 
            // txtHost
            // 
            txtHost.Location = new Point(86, 35);
            txtHost.Name = "txtHost";
            txtHost.Size = new Size(249, 23);
            txtHost.TabIndex = 2;
            // 
            // txtPort
            // 
            txtPort.Location = new Point(86, 78);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(249, 23);
            txtPort.TabIndex = 3;
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(376, 25);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(75, 40);
            btnConnect.TabIndex = 4;
            btnConnect.Text = "Connect";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click;
            // 
            // btnSend
            // 
            btnSend.Location = new Point(86, 331);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(75, 34);
            btnSend.TabIndex = 5;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // btnDisconnect
            // 
            btnDisconnect.Location = new Point(376, 71);
            btnDisconnect.Name = "btnDisconnect";
            btnDisconnect.Size = new Size(75, 36);
            btnDisconnect.TabIndex = 6;
            btnDisconnect.Text = "Disconnect";
            btnDisconnect.UseVisualStyleBackColor = true;
            btnDisconnect.Click += btnDisconnect_Click;
            // 
            // rtbChat
            // 
            rtbChat.Location = new Point(421, 159);
            rtbChat.Name = "rtbChat";
            rtbChat.Size = new Size(242, 206);
            rtbChat.TabIndex = 7;
            rtbChat.Text = "";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(35, 162);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 8;
            label1.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(21, 199);
            label2.Name = "label2";
            label2.Size = new Size(53, 15);
            label2.TabIndex = 9;
            label2.Text = "Message";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(35, 38);
            label3.Name = "label3";
            label3.Size = new Size(32, 15);
            label3.TabIndex = 10;
            label3.Text = "Host";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(35, 81);
            label4.Name = "label4";
            label4.Size = new Size(29, 15);
            label4.TabIndex = 11;
            label4.Text = "Port";
            // 
            // ChatClient
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(rtbChat);
            Controls.Add(btnDisconnect);
            Controls.Add(btnSend);
            Controls.Add(btnConnect);
            Controls.Add(txtPort);
            Controls.Add(txtHost);
            Controls.Add(txtMessage);
            Controls.Add(txtName);
            Name = "ChatClient";
            Text = "ChatClient";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtName;
        private TextBox txtMessage;
        private TextBox txtHost;
        private TextBox txtPort;
        private Button btnConnect;
        private Button btnSend;
        private Button btnDisconnect;
        private RichTextBox rtbChat;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}