using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Media;
using System.Collections.Generic;

public static class SoundManager
{
    private static Dictionary<string, SoundEffect> soundEffects = new Dictionary<string, SoundEffect>();
    private static Dictionary<string, Song> songs = new Dictionary<string, Song>();

    public static void LoadContent(ContentManager content)
    {
        // Load sound effects
        soundEffects["itemPickUp"] = content.Load<SoundEffect>("Audio/itemPickUp");
        soundEffects["itemDrop"] = content.Load<SoundEffect>("Audio/itemDrop");

        // Load songs
        songs["menu_theme"] = content.Load<Song>("Audio/menuSong1");
        songs["inGame_theme"] = content.Load<Song>("Audio/gameSong1");
    }

    public static void PlaySound(string name)
    {
        if (soundEffects.ContainsKey(name))
        {
            soundEffects[name].Play();
        }
    }

    public static void PlayMusic(string name, bool isRepeating = true)
    {
        if (songs.ContainsKey(name))
        {
            MediaPlayer.IsRepeating = isRepeating;
            MediaPlayer.Play(songs[name]);
        }
    }

    public static void StopMusic()
    {
        MediaPlayer.Stop();
    }
}
