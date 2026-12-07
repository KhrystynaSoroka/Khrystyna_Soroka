using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text.Json;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lb14
{
    public partial class Form1 : Form
    {

        private List<MusicComposition> playlist = new List<MusicComposition>();
        private string filePath = "playlisto.dat";
        public Form1()
        {
            InitializeComponent();
        }
        private void UpdateDisplay(IEnumerable<MusicComposition> list)
        {
            listBoxMusic.Items.Clear();
            foreach (var item in list)
            {
                listBoxMusic.Items.Add(item.ToString());
            }
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txtArtist_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            
                var song = new MusicComposition(txtTitle.Text,txtArtist.Text, txtAlbum.Text,txtGenre.Text, txtDuration.Text);
                playlist.Add(song);
                UpdateDisplay(playlist);
            
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            playlist.Sort();
            UpdateDisplay(playlist);
        }

        

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                BinaryFormatter formatter = new BinaryFormatter();
                using (FileStream fs = new FileStream(filePath, FileMode.Create))
                {
                    formatter.Serialize(fs, playlist);
                }
                MessageBox.Show("Дані збережено у файл!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка збереження: {ex.Message}");
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    BinaryFormatter formatter = new BinaryFormatter();
                    using (FileStream fs = new FileStream(filePath, FileMode.Open))
                    {
                        playlist = (List<MusicComposition>)formatter.Deserialize(fs);
                    }
                    UpdateDisplay(playlist);
                    MessageBox.Show("Дані завантажено!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка завантаження: {ex.Message}");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string jsonString = JsonSerializer.Serialize(playlist);

                string jsonFilePath = "playlist.json";
                File.WriteAllText(jsonFilePath, jsonString);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка завантаження: {ex.Message}");
            }
        }
    }
}
