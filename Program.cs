using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MusicPlaylist_HND
{
    internal static class Program
    {
        //array used to hold all playlists
        public static Playlist[] playlists = new Playlist[50];

        public static int playlistCount = 0;
        //holds details of every song
        public static Dictionary<string, Song> songData = new Dictionary<string, Song>();

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
