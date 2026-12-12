using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab4b
{
    /// <summary>
    /// I, Churchill Daniel, 000983683 certify that this material is my original work.
    /// No other person's work has been used without due acknowledgement.
    /// </summary>
    public partial class Form1 : Form
    {
        // variables used in the code base
        string fileName = "";
        string text = "";
        Stack<string> tags = new Stack<string>();
        string message = "";
        string spaces = "";

        // array of self/non closing tags
        string[] nonClosingTags = { "img", "hr", "br", "meta", "link", "input" };
        public Form1()
        {
            InitializeComponent();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        /// <summary>
        /// Opens the file dialog and and filters for only html files
        /// </summary>
        /// <param name="sender"> the load strip menu</param>
        /// <param name="e">Event data</param>
        private void loadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog fileDialog = new OpenFileDialog();
            fileDialog.Filter = "HTML Source Files | *.html";

            if (fileDialog.ShowDialog() == DialogResult.OK)
            {
                fileName = fileDialog.FileName;
                label1.Text = "Loaded: " + Path.GetFileName(fileName);
                listBox1.Items.Clear();

            }
        }
        /// <summary>
        /// Exits the application
        /// </summary>
        /// <param name="sender">the tool strip for the exit option</param>
        /// <param name="e">Event data</param>
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>
        /// This method calls the CheckTags method and updates the text in the label
        /// if it's balanced or not
        /// </summary>
        /// <param name="sender">The tool strip to perform the file check </param>
        /// <param name="e">Event data</param>
        private void checkTagsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (fileName == "")
            {
                MessageBox.Show("Please load a file first.");
                return;
            }



            bool balanced = CheckTags();

            if (balanced)
            {
                label1.Text = Path.GetFileName(fileName) + " has balanced tags";
            }
            else
            {
                label1.Text = Path.GetFileName(fileName) + " does not have balanced tags";
            }
        }

        /// <summary>
        /// Reads the html file and goes through every line to see the number of closing and open tags
        /// adds the opening to a stack and removes it from the task if it finds the corresponding closing tag
        /// and also writes the self closing tags
        /// </summary>
        /// <returns>a boolean if it's balanced or not</returns>
        private bool CheckTags()
        {
            tags.Clear();
            int indent = 0;
            listBox1.Items.Clear();

            StreamReader reader = new StreamReader(fileName);
            text = reader.ReadToEnd();
            reader.Close();

            int start = text.IndexOf('<');

            while (start != -1)
            {
                int end = text.IndexOf('>', start);
                if (end == -1)
                {
                    break;
                }

                // everything between < and >
                string tag = text.Substring(start + 1, end - start - 1).Trim();

                // skip <!DOCTYPE> and <!-- comments -->
                if (!tag.StartsWith("!"))
                {
                    bool isClosing = tag.StartsWith("/");

                    string name = tag.Replace("/", "").Trim();

                    int space = name.IndexOf(' ');
                    if (space != -1)
                    {
                        name = name.Substring(0, space);
                    }

                    name = name.ToLower();

                    if (nonClosingTags.Contains(name))
                    {
                        spaces = new string(' ', indent * 2);
                        message = "Found non-container tag: <" + name + ">";
                    }

                    else if (!isClosing)
                    {
                        spaces = new string(' ', indent * 2);
                        message = "Found opening tag: <" + name + ">";
                        tags.Push(name);
                        indent++;
                    }
                    else
                    {
                        if (tags.Count == 0 || tags.Peek() != name)
                        {
                            return false;
                        }

                        tags.Pop();
                        indent--;
                        spaces = new string(' ', indent * 2);
                        message = "Found closing tag: </" + name + ">";
                        
                    }

                    listBox1.Items.Add(spaces + message + "\r\n");
                }

                start = text.IndexOf('<', end);
            }
            if (tags.Count == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
   
    }
}
