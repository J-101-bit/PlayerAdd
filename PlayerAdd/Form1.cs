using System.Configuration;
using System.Data.Common;

namespace PlayerAdd
{
    public partial class AddPlayer : Form
    {
        FileStream AddPlayerFile;
        StreamWriter sw;
        StreamReader sr;
        int player_id = 1;
        int fixedlen = 40;

        FileStream TeamFile;
        StreamReader TR;



        public AddPlayer()
        {
            InitializeComponent();
        }

        private void Add_Click(object sender, EventArgs e)
        {
            
            
            string teamFile = @"C:\\Users\\pc\\Desktop\\Teams.txt";
            player_id = 1;



            TeamFile = new FileStream(teamFile, FileMode.Open, FileAccess.Read);
            TR = new StreamReader(TeamFile);
            TeamFile.Seek(0, SeekOrigin.Begin);
            string? readTeam = TR.ReadLine();
            string[] field;
            string teamNum;
            bool flag = true;
           
            while (readTeam != null)
            {
                field = readTeam.Split('|');
                readTeam = TR.ReadLine();
                teamNum = field[0];
                
                if (teamNum == TeamIDbox.Text)
                {
                   
                    flag = true;
                    break; 
                   
                } else
                {
                   
                    flag = false;
                }
  
            }

            if (flag == false)
            {
                MessageBox.Show("This team ID doesn't exist.");
                return;
            }

            TR.Close();
            TeamFile.Close();

            string addFile = @"C:\\Users\\pc\\Desktop\\Player.txt";

            AddPlayerFile = new FileStream(addFile, FileMode.Open, FileAccess.Read);
            sr = new StreamReader(AddPlayerFile);
            string? read = sr.ReadLine();


            
            while (read != null)
            {
                read = sr.ReadLine();
                
               
                player_id++;
            }
            
            sr.Close();

            string record = Convert.ToString(player_id) + "|" + Fnamebox.Text + "|" + Passwordbox.Text + "|" + TeamIDbox.Text;
            int recordlen = record.Length;

            while (recordlen > fixedlen)
            {

                if (recordlen > fixedlen)
                {
                    int dif = recordlen - fixedlen;
                    MessageBox.Show("Record is too long, please remove " + dif + " charachters.");

                }
                return;

                
            }

            if(Fnamebox.TextLength == 0)
            {
                MessageBox.Show("First Name is empty, Please add a Name.");
                return;
                
            } else if (TeamIDbox.TextLength == 0)
            {
                MessageBox.Show("Team ID is empty, Please add an ID.");
                return;

            } else if (Passwordbox.TextLength == 0)
            {
                MessageBox.Show("Password is empty, Please add a Password.");
                return;
            }

            string s;
            s = record;
            while(s.Length < fixedlen)
            {
                s += "-";
            }


            
            AddPlayerFile = new FileStream(addFile, FileMode.Append, FileAccess.Write);
            sw = new StreamWriter(AddPlayerFile);
            sw.WriteLine( s);
            sw.Flush();
            sw.Close();

            MessageBox.Show("Player " + Fnamebox.Text + " " + "with ID " + player_id + " " + "Has been added.");
            Fnamebox.Text = null;
            Snamebox.Text = null;
            Passwordbox.Text = null;
            TeamIDbox.Text = null;
            
        }

        private void Fnamebox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TeamIDbox.Focus();
            }
        }

        private void TeamIDbox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Passwordbox.Focus();
            }
        }
    }
}
