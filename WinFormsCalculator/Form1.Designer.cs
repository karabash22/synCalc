namespace WinFormsCalculator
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
            textBox1 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            button10 = new Button();
            button11 = new Button();
            button12 = new Button();
            button13 = new Button();
            button14 = new Button();
            button15 = new Button();
            button16 = new Button();
            button17 = new Button();
            button18 = new Button();
            button19 = new Button();
            button20 = new Button();
            button21 = new Button();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 16F);
            textBox1.Location = new Point(35, 53);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(484, 64);
            textBox1.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(35, 155);
            button1.Name = "button1";
            button1.Size = new Size(96, 84);
            button1.TabIndex = 1;
            button1.Text = "1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += buttonDigitClick;
            // 
            // button2
            // 
            button2.Location = new Point(163, 155);
            button2.Name = "button2";
            button2.Size = new Size(96, 84);
            button2.TabIndex = 2;
            button2.Text = "2";
            button2.UseVisualStyleBackColor = true;
            button2.Click += buttonDigitClick;
            // 
            // button3
            // 
            button3.Location = new Point(291, 155);
            button3.Name = "button3";
            button3.Size = new Size(96, 84);
            button3.TabIndex = 3;
            button3.Text = "3";
            button3.UseVisualStyleBackColor = true;
            button3.Click += buttonDigitClick;
            // 
            // button4
            // 
            button4.Location = new Point(421, 155);
            button4.Name = "button4";
            button4.Size = new Size(96, 84);
            button4.TabIndex = 4;
            button4.Text = "+";
            button4.UseVisualStyleBackColor = true;
            button4.Click += buttonOperationClick;
            // 
            // button5
            // 
            button5.Location = new Point(423, 282);
            button5.Name = "button5";
            button5.Size = new Size(96, 84);
            button5.TabIndex = 8;
            button5.Text = "-";
            button5.UseVisualStyleBackColor = true;
            button5.Click += buttonOperationClick;
            // 
            // button6
            // 
            button6.Location = new Point(291, 282);
            button6.Name = "button6";
            button6.Size = new Size(96, 84);
            button6.TabIndex = 7;
            button6.Text = "6";
            button6.UseVisualStyleBackColor = true;
            button6.Click += buttonDigitClick;
            // 
            // button7
            // 
            button7.Location = new Point(163, 282);
            button7.Name = "button7";
            button7.Size = new Size(96, 84);
            button7.TabIndex = 6;
            button7.Text = "5";
            button7.UseVisualStyleBackColor = true;
            button7.Click += buttonDigitClick;
            // 
            // button8
            // 
            button8.Location = new Point(35, 282);
            button8.Name = "button8";
            button8.Size = new Size(96, 84);
            button8.TabIndex = 5;
            button8.Text = "4";
            button8.UseVisualStyleBackColor = true;
            button8.Click += buttonDigitClick;
            // 
            // button9
            // 
            button9.Location = new Point(423, 404);
            button9.Name = "button9";
            button9.Size = new Size(96, 84);
            button9.TabIndex = 12;
            button9.Text = "/";
            button9.UseVisualStyleBackColor = true;
            button9.Click += buttonOperationClick;
            // 
            // button10
            // 
            button10.Location = new Point(291, 404);
            button10.Name = "button10";
            button10.Size = new Size(96, 84);
            button10.TabIndex = 11;
            button10.Text = "9";
            button10.UseVisualStyleBackColor = true;
            button10.Click += buttonDigitClick;
            // 
            // button11
            // 
            button11.Location = new Point(163, 404);
            button11.Name = "button11";
            button11.Size = new Size(96, 84);
            button11.TabIndex = 10;
            button11.Text = "8";
            button11.UseVisualStyleBackColor = true;
            button11.Click += buttonDigitClick;
            // 
            // button12
            // 
            button12.Location = new Point(35, 404);
            button12.Name = "button12";
            button12.Size = new Size(96, 84);
            button12.TabIndex = 9;
            button12.Text = "7";
            button12.UseVisualStyleBackColor = true;
            button12.Click += buttonDigitClick;
            // 
            // button13
            // 
            button13.Location = new Point(423, 518);
            button13.Name = "button13";
            button13.Size = new Size(96, 84);
            button13.TabIndex = 16;
            button13.Text = "*";
            button13.UseVisualStyleBackColor = true;
            button13.Click += buttonOperationClick;
            // 
            // button14
            // 
            button14.Location = new Point(291, 518);
            button14.Name = "button14";
            button14.Size = new Size(96, 84);
            button14.TabIndex = 15;
            button14.Text = "=";
            button14.UseVisualStyleBackColor = true;
            button14.Click += buttonResultClick;
            // 
            // button15
            // 
            button15.Location = new Point(163, 518);
            button15.Name = "button15";
            button15.Size = new Size(96, 84);
            button15.TabIndex = 14;
            button15.Text = "C";
            button15.UseVisualStyleBackColor = true;
            button15.Click += buttonClearClick;
            // 
            // button16
            // 
            button16.Location = new Point(35, 518);
            button16.Name = "button16";
            button16.Size = new Size(96, 84);
            button16.TabIndex = 13;
            button16.Text = "0";
            button16.UseVisualStyleBackColor = true;
            button16.Click += buttonDigitClick;
            // 
            // button17
            // 
            button17.Location = new Point(35, 639);
            button17.Name = "button17";
            button17.Size = new Size(96, 84);
            button17.TabIndex = 17;
            button17.Text = "M+";
            button17.UseVisualStyleBackColor = true;
            button17.Click += buttonMemoryPlusClick;
            // 
            // button18
            // 
            button18.Location = new Point(163, 639);
            button18.Name = "button18";
            button18.Size = new Size(96, 84);
            button18.TabIndex = 18;
            button18.Text = "M-";
            button18.UseVisualStyleBackColor = true;
            button18.Click += buttonMemoryMinusClick;
            // 
            // button19
            // 
            button19.Location = new Point(291, 639);
            button19.Name = "button19";
            button19.Size = new Size(96, 84);
            button19.TabIndex = 19;
            button19.Text = "MC";
            button19.UseVisualStyleBackColor = true;
            button19.Click += buttonMemoryClearClick;
            // 
            // button20
            // 
            button20.Location = new Point(423, 639);
            button20.Name = "button20";
            button20.Size = new Size(96, 84);
            button20.TabIndex = 20;
            button20.Text = "MR";
            button20.UseVisualStyleBackColor = true;
            button20.Click += buttonMemoryRecallClick;
            // 
            // button21
            // 
            button21.Location = new Point(35, 745);
            button21.Name = "button21";
            button21.Size = new Size(484, 84);
            button21.TabIndex = 21;
            button21.Text = "ChangeTheme";
            button21.UseVisualStyleBackColor = true;
            button21.Click += buttonChangeThemeClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(559, 841);
            Controls.Add(button21);
            Controls.Add(button20);
            Controls.Add(button19);
            Controls.Add(button18);
            Controls.Add(button17);
            Controls.Add(button13);
            Controls.Add(button14);
            Controls.Add(button15);
            Controls.Add(button16);
            Controls.Add(button9);
            Controls.Add(button10);
            Controls.Add(button11);
            Controls.Add(button12);
            Controls.Add(button5);
            Controls.Add(button6);
            Controls.Add(button7);
            Controls.Add(button8);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private Button button10;
        private Button button11;
        private Button button12;
        private Button button13;
        private Button button14;
        private Button button15;
        private Button button16;
        private Button button17;
        private Button button18;
        private Button button19;
        private Button button20;
        private Button button21;
    }
}
