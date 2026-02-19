using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS_13_AGGREGATION
{
    class Program
    {
        static void Main(string[] args)
        {
            Song s1 = new Song("Hafiz Shura", "Rizwan");
            Song s2 = new Song("Meri jind jaan asin munir", "Hafiz Rizwan");

            PlayList p = new PlayList("Shetani Songs");
            p.AddSongs(s1);
            p.AddSongs(s2);
            p.ShowPlayList();
        }
    }
}
