using Azure;
using HotelManangmentSystem.Context;
using HotelManangmentSystem.Entities;
namespace HotelManangmentSystem
{
    public partial class LoginForm : Form
    {
        private HotelDbContext hotelDbContext;
        public LoginForm()
        {
            InitializeComponent();
            hotelDbContext = new HotelDbContext();
        }


        private void Form1_Load(object sender, EventArgs e)
        {
          
            this.FormClosed+=(sender, e) => hotelDbContext.Dispose();
        }

        private void button1_Click(object sender, EventArgs e)
        {
              var user = hotelDbContext.Login.FirstOrDefault(u=>
                    
                    u.UserName==UserNameInput.Text &&
                    u.Password==PasswordInput.Text
                    
                    );

                if (user != null)
                {

                    switch (user.Role)
                    {

                        case Entities.Role.Guest:
                            //var guestForm = new GuestForm();
                            //guestForm.Show();
                            //this.Hide();
                            break;

                        case Entities.Role.Receptionist:

                            var front = new FrontEnd(user);
                            front.Show();
                            this.Hide();
                            break;

                    }
                }
                else {

                    MessageBox.Show("Invalid UserName or Password");
                }
            
            }
        }
    }

