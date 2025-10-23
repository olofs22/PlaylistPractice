namespace PlaylistPractice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool running = true; Logic logic = new();

            while (running)
            {
                Console.WriteLine("1: Add Track | 2: Show Playlist | 3: Exit");     int input = Convert.ToInt32(Console.ReadLine());

                switch (input)
                {
                    case 1: logic.AddTrack(); break;

                    case 2: logic.ShowPlayList(); break;

                    case 3: running = false; break;
                }

            }
        }
            public class Track
            {
                public string TrackName { get; set; }

                public Track(string trackname)
                {
                    TrackName = trackname;
                }
                public override bool Equals(object obj)
                {
                    if (obj is Track other)
                    {
                        return string.Equals(TrackName, other.TrackName, StringComparison.OrdinalIgnoreCase);
                    }
                    return false;
                }
                public override int GetHashCode()
                {
                    return TrackName?.ToLowerInvariant().GetHashCode() ?? 0;
                }
            }
            public class Logic
            {
                List<Track> tracks = new List<Track>();

                public void AddTrack()
                {
                    Console.WriteLine("Write the name of the song you want to add:");

                    string input = Console.ReadLine();

                    tracks.Add(new Track($"{input}"));
                }
                public void ShowPlayList()
                {
                    var uniqueSongs = tracks.Distinct();

                    Console.WriteLine("List without duplicates: ");

                    foreach(var track in uniqueSongs)
                    {
                        Console.WriteLine(track.TrackName);
                    }

                    var SpecLetter = tracks.FindAll(track => !string.IsNullOrEmpty(track.TrackName) && char.ToUpper(track.TrackName[0]) == 'S');

                    Console.WriteLine("List containing songs only starting with S");

                    foreach (var track in SpecLetter)
                    {
                        Console.WriteLine(track.TrackName);
                    }

                    List<Track> VersalTracks = tracks.ConvertAll(t => new Track(t.TrackName.ToUpper()));

                    Console.WriteLine("In this list every track name only has capital letters");

                    foreach(var track in VersalTracks)
                    {
                        Console.WriteLine($"{track.TrackName}");
                    }

                    tracks.Reverse();

                    Console.WriteLine("This list us upside down");

                    foreach (var track in tracks)
                    {
                        Console.WriteLine($"{track.TrackName}");
                    }
                }
            }
    }
}
