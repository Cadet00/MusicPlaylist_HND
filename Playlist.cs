using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicPlaylist_HND
{
    public class Playlist
    {
        public string Name;

        public bool isPremium;

        public HashSet<string> Songs;

        public const int MaxFreeSongs = 100;

        public Playlist(string name, bool isPremium)
        {
            this.Name = name;
            this.isPremium = isPremium;
            //emptry hashset to hold songs in playlist
            Songs = new HashSet<string>();
        }
    }
}
