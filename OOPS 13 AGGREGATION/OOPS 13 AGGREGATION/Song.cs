using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS_13_AGGREGATION
{
    class Song
    {
        private string title;
        private string artist;
        public Song(string title,string artist)
        {
            this.title = title;
            this.artist = artist;
        }
        public string Title {
            get { return title; }
        }
        public override string ToString()
        {
            return string.Format($"{title} - {artist}");
        }
        //public string Artist {
        //    get { return artist; }
        //}
    }
}
