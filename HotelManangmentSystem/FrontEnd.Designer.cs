namespace HotelManangmentSystem
{
    partial class FrontEnd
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
            Label = new Label();
            Guestbtn = new Button();
            Roombtn = new Button();
            Reservationbtn = new Button();
            Logoutbtn = new Button();
            SuspendLayout();
            // 
            // Label
            // 
            Label.AutoSize = true;
            Label.Location = new Point(299, 46);
            Label.Name = "Label";
            Label.Size = new Size(0, 20);
            Label.TabIndex = 0;
            // 
            // Guestbtn
            // 
            Guestbtn.Location = new Point(135, 104);
            Guestbtn.Name = "Guestbtn";
            Guestbtn.Size = new Size(94, 29);
            Guestbtn.TabIndex = 1;
            Guestbtn.Text = "Guests";
            Guestbtn.UseVisualStyleBackColor = true;
            Guestbtn.Click += Guestbtn_Click;
            // 
            // Roombtn
            // 
            Roombtn.Location = new Point(317, 104);
            Roombtn.Name = "Roombtn";
            Roombtn.Size = new Size(94, 29);
            Roombtn.TabIndex = 2;
            Roombtn.Text = "Room";
            Roombtn.UseVisualStyleBackColor = true;
            Roombtn.Click += Roombtn_Click;
            // 
            // Reservationbtn
            // 
            Reservationbtn.Location = new Point(531, 104);
            Reservationbtn.Name = "Reservationbtn";
            Reservationbtn.Size = new Size(94, 29);
            Reservationbtn.TabIndex = 3;
            Reservationbtn.Text = "Reservation";
            Reservationbtn.UseVisualStyleBackColor = true;
            Reservationbtn.Click += Reservationbtn_Click;
            // 
            // Logoutbtn
            // 
            Logoutbtn.Location = new Point(317, 215);
            Logoutbtn.Name = "Logoutbtn";
            Logoutbtn.Size = new Size(94, 29);
            Logoutbtn.TabIndex = 7;
            Logoutbtn.Text = "LogOut";
            Logoutbtn.UseVisualStyleBackColor = true;
            // 
            // FrontEnd
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Logoutbtn);
            Controls.Add(Reservationbtn);
            Controls.Add(Roombtn);
            Controls.Add(Guestbtn);
            Controls.Add(Label);
            Name = "FrontEnd";
            Text = "FrontEnd";
            Load += FrontEnd_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Label;
        private Button Guestbtn;
        private Button Roombtn;
        private Button Reservationbtn;
        private Button button6;
        private Button Logoutbtn;
    }
}