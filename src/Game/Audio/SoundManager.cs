using GameLab;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Media;
using System.Collections.Generic;

public static class SoundManager
{
    private static Dictionary<string, SoundEffectInstance> soundEffectInstanceDict = new Dictionary<string, SoundEffectInstance>();
    private static Dictionary<string, Song> songs = new Dictionary<string, Song>();

    public static void LoadContent(ContentManager content)
    {
        // Load sound effects
        SoundEffect itemPickUp = content.Load<SoundEffect>("Audio/itemPickUp");
        SoundEffect itemDrop = content.Load<SoundEffect>("Audio/itemDrop");
        soundEffectInstanceDict["itemPickUp"] = itemPickUp.CreateInstance();
        soundEffectInstanceDict["itemDrop"] = itemDrop.CreateInstance();

        // Load songs
        songs["menu_theme"] = content.Load<Song>("Audio/menuSong1");
        songs["inGame_theme"] = content.Load<Song>("Audio/gameSong1");
    }

    public static void PlaySound(string name)
    {
        if (soundEffectInstanceDict.ContainsKey(name))
        {
            soundEffectInstanceDict[name].Volume = ConfigurationManager.GetConfig().Audio.SoundEffectVolume;
            soundEffectInstanceDict[name].Play();
        }
    }

    public static void PlayMusic(string name, bool isRepeating = true)
    {
        if (songs.ContainsKey(name))
        {
            MediaPlayer.IsRepeating = isRepeating;
            MediaPlayer.Volume = ConfigurationManager.GetConfig().Audio.MusicVolume;
            MediaPlayer.Play(songs[name]);
        }
    }

    public static void StopMusic()
    {
        MediaPlayer.Stop();
    }
}
