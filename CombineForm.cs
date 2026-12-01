using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MusicPlaylist_HND
{
    public partial class CombineForm : Form
    {

        private HashSet<string> lastResult;

        public CombineForm()
        {
            InitializeComponent();
        }



        private void btnShowResult_Click(object sender, EventArgs e)
        {
            //make sure both playlists are selected
            if (cmbBoxPlaylistA.SelectedIndex == -1 || cmbBoxPlaylistB.SelectedIndex == -1)
            {
                MessageBox.Show("Please select both playlists!");
                return;
            }

            //get the two playlists that were picked
            Playlist playlistA = Program.playlists[cmbBoxPlaylistA.SelectedIndex];
            Playlist playlistB = Program.playlists[cmbBoxPlaylistB.SelectedIndex];

            //make a copy of the songs in A so the playlist A is not changed
            HashSet<string> result = new HashSet<string>(playlistA.Songs);

            //union adds all the songs from playlist B to the result set, but only if they are not already in the result set
            if (btnUnion.Checked)
            {
                result.UnionWith(playlistB.Songs);
            }
            else if(btnIntersect.Checked) 
            {
                result.IntersectWith(playlistB.Songs);
            }
            else if(btnExcept.Checked)
            {
                result.ExceptWith(playlistB.Songs);
            }
            else if (btnClear.Checked)
            {
                result.Clear();
            }

            chkBoxEquals.Checked = playlistA.Songs.SetEquals(playlistB.Songs);

            //show the result in the listbox

            lstBoxResult.Items.Clear();

            ShowResult(result);
            lastResult = result;

        }
        //show songs from reults in the listbox
        private void ShowResult(HashSet<string> songs)
        {
            //clear listbox
            lstBoxResult.Items.Clear();

            int total = 0;

            foreach (string songName in songs)
            {
                //get the song details from the dictionary
                Song song = Program.songData[songName];
                ListViewItem item = new ListViewItem(song.Author);
                item.SubItems.Add(song.Name);
                item.SubItems.Add(song.Duration.ToString());
                lstBoxResult.Items.Add(item);

                total = total + song.Duration;
            }

            lblSongs.Text = "Songs: " + songs.Count;
            lblTotalLength.Text = "Total Length: " + (total / 60) + "m " + (total % 60) + "s";
        }

        private void CombineForm_Load(object sender, EventArgs e)
        {
            //populate the comboboxes with the names of the playlists
            for (int i = 0; i < Program.playlistCount; i++)
            {
                cmbBoxPlaylistA.Items.Add(Program.playlists[i].Name);
                cmbBoxPlaylistB.Items.Add(Program.playlists[i].Name);
            }
        }

        private void btnSavePlaylist_Click(object sender, EventArgs e)
        {
            if (lastResult == null)
            {
                MessageBox.Show("Click Show Result First");
                return;
            }
            if (textBox1.Text.Trim() == "")
            {
                MessageBox.Show("Please enter a name for the new playlist.");
                return;
            }

            Playlist newPlaylist = new Playlist(textBox1.Text, false)
            {
                Songs = new HashSet<string>(lastResult)
            };

            Program.playlists[Program.playlistCount] = newPlaylist;
            Program.playlistCount++;
            MessageBox.Show($"Playlist saved as {newPlaylist}.");
        }
    }
}
