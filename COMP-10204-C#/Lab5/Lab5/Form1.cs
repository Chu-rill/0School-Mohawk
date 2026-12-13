using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab5
{
    public partial class Form1 : Form
    {
        /// <summary>
        /// I, Churchill Daniel, 000983683 certify that this material is my original work.
        /// No other person's work has been used without due acknowledgement.
        /// December 2nd
        /// This is a graphics application that fills a bucket with colored water that you select
        /// </summary>
        
        private Graphics g;                         
        int fillLevel = 0;
        int maxFill = 138;

        Color brushColour = Color.SkyBlue;
        public Form1()
        {
            InitializeComponent();
            this.Paint += new PaintEventHandler(drawCanvas);
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// The button selects the color of the water in the bucket
        /// and those a refresh of the drawing 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void colorButton_Click(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                brushColour = colorDialog.Color;
                // redraws the graphics
                //https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.control.invalidate?view=windowsdesktop-10.0
                this.Invalidate();
            }
        }

        /// <summary>
        /// Handles drawing the bucket and the stream of water that gets
        /// poured into it
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void drawCanvas(object sender, PaintEventArgs e)
        {
            g = e.Graphics;
            SolidBrush brush = new SolidBrush(brushColour);
            Pen pen = new Pen(Color.White);

            int liquidTop = 353 - fillLevel;

            if (timer1.Enabled)
            {
                g.FillRectangle(brush, 96, 205, 8, liquidTop - 205);   // falling water
            }

            g.FillRectangle(brush, 72, liquidTop, 156, fillLevel); // water in the bucket


            //Draw the bucket made up of lines
            // https://learn.microsoft.com/en-us/dotnet/api/system.drawing.graphics.fillrectangle?view=windowsdesktop-11.0
            g.DrawLine(pen, 70, 215, 70, 355);        // left side
            g.DrawLine(pen, 230, 215, 230, 355);      // right side
            g.DrawLine(pen, 70, 355, 230, 355);       // bottom
        }

        /// <summary>
        /// The track bar controller that handles when and the speed of ther water getting poured into the bucket
        /// if the trackbar is at 0 nothing gets poured.
        /// it also refreshes when you change it
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            if(trackBar1.Value == 0)
            {
                timer1.Stop();
            }
            else
            {
                timer1.Interval = 110 - trackBar1.Value * 10;
                timer1.Start();
            }
            this.Invalidate();
        }

        /// <summary>
        /// The timer tracking how much time as passed while pouring it also gets a refresh
        /// and if the bucket is full the timer will stop
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void timer1_Tick(object sender, EventArgs e)
        {
            fillLevel = fillLevel + 1;

            if(fillLevel >= maxFill)
            {
                fillLevel = maxFill;
                timer1.Stop();
                trackBar1.Value = 0;
            }

            this.Invalidate();
        }
    }
}
