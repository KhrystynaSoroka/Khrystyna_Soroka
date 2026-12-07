using System;
using System.Collections.Generic;
using System.Linq;

namespace lb14
{
    [Serializable] 
    public class MusicComposition 
    {
        public string Title { get; set; }
        public string Artist { get; set; }
        public string Album { get; set; }
        public string Genre { get; set; }
        public string Duration { get; set; }

        public MusicComposition(string title, string artist, string album, string genre, string duration)
        {
            Title = title;
            Artist = artist;
            Album = album;
            Genre = genre;
            Duration = duration;
        }

        

        public override string ToString()
        {
            return $"[{Genre}] {Artist} - {Title} ({Album}) | {Duration:mm\\:ss}";
        }
    }
}