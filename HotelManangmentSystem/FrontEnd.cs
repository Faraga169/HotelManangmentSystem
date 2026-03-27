using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using HotelManangmentSystem.Entities;

namespace HotelManangmentSystem
{
    public partial class FrontEnd : Form
    {
        private Login _user;
        public FrontEnd(Login user)
        {
            InitializeComponent();
            _user = user;
        }

        private void FrontEnd_Load(object sender, EventArgs e)
        {
            Label.Text = $"Welcome {_user.UserName}";
        }

        private void Guestbtn_Click(object sender, EventArgs e)
        {
            var guests = new Guests(_user);
            guests.Show();
            this.Hide();
        }

        private void Roombtn_Click(object sender, EventArgs e)
        {
            var Room = new RoomsForm(_user);
            Room.Show();
            this.Hide();
        }

        private void Reservationbtn_Click(object sender, EventArgs e)
        {
            var Reservation = new ReservationForm(_user);
            Reservation.Show();
            this.Hide();
        }
    }
}
