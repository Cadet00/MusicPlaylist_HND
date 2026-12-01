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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }



        private void btnNewPlaylist_Click(object sender, EventArgs e)
        {
            NewPlaylistForm newForm = new NewPlaylistForm();
            newForm.ShowDialog();
            ShowPlaylists();
        }

        public void ShowPlaylists()
        {
            //clear listbox
            lstBoxPlaylist.Items.Clear();
            //loop through all playlists and add to listbox
            for (int i = 0; i < Program.playlistCount; i++)
            {
                lstBoxPlaylist.Items.Add(Program.playlists[i].Name);
            }

            lblAvailablePlaylists.Text = "Available Playlists: " + Program.playlistCount;
        }

        private void btnAddSong_Click(object sender, EventArgs e)
        {
            //check if a playlist is selected
            if (lstBoxPlaylist.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a playlist to add a song to.");
                return;
            }

            Playlist selectedPlaylist = Program.playlists[lstBoxPlaylist.SelectedIndex];
            if(!selectedPlaylist.isPremium && selectedPlaylist.Songs.Count >= Playlist.MaxFreeSongs)
            {
                MessageBox.Show($"Non-Premium playlists can only hold {Playlist.MaxFreeSongs} songs.");
                return;
            }

            NewSongForms songForm = new NewSongForms();
            //pass the selected playlist to the new song form
            songForm.playlist = Program.playlists[lstBoxPlaylist.SelectedIndex];

            //open the new song form
            songForm.ShowDialog();

            ShowSongs();

        }

        //method to show songs in the selected playlist
        private void ShowSongs()
        {
            //clear listbox
            lstViewSongs.Items.Clear();
            lstViewSongs.FullRowSelect = true;

            //stop if no playlist is selected
            if (lstBoxPlaylist.SelectedIndex == -1)
            {
                return;
            }
            // update the total length and duration of the playlist
            UpdateTotalSongsAndDuration();
        }

        private void UpdateTotalSongsAndDuration()
        {
            // clear the list view and re-draw it with new total length/duration
            lstViewSongs.Items.Clear();
            //get the selected playlist
            Playlist selectedPlaylist = Program.playlists[lstBoxPlaylist.SelectedIndex];
            int total = 0;

            foreach (string songName in selectedPlaylist.Songs)
            {
                Song song = Program.songData[songName];

                ListViewItem item = new ListViewItem(song.Author) { Tag = song };
                item.SubItems.Add(song.Name);
                item.SubItems.Add(song.Duration.ToString());
                lstViewSongs.Items.Add(item);

                total = total + song.Duration;
            }
            //show how many songs and the total length in minutes and seconds
            lblSongs.Text = "Songs: " + selectedPlaylist.Songs.Count;
            lblTotalLength.Text = "Total Length: " + (total / 60) + "m " + (total % 60) + "s";
        }

        private void lstBoxPlaylist_SelectedIndexChanged(object sender, EventArgs e)
        {

            ShowSongs();
        }

        private void btnCombinePlaylists_Click(object sender, EventArgs e)
        {
            //link to combine form
            CombineForm combineForm = new CombineForm();

            //open it and wait for it to close
            combineForm.ShowDialog();

            //show the updated playlists
            ShowPlaylists();
        }

        private void btnRemoveSong_Click(object sender, EventArgs e)
        {
            if (lstViewSongs.SelectedItems.Count > 0)
            {
                // get current playlist and the selected song in that playlist
                Playlist currentPlaylist = Program.playlists[lstBoxPlaylist.SelectedIndex];
                Song selectedSong = (Song)lstViewSongs.SelectedItems[0].Tag;
                // remove the song
                currentPlaylist.Songs.Remove(selectedSong.Name);
                // update the list view and max duration/total songs in that playlist
                lstViewSongs.SelectedItems[0].Remove();
                UpdateTotalSongsAndDuration();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int index = lstBoxPlaylist.SelectedIndex;
            if (index == -1)
            {
                MessageBox.Show("Please select a playlist to delete");
                return;
            }

            // shift every playlist after it down one slot
            for (int i = index; i < Program.playlistCount - 1; i++ )
            {
                Program.playlists[i] = Program.playlists[i + 1];
            }

            Program.playlists[Program.playlistCount - 1] = null;
            Program.playlistCount--;

            ShowPlaylists();
            lstViewSongs.Items.Clear();
            lblSongs.Text = "Songs: ";
            lblTotalLength.Text = "Total Length: ";
        }
    }
}
