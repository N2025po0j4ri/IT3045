namespace POOJARNA_Asychronous_Programming_Application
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
            listBox1 = new ListBox();
            listBox2 = new ListBox();
            label1 = new Label();
            textBox1 = new TextBox();
            browse_btn = new Button();
            browse_btn2 = new Button();
            textBox2 = new TextBox();
            label2 = new Label();
            submit_btn = new Button();
            exit_btn = new Button();
            openFileDialog1 = new OpenFileDialog();
            openFileDialog2 = new OpenFileDialog();
            SuspendLayout();
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 20;
            listBox1.Location = new Point(62, 121);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(318, 284);
            listBox1.TabIndex = 0;
            // 
            // listBox2
            // 
            listBox2.FormattingEnabled = true;
            listBox2.ItemHeight = 20;
            listBox2.Location = new Point(404, 121);
            listBox2.Name = "listBox2";
            listBox2.Size = new Size(358, 284);
            listBox2.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(62, 43);
            label1.Name = "label1";
            label1.Size = new Size(55, 20);
            label1.TabIndex = 2;
            label1.Text = "Book 1";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(116, 41);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(191, 27);
            textBox1.TabIndex = 3;
            // 
            // browse_btn
            // 
            browse_btn.Location = new Point(313, 40);
            browse_btn.Name = "browse_btn";
            browse_btn.Size = new Size(67, 29);
            browse_btn.TabIndex = 4;
            browse_btn.Text = "Browse";
            browse_btn.UseVisualStyleBackColor = true;
            browse_btn.Click += browse_btn_Click;
            // 
            // browse_btn2
            // 
            browse_btn2.Location = new Point(696, 38);
            browse_btn2.Name = "browse_btn2";
            browse_btn2.Size = new Size(66, 29);
            browse_btn2.TabIndex = 5;
            browse_btn2.Text = "Browse";
            browse_btn2.UseVisualStyleBackColor = true;
            browse_btn2.Click += browse_btn2_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(465, 40);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(225, 27);
            textBox2.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(404, 48);
            label2.Name = "label2";
            label2.Size = new Size(55, 20);
            label2.TabIndex = 7;
            label2.Text = "Book 2";
            // 
            // submit_btn
            // 
            submit_btn.Location = new Point(313, 75);
            submit_btn.Name = "submit_btn";
            submit_btn.Size = new Size(67, 29);
            submit_btn.TabIndex = 8;
            submit_btn.Text = "Submit";
            submit_btn.UseVisualStyleBackColor = true;
            submit_btn.Click += submit_btn_Click;
            // 
            // exit_btn
            // 
            exit_btn.Location = new Point(404, 73);
            exit_btn.Name = "exit_btn";
            exit_btn.Size = new Size(55, 29);
            exit_btn.TabIndex = 9;
            exit_btn.Text = "Exit";
            exit_btn.UseVisualStyleBackColor = true;
            exit_btn.Click += exit_btn_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // openFileDialog2
            // 
            openFileDialog2.FileName = "openFileDialog2";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(exit_btn);
            Controls.Add(submit_btn);
            Controls.Add(label2);
            Controls.Add(textBox2);
            Controls.Add(browse_btn2);
            Controls.Add(browse_btn);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Controls.Add(listBox2);
            Controls.Add(listBox1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBox1;
        private ListBox listBox2;
        private Label label1;
        private TextBox textBox1;
        private Button browse_btn;
        private Button browse_btn2;
        private TextBox textBox2;
        private Label label2;
        private Button submit_btn;
        private Button exit_btn;
        private OpenFileDialog openFileDialog1;
        private OpenFileDialog openFileDialog2;
    }
}
