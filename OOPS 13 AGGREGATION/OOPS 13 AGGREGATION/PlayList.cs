using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS_13_AGGREGATION
{
    class PlayList
    {
        private string title;
        private List<Song> song;
        public PlayList(string title)
        {
            this.title = title;
            song = new List<Song>();
        }
        public void AddSongs(Song name)
        {
            song.Add(name);
        }
        public void ShowPlayList()
        {
            Console.WriteLine($"The playList  name : {title}");
            Console.WriteLine("----------------------");
            foreach(Song obj in song)
            {
                Console.WriteLine($"{obj}");
            }
        }
    }
}
