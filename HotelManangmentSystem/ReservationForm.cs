using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Dapper;
using HotelManangmentSystem.Context;
using HotelManangmentSystem.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HotelManangmentSystem
{
    public partial class ReservationForm : Form
    {
        private HotelDbContext _db;
        private Login _user;
        DbConnection conn = new SqlConnection("Data Source=.;Initial Catalog=HotelDB;Integrated Security=true;Encrypt=false;");

        public ReservationForm(Login user)
        {
            InitializeComponent();
            _db = new HotelDbContext();
            _user = user;
            this.FormClosed += (sender, e) => _db.Dispose();
           
            dataGridView1.EditingControlShowing += dataGridView1_EditingControlShowing;
            dataGridView1.UserDeletingRow += dataGridView1_UserDeletingRow;
        }

        private void loadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dataGridView1.DataError += (s, args) => { args.Cancel = true; };

            dataGridView1.DataSource = null;
            dataGridView1.Columns.Clear();

          
            var rooms = conn.Query<Room>("SELECT * FROM Rooms").ToList();


            var guests = conn.Query<Guest>(@"
    SELECT 
        GuestId,
        first_name AS FirstName,
        last_name AS LastName,
        birth_day AS BirthDay,
        gender AS Gender,
        phone_number AS PhoneNumber,
        email_address AS EmailAddress,
        NumberGuest,
        StreetAddress,
        AptSuite,
        City,
        State,
        ZipCode
    FROM Guests").ToList();


            var reservations = conn.Query<Reservation>("SELECT * FROM Reservations").ToList();

           
            foreach (var reservation in reservations)
            {
                reservation.Room = rooms.FirstOrDefault(r => r.RoomId == reservation.RoomId);
                reservation.Guest = guests.FirstOrDefault(g => g.GuestId == reservation.GuestId);
            }

          

           
            foreach (var reservation in reservations)
            {
                if (reservation.Room != null)
                    reservation.Room.IsAvailable = false;
            }


            foreach (var room in rooms)
            {
                if (!_db.Rooms.Local.Any(r => r.RoomId == room.RoomId))
                {
                    _db.Rooms.Local.Add(room);
                    _db.Entry(room).State = EntityState.Unchanged;
                }
            }

            foreach (var guest in guests)
            {
                if (!_db.Guests.Local.Any(g => g.GuestId == guest.GuestId))
                {
                    _db.Guests.Local.Add(guest);
                    _db.Entry(guest).State = EntityState.Unchanged; 
                }
            }

            foreach (var reservation in reservations)
            {
                if (!_db.Reservations.Local.Any(r => r.ReservationId == reservation.ReservationId))
                {
                    _db.Reservations.Local.Add(reservation);
                    _db.Entry(reservation).State = EntityState.Unchanged; 
                }
            }
            dataGridView1.DataSource = _db.Reservations.Local.ToBindingList();

            if (dataGridView1.Columns["CheckInStatus"] == null)
            {
                var chk = new DataGridViewCheckBoxColumn
                {
                    Name = "CheckInStatus",
                    HeaderText = "Checked In",
                    DataPropertyName = "CheckIn"
                };
                dataGridView1.Columns.Add(chk);
            }

            if (dataGridView1.Columns["RoomSelection"] == null)
            {
                

                var roomColumn = new DataGridViewComboBoxColumn
                {
                    Name = "RoomSelection",
                    HeaderText = "Room",
                    DataPropertyName = "RoomId",
                    DataSource = rooms,
                    DisplayMember = "RoomNumber",
                    ValueMember = "RoomId"
                };
                dataGridView1.Columns.Add(roomColumn);
            }

            if (dataGridView1.Columns["GuestSelection"] == null)
            {
                var guestColumn = new DataGridViewComboBoxColumn
                {
                    Name = "GuestSelection",
                    HeaderText = "Guest",
                    DataPropertyName = "GuestId",
                    DataSource = guests,
                    DisplayMember = "FirstName",
                    ValueMember = "GuestId"
                };
                dataGridView1.Columns.Add(guestColumn);
            }

            dataGridView1.Columns["ReservationId"].ReadOnly = true;
            dataGridView1.Columns["TotalBill"].ReadOnly = true;
            dataGridView1.Columns["FoodBill"].Visible = false;
            dataGridView1.Columns["Room"].Visible = false;
            dataGridView1.Columns["Guest"].Visible = false;
            dataGridView1.Columns["Payments"].Visible = false;
            dataGridView1.Columns["GuestId"].Visible = false;
            dataGridView1.Columns["RoomId"].Visible = false;
            dataGridView1.Columns["CheckIn"].Visible = false;

            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            dataGridView1.EndEdit();


            //foreach (var entry in _db.ChangeTracker.Entries<Reservation>())
            //{
            //    if (entry.State == EntityState.Added && entry.Entity.ReservationId != 0)
            //    {
            //        entry.State = EntityState.Modified;
            //    }
            //}


            _db.SaveChanges();

            //foreach (var room in _db.Rooms.Local)
            //{
            //    if (_db.Entry(room).State == EntityState.Modified)
            //    {
            //        _db.Entry(room).State = EntityState.Unchanged;
            //    }
            //}

            dataGridView1.Refresh();
            MessageBox.Show("Reservations updated successfully!");
        }

        private void homeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var Home = new FrontEnd(_user);
            Home.Show();
            this.Hide();
        }

      

        private void dataGridView1_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            string columnName = dataGridView1.Columns[e.ColumnIndex].Name;
            var row = dataGridView1.Rows[e.RowIndex];

            
            if (columnName != "ArrivalTime" && columnName != "LeavingTime")
                return;

            if (!DateTime.TryParse(e.FormattedValue.ToString(), out DateTime newDate))
            {
                MessageBox.Show("Invalid date");
                e.Cancel = true;
                return;
            }

            
            DateTime.TryParse(row.Cells["ArrivalTime"].Value?.ToString(), out DateTime arrival);
            DateTime.TryParse(row.Cells["LeavingTime"].Value?.ToString(), out DateTime leaving);

            
            if (columnName == "ArrivalTime")
                arrival = newDate;
            else
                leaving = newDate;

            if (arrival != default && leaving != default && arrival > leaving)
            {
                MessageBox.Show("Arrival must be before Leaving");
                e.Cancel = true;
            }
        }
            
        

       

        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {

         

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            decimal pricePerNight = 0;
            int nights = 1;

            if (int.TryParse(row.Cells["RoomSelection"].Value.ToString(), out int roomId))
            {
                var room = conn.QueryFirstOrDefault<Room>("SELECT * FROM Rooms WHERE RoomId = @id", new { id = roomId });
                if (room != null)
                    pricePerNight = room.PricePerNight;
            }


            if (DateTime.TryParse(row.Cells["ArrivalTime"].Value.ToString(), out DateTime arrival) && DateTime.TryParse(row.Cells["LeavingTime"].Value.ToString(), out DateTime leaving))
            {
                nights = (leaving.Date - arrival.Date).Days;
                if (nights < 1) 
                    nights = 1;
            }

           

            row.Cells["TotalBill"].Value = (pricePerNight * nights) + (nights * 500);
       

           


            string colName = dataGridView1.Columns[e.ColumnIndex].Name;

            if (colName == "CheckInStatus")
            {
                bool isCheckedIn = Convert.ToBoolean(row.Cells["CheckInStatus"].Value);
                if (row.Cells["RoomId"].Value != null &&
                    int.TryParse(row.Cells["RoomId"].Value.ToString(), out int checkRoomId))
                {
                   
                    var room = _db.Rooms.Local.FirstOrDefault(r => r.RoomId == checkRoomId);
                    if (room == null)
                    {
                       
                        room = conn.QueryFirstOrDefault<Room>(
                            "SELECT * FROM Rooms WHERE RoomId = @id", new { id = checkRoomId });
                        if (room != null)
                            _db.Rooms.Local.Add(room);
                    }

                    if (room != null)
                    {
                        room.IsAvailable = !isCheckedIn;
                        //_db.SaveChanges();
                    }
                }

                if (!isCheckedIn)
                {
                    var reservationId = Convert.ToInt32(row.Cells["ReservationId"].Value);
                    var reservation = _db.Reservations.Local
                        .FirstOrDefault(r => r.ReservationId == reservationId);

                    if (reservation != null)
                    {
                        _db.Reservations.Remove(reservation);
                        //_db.SaveChanges();
                    }
                }
            }
        }

        private void dataGridView1_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dataGridView1.CurrentCell.ColumnIndex == dataGridView1.Columns["RoomSelection"].Index)
            {
                if (e.Control is ComboBox combo)
                {
                    var row = dataGridView1.CurrentRow;

                    int.TryParse(row.Cells["RoomId"].Value?.ToString(), out int currentRoomId);

                 
                    var rooms = conn.Query<Room>(@" SELECT * FROM Rooms
                                                  WHERE RoomId NOT IN (SELECT RoomId FROM Reservations) OR RoomId = @id", new { id = currentRoomId }).ToList();

                    combo.DataSource = rooms;
                    combo.DisplayMember = "RoomNumber";
                    combo.ValueMember = "RoomId";

                    if (currentRoomId != 0)
                        combo.SelectedValue = currentRoomId;
                }
            }
        }
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentCell != null && dataGridView1.CurrentCell.ColumnIndex >= 0)
            {
                dataGridView1.RefreshEdit();
            }
        }
        private void dataGridView1_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (int.TryParse(e.Row.Cells["RoomId"].Value.ToString(), out int roomId))
            {
                var room = _db.Rooms.Local.FirstOrDefault(r => r.RoomId == roomId);
                if (room != null)
                {
                    room.IsAvailable = true;
                }
            }
        }

    }
}