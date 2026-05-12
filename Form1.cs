using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Xml.Serialization;


namespace lab9
{
    public partial class Form1 : Form
    {
        private Notes notes;
        public Form1()
        {
            InitializeComponent();
            notes = new Notes();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var allNotes = notes.GetAllNotes();

            foreach (Note note in allNotes)
            {
                MessageBox.Show($"ID: {note.Id}, Title: {note.Title}, Content: {note.Content}");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void tbNote_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
