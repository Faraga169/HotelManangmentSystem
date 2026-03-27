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
using Microsoft.VisualBasic.ApplicationServices;

namespace HotelManangmentSystem
{
    public partial class RoomsForm : Form
    {
        private HotelDbContext _db;
        private Login _user;
        public RoomsForm(Login user)
        {
            InitializeComponent();
            _db = new HotelDbContext();
            _user = user;
            this.FormClosed += (sender, e) => _db.Dispose();
        }

        private void loadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _db.Rooms.Load();
            dataGridView1.DataSource = _db.Rooms.Local.ToBindingList();
            DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn();
            var roomTypeColumn = new DataGridViewComboBoxColumn();
            if (!dataGridView1.Columns.Contains("IsActive"))
            {
                
                chk.Name = "IsActive";
                chk.HeaderText = "Active";
                chk.DataPropertyName = "IsAvailable";

                dataGridView1.Columns.Add(chk);
            }

            if (!dataGridView1.Columns.Contains("Room Type")) {

                roomTypeColumn.Name = "Room Type";
                roomTypeColumn.HeaderText = "Room Type";
                roomTypeColumn.DataSource = Enum.GetValues(typeof(RoomType));
                roomTypeColumn.DataPropertyName = "RoomType";
                dataGridView1.Columns.Add(roomTypeColumn);
            }
           


            dataGridView1.Columns["Reservations"].Visible = false;
            dataGridView1.Columns["RoomId"].ReadOnly = true;
            dataGridView1.Columns["IsAvailable"].Visible = false;
            dataGridView1.Columns["RoomType"].Visible = false;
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
