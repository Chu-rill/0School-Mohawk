using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab5b
{
    /// <summary>
    /// I, Churchill Daniel, 000983683 certify that this material is my original work.
    /// No other person's work has been used without due acknowledgement.
    /// November 30th
    /// This application gets data from a DB for the show doctor who and fills out a combo and listbox with the data gotten back
    /// it makes use of SQL commands and LINQ
    /// </summary>
    public partial class Form1 : Form
    {
        public SqlConnection Connection { get; }
        string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=COMP10204_Lab5;Integrated Security=True";
        List<Doctor> doctors = new List<Doctor>();
        List<Companion> companions = new List<Companion>();
        List<Episode> episodes = new List<Episode>();
        /// <summary>
        /// When i load the application i'll create a connection string to the DB
        /// use SQL commands to select all the data and pass the data into a list using while loops,
        /// and then closing the reader
        /// </summary>
        public Form1()
        {
            InitializeComponent();
            try
            {
                Connection = new SqlConnection(connectionString);
                Connection.Open();
                
                //query to get data fomr the Doctor Table
                SqlCommand doctorGetCommand = new SqlCommand("SELECT * FROM DOCTOR", Connection);
                // Create new SqlDataReader object and read data from the command.
                SqlDataReader doctorReader = doctorGetCommand.ExecuteReader();
                while (doctorReader.Read())
                {
                    int doctorId = (int)doctorReader["DOCTORID"];
                    string actor = doctorReader["ACTOR"].ToString();
                    int series = (int)doctorReader["SERIES"];
                    int age = (int)doctorReader["AGE"];
                    string debut = doctorReader["DEBUT"].ToString();
                    byte[] picture = (byte[])doctorReader["PICTURE"];

                    doctors.Add(new Doctor(doctorId, actor, series, age, debut, picture));
                }
                doctorReader.Close();

                //query to get data fomr the Companion Table
                SqlCommand companionGetCommand = new SqlCommand("SELECT * FROM COMPANION", Connection);
                SqlDataReader companionReader = companionGetCommand.ExecuteReader();
                while (companionReader.Read())
                {
                    string name = companionReader["NAME"].ToString();
                    string actor = companionReader["ACTOR"].ToString();
                    int doctorId = (int)companionReader["DOCTORID"];
                    string storyId = companionReader["STORYID"].ToString();

                    companions.Add(new Companion(name, actor, doctorId, storyId));
                }
                companionReader.Close();


                //query to get data fomr the Episode Table
                SqlCommand episodeGetCommand = new SqlCommand("SELECT * FROM EPISODE", Connection);
                SqlDataReader episodeReader = episodeGetCommand.ExecuteReader();
                while (episodeReader.Read())
                {
                    string storyId = episodeReader["STORYID"].ToString();
                    int season = (int)episodeReader["SEASON"];
                    int seasonYear = (int)episodeReader["SEASONYEAR"];
                    string title = episodeReader["TITLE"].ToString();

                    episodes.Add(new Episode(storyId, season, seasonYear, title));

                }
                episodeReader.Close();

                statusLabel.Text = "Connected to Database Successfully";
                statusLabel.ForeColor = Color.Green;

                foreach(Doctor doctor in doctors)
                {
                    doctorComboBox.Items.Add(doctor.DoctorId);
                }

                if(doctorComboBox.Items.Count > 0)
                {
                    doctorComboBox.SelectedIndex = 0;
                }

            }
            catch (Exception ex)
            {
                statusLabel.Text = "Database Connection failed - check Connection String : " +
                ex.Message;
                statusLabel.ForeColor = Color.Red;
            }
        }
        /// <summary>
        /// Closes the application
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        /// <summary>
        /// it takes the index fomr the combobox to select the doctor from the list
        /// and uses his data to fill the image and the text boxes,
        /// it then uses a linq to get the information about the doctors companions
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void doctorComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            Doctor doctor = doctors[doctorComboBox.SelectedIndex];

            playedTextBox.Text = doctor.Actor;
            seriesTextBox.Text = doctor.Series.ToString();
            ageTextBox.Text = doctor.Age.ToString();
            MemoryStream stream = new MemoryStream(doctor.Picture);
            Image image = Image.FromStream(stream);
            doctorPictureBox.Image = image;

            

            try
            {
                SqlCommand command1 = new SqlCommand("SELECT TITLE, SEASONYEAR FROM EPISODE WHERE STORYID = @storyId", Connection);
                command1.Parameters.AddWithValue("@storyId", doctor.Debut);
                using(SqlDataReader reader1 = command1.ExecuteReader())
                {
                    if (reader1.Read())
                    {
                        titleTextBox.Text = reader1["TITLE"].ToString();
                        yearTextBox.Text = reader1["SEASONYEAR"].ToString();
                    }
                }


                //linq to get the companion in episodes
                var doctorCompanions = from c in companions
                                       join ep in episodes on c.StoryId equals ep.StoryId
                                       where c.DoctorId == doctor.DoctorId
                                       select new { c.Name, c.Actor, ep.Title, ep.SeasonYear };
                
                companionListBox.Items.Clear();
                foreach (var item in doctorCompanions)
                {
                    companionListBox.Items.Add($"{item.Name} ({item.Actor})");
                    companionListBox.Items.Add($"{item.Title} ({item.SeasonYear})");
                    companionListBox.Items.Add("");
                }



            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }
    }
}
