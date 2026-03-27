using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using HotelManangmentSystem.Context;
using HotelManangmentSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelManangmentSystem
{
    public partial class Guests : Form
    {
        private HotelDbContext _db;
        private Login _user;
        public Guests(Login user)
        {
            InitializeComponent();
            _db = new HotelDbContext();
            _user=user;
            this.FormClosed += (sender, e) => _db.Dispose();
        }



        private void loadToolStripMenuItem_Click(object sender, EventArgs e)
        {


            _db.Guests.Load();
            dataGridView1.DataSource = _db.Guests.Local.ToBindingList();

            dataGridView1.Columns["Reservations"].Visible = false;
            dataGridView1.Columns["GuestId"].ReadOnly = true;

        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dataGridView1.EndEdit();
            _db.SaveChanges();
            MessageBox.Show("Saved successfully!");
        }

        private void homeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var Home = new FrontEnd(_user);
            Home.Show();
            this.Hide();

        }
    }
}
