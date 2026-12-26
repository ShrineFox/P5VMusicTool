using System.Drawing.Text;
using System.Security;
using Newtonsoft.Json;

namespace P5VMusicTool
{
    public partial class P5VMusicTool : Form
    {
        public P5VMusicTool()
        {
            InitializeComponent();
            SetupCollectionListBox();
            SetupDestinationsListBox();
            AutoLoadDefaultJson();
        }

        private void AutoLoadDefaultJson()
        {
            if (File.Exists("../DefaultMusic.json"))
            {
                LoadProject("../DefaultMusic.json");
            }
        }

        private void Import_Click(object sender, EventArgs e)
        {
            /*
            currentProject.Destinations.Clear();

            var lines = File.ReadAllLines("text.txt");
            for (int i = 0; i < lines.Length; i++)
            {
                if (Convert.ToInt32(lines[i].Split('\t')[0]) < 1000)
                    currentProject.Destinations.Add(new Destination() { Name = lines[i].Split('\t')[2], CueID = Convert.ToInt32(lines[i].Split('\t')[0]), WaveID = Convert.ToInt32(lines[i].Split('\t')[1]) });
            }


            foreach (var dir in Directory.GetDirectories("D:\\Games\\Reloaded\\Mods\\p5rpc.vinesauce\\Costumes\\Joker")
                .Where(x => x.Contains("_")))
            {
                string pmePath = Path.Combine(dir.Replace(Path.GetFileName(dir).Split('_')[1], "").Replace("_", ""), "music.pme");

                int destCount = 0;
                if (File.Exists(pmePath))
                {
                    foreach (var line in File.ReadAllLines(pmePath).Where(x => x.Contains("const ") || x.Contains("global_bgm")))
                    {
                        Destination dest = new Destination() { Name = Path.GetFileName(dir).Split('_')[1], CostumeName = Path.GetFileName(dir).Split('_')[0] };
                        currentProject.Destinations.Add(dest);
                    }
                }
            }
            */

            int i = 0;
            foreach (var dest in currentProject.Destinations)
            {
                dest.InternalID = i;
                i++;
            }

        }

        private void AddAllDestToDefaults_Click(object sender, EventArgs e)
        {
            var defaultNormalDest = currentProject.Destinations.First(x => x.Name == "Last Surprise (Default Normal BGM)");
            var defaultAmbushDest = currentProject.Destinations.First(x => x.Name == "Take Over (Default Ambush BGM)");
            var defaultPinchDest = currentProject.Destinations.First(x => x.Name == "Default Pinch BGM");
            var defaultVictoryDest = currentProject.Destinations.First(x => x.Name == "Triumph");

            foreach (var coll in currentProject.Collections)
            {
                foreach (var song in coll.Songs)
                {
                    if (song.DestinationIDs.Any(x => currentProject.Destinations.First(y => y.InternalID == x).NormalBattle))
                    {
                        if (!song.DestinationIDs.Any(x => x == defaultNormalDest.InternalID))
                            song.DestinationIDs.Add(defaultNormalDest.InternalID);
                    }

                    if (song.DestinationIDs.Any(x => currentProject.Destinations.First(y => y.InternalID == x).AmbushBattle))
                    {
                        if (!song.DestinationIDs.Any(x => x == defaultAmbushDest.InternalID))
                            song.DestinationIDs.Add(defaultAmbushDest.InternalID);
                    }

                    if (song.DestinationIDs.Any(x => currentProject.Destinations.First(y => y.InternalID == x).BattleVictory))
                    {
                        if (!song.DestinationIDs.Any(x => x == defaultVictoryDest.InternalID))
                            song.DestinationIDs.Add(defaultVictoryDest.InternalID);
                    }
                }
            }

            MessageBox.Show("Songs with battle destinations have been added to the default battle destinations.");
        }

        private void AssignSongToDest_Click(object sender, EventArgs e)
        {
            AddSongToSelectedDestination();
        }

        private void AssignDestToSong_Click(object sender, EventArgs e)
        {
            AddDestinationToSelectedSong();
        }

        
    }
}
