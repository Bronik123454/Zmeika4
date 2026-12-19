using System;
using System.IO;
using System.Windows.Forms;
using WMPLib;

namespace Zmeika_Anohin
{
    public static class MusicPlayer
    {
        private static WindowsMediaPlayer player;
        private static bool initialized;

        public static void Initialize()
        {
            if (initialized)
                return;

            initialized = true;
            string musicPath = Path.Combine(Application.StartupPath, "Music", "background.wav");

            if (!File.Exists(musicPath))
            {
                MessageBox.Show("Не найден музыкальный файл:\n" + musicPath,
                    "Музыка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                player = new WindowsMediaPlayer();
                player.settings.volume = Math.Max(0, Math.Min(100, GameSettings.MusicVolume));
                player.settings.setMode("loop", true);
                player.URL = musicPath;

                if (GameSettings.MusicEnabled)
                    player.controls.play();
                else
                    player.controls.pause();
            }
            catch (Exception ex)
            {
                player = null;
                MessageBox.Show("Не удалось запустить музыку: " + ex.Message,
                    "Ошибка музыки", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public static void SetEnabled(bool enabled)
        {
            if (player == null)
                return;

            if (enabled)
                player.controls.play();
            else
                player.controls.pause();
        }

        public static void SetVolume(int volume)
        {
            if (player == null)
                return;

            player.settings.volume = Math.Max(0, Math.Min(100, volume));
        }

        public static void Stop()
        {
            if (player != null)
                player.controls.stop();
        }
    }
}