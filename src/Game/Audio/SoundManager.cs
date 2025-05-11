using GameLab;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Media;
using System.Collections.Generic;
using System; // for random pirate noise


public static class SoundManager
{
    private static Dictionary<string, SoundEffectInstance> _SoundEffectInstanceDict = new Dictionary<string, SoundEffectInstance>();
    private static Dictionary<string, Song> _Songs = new Dictionary<string, Song>();
    private static List<string> _PirateSounds  = new List<string>();
    public static bool MenuMusicPlaying { get; set; } = false;
    public static bool GameMusicPlaying { get; set; } = false;
    private static bool _mute { get; set; } = false;
    private static float _fxVolume { get; set; }
    private static float _musicVolume { get; set; }


    public static void LoadContent(ContentManager content, bool mute)
    {
        // Load sound effects

        _mute = mute;
        _fxVolume = ConfigurationManager.GetConfig().Audio.SoundEffectVolume;
        _musicVolume = ConfigurationManager.GetConfig().Audio.MusicVolume;
        
        float soundFxVolume = GetSoundFXVolume();

        _PirateSounds = new List<string> { "arr1", "arr2", "pirateVocal", 
            "pirateGibberish1", "pirateGibberish2", "pirateGibberish3", "pirateGibberish4", "pirateGibberish5", "pirateGibberish6"};

        var groupedSoundEffects = new Dictionary<string, List<string>>()
        {
            { "PickUp", new List<string> { "itemPickUp", 
                                            "mapPickUp", 
                                            "woodPickUp", 
                                            "ironPickUp", 
                                            "swordPickUp",
                                            "ropePickUp" 
                                            } },
            { "Drop", new List<string> { "itemDrop", "mapDrop" } },
            { "Crafted", new List<string> { "barrelCrafted", 
                                            "compassCrafted", 
                                            "pegLegCrafted", 
                                            "swordCrafted", 
                                            "waterBarrelCrafted",
                                            "anchorCrafted",
                                            "fishingRodCrafted",
                                            "rumBarrelCrafted"
                                            } },
            { "Pirates", _PirateSounds },
            { "Gamestate", new List<string> { "GameBegin", "GameOver", "GameOverMusic" } },
            { "PowerUps", new List<string> { "PowerUpPickUp", 
                                            "InventoryUnion", 
                                            "ChestOpen",
                                            "SpeedUpOver", 
                                            "SpeedUpStart",
                                            "StealReadyItem",
                                            "ItemWildCard",
                                            "DestroyItem",
                                            "BrawlerPunch",
                                            "Stealing"
                                            } },
        };
    

        // Load all sounds into a dict
        foreach (var group in groupedSoundEffects)
        {
            foreach (string soundFile in group.Value)
            {
                SoundEffect soundEffect = content.Load<SoundEffect>($"Audio/{group.Key}/{soundFile}");
                SoundEffectInstance instance = soundEffect.CreateInstance();
                instance.Volume = soundFxVolume;
                _SoundEffectInstanceDict[soundFile] = instance;
            }
        }

        // Load songs
        _Songs["menu_theme"] = content.Load<Song>("Audio/Music/menuSong1");
        _Songs["inGame_theme"] = content.Load<Song>("Audio/Music/gameSong1");
        MediaPlayer.Volume = GetMusicVolume();
        MediaPlayer.IsRepeating = true;
    }
    public static void PlaySound(string name)
    {
        if (_SoundEffectInstanceDict.ContainsKey(name))
        {
            SoundEffectInstance curSoundEffectInstance = _SoundEffectInstanceDict[name];

            // Check if the sound is already playing
            if (curSoundEffectInstance.State == SoundState.Playing)
            {
                curSoundEffectInstance.Stop();  // Stop the current sound if it's still playing
            }

            curSoundEffectInstance.Volume = GetSoundFXVolume();

            curSoundEffectInstance.Play();
        }
    }

    public static void PlayPirateSound() {
        Random random = new Random();
        int randSoundIndex = random.Next(0, 9);  
        SoundEffectInstance curSoundEffectInstance = _SoundEffectInstanceDict[_PirateSounds[randSoundIndex]];
        curSoundEffectInstance.Play();
    }

    public static void PlayMusic(GameState gameState)
    {
        if(gameState == GameState.MainMenu || gameState == GameState.Lobby || gameState == GameState.Tutorial) {
            PlayMenuMusic();
        }
        else if (gameState == GameState.InGame || gameState == GameState.GameOver) 
        {
            PlayGameMusic();
        }
    }

    private static void PlayGameMusic() 
    {
        if(GameMusicPlaying) { return; }
        StopMusic();
        MediaPlayer.Volume = GetMusicVolume();
        MediaPlayer.Play(_Songs["inGame_theme"]);
        GameMusicPlaying = true;
        MenuMusicPlaying = false;
    }

    private static void PlayMenuMusic() 
    {
        if(MenuMusicPlaying) { return; }
        StopMusic();
        MediaPlayer.Volume = GetMusicVolume();
        MediaPlayer.Play(_Songs["menu_theme"]);
        MenuMusicPlaying = true;
        GameMusicPlaying = false;
    }

    // slightly modified version of PlaySound
    // reason: set this in a loop without replaying the sound
    public static void PlayGoSound(string name) 
    {
        SoundEffectInstance curSoundEffectInstance = _SoundEffectInstanceDict[name];
        if (curSoundEffectInstance.State == SoundState.Playing)
        {
            return;
        }
        curSoundEffectInstance.Volume = GetSoundFXVolume();
        curSoundEffectInstance.Play();
    }
    public static void PlayGameOverSound() {
        SoundEffectInstance curSoundEffectInstance = _SoundEffectInstanceDict["GameOverMusic"];

        Console.WriteLine("GAMEOVER SOUND");
        StopMusic();
        // Check if the sound is already playing
        if (curSoundEffectInstance.State == SoundState.Playing)
        {
            curSoundEffectInstance.Stop();  // Stop the current sound if it's still playing
        }

        curSoundEffectInstance.Volume = GetSoundFXVolume();
        curSoundEffectInstance.Play();
    }

    public static void StopMusic()
    {
        MediaPlayer.Stop();
    }

    public static float GetSoundFXVolume() {
        if(_mute) {
            return 0f;
        }
        return _fxVolume;
    }

    public static float GetMusicVolume() {
        if(_mute) {
            return 0f;
        }
        return _musicVolume;
    }
    // assume passed volumes are between 0 and 1
    public static void SetMusicVolume(float volume) {
        _musicVolume = volume;
        if(GameMusicPlaying || MenuMusicPlaying) {
            MediaPlayer.Volume = volume;
        }
    }
        public static void SetSoundFXVolume(float volume) {
        _fxVolume = volume;
    }
}
