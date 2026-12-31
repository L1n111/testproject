using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace testproject.Models
{
    public class Song
    {
        public string Name { get; set; }
        public int Duration { get; set; }
        public string Artist { get; set; }
        public string Icon { get; set; }
        public List<Genre> Genres { get; set; }
        public List<string> GenreKeys { get; set; } = new();
    }
}
        