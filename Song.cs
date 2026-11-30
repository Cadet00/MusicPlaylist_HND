using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicPlaylist_HND
{
    public class Song
    {
        public string Name { get; set; }
        public string Author { get; set; }
        public int Duration { get; set; }


        public Song(string name, string author, int duration)
        {
            Name = name;
            Author = author;
            Duration = duration;
        }
    }
}
