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

    public static void LoadContent(ContentManager content, bool mute)
    {
        // Load sound effects
        
        float soundFxVolume = ConfigurationManager.GetConfig().Audio.SoundEffectVolume;
        if(mute) {
            soundFxVolume = 0f;
        }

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
            { "Gamestate", new List<string> { "GameBegin", "GameOver" } },
            { "PowerUps", new List<string> { "PowerUpPickUp", 
                                            "InventoryUnion", 
                                            "ChestOpen",
                                            "SpeedUpOver", 
                                            "SpeedUpStart",
                                            "StealReadyItem",
                                            "ItemWildCard",
                                            "DestroyItem"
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
        if(mute) {
            MediaPlayer.Volume = 0f;
        } 
        else {
            MediaPlayer.Volume = ConfigurationManager.GetConfig().Audio.MusicVolume;
        }
        MediaPlayer.IsRepeating = true;
    }
    public static void PlaySound(string name, float x, float width)
    {
        if (_SoundEffectInstanceDict.ContainsKey(name))
        {
            SoundEffectInstance curSoundEffectInstance = _SoundEffectInstanceDict[name];

            // Check if the sound is already playing
            if (curSoundEffectInstance.State == SoundState.Playing)
            {
                curSoundEffectInstance.Stop();  // Stop the current sound if it's still playing
            }

            float panFactor = 1f;
;
            float nx = 2 * (x / width) - 1; //calculate panning
            nx = nx * panFactor; //limit max pan
            // add later:
            //curSoundEffectInstance.Pan = nx;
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
        MediaPlayer.Play(_Songs["inGame_theme"]);
        GameMusicPlaying = true;
        MenuMusicPlaying = false;
    }

    private static void PlayMenuMusic() 
    {
        if(MenuMusicPlaying) { return; }
        StopMusic();
        MediaPlayer.Play(_Songs["menu_theme"]);
        MenuMusicPlaying = true;
        GameMusicPlaying = false;
    }

    public static void PlayGameOverSound() {
        SoundEffectInstance curSoundEffectInstance = _SoundEffectInstanceDict["InventoryUnion"];

        Console.WriteLine("GAMEOVER SOUND");
        StopMusic();
        // Check if the sound is already playing
        if (curSoundEffectInstance.State == SoundState.Playing)
        {
            curSoundEffectInstance.Stop();  // Stop the current sound if it's still playing
        }

        curSoundEffectInstance.Play();
    }

    public static void StopMusic()
    {
        MediaPlayer.Stop();
    }
}
