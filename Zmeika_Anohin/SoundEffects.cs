using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using WMPLib;

namespace Zmeika_Anohin
{
    public static class SoundEffects
    {
        private static readonly Dictionary<string, WindowsMediaPlayer> players =
            new Dictionary<string, WindowsMediaPlayer>();

        public static void Play(string soundName)
        {
            try
            {
                string path = Path.Combine(
                    Application.StartupPath,
                    "Sounds",
                    soundName + ".wav"
                );

                if (!File.Exists(path))
                    return;

                if (!players.ContainsKey(soundName))
                {
                    WindowsMediaPlayer player = new WindowsMediaPlayer();
                    player.settings.volume = 100;
                    player.URL = path;
                    players.Add(soundName, player);
                }

                players[soundName].controls.stop();
                players[soundName].controls.play();
            }
            catch
            {
                // Если звуковой файл не загрузился, игра продолжит работать без звука.
            }
        }
    }
}
