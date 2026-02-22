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

namespace Incident
{
    public partial class Form1 : Form
    {
        string[] categories = { "Theft", "GBV", "Cyber Incident", "Bullying", "Harassment", "Suspicious Activity" };
        List<string> incidentList = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            lstIncidents.Items.Clear();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbCategory.Items.AddRange(categories);



            string fileName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Dingiswayo,N-202330481.txt");
            if (File.Exists(fileName))
            {
                incidentList = File.ReadAllLines(fileName).ToList();
                lstIncidents.Items.AddRange(incidentList.ToArray());
            }

            UpdateCount();
        }

        private void RefreshListBox()
        {
            lstIncidents.Items.Clear();
            lstIncidents.Items.AddRange(incidentList.ToArray());
            UpdateCount();
        }   

            private void UpdateCount()
        {
            lblCount.Text = "Total: " + incidentList.Count;
        }


        

         

               




        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            {
                if (cmbCategory.SelectedIndex != -1 && !string.IsNullOrWhiteSpace(txtDescription.Text))
                {
                    string newIncident = cmbCategory.SelectedItem.ToString() + " - " + txtDescription.Text;
                    incidentList.Add(newIncident);
                    RefreshListBox();
                    txtDescription.Clear();


                }
            } }



        private void btnRemove_Click(object sender, EventArgs e)
        {
            {
                if (lstIncidents.SelectedIndex != -1)
                {
                    int index = lstIncidents.SelectedIndex;
                    incidentList.RemoveAt(index);
                    RefreshListBox();
                    lstIncidents.Items.Clear();


                }
            } }



        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.ToLower();
            var results = incidentList
                .Where(i => i.ToLower().Contains(keyword))
                .ToList();

            lstIncidents.Items.Clear();
            lstIncidents.Items.AddRange(results.ToArray());
            lblCount.Text = "Search Results: " + results.Count;

        }



        private void btnReset_Click(object sender, EventArgs e)
        {
            RefreshListBox();
            txtSearch.Clear();

        }
    }
    }

