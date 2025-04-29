using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace GameLab
{
    public class AnimationManager
    {
        public List<Animation> Animations { get; set; }
        public AnimationManager()
        {
            Animations = new List<Animation>();
        }

        public void UpdateAnimations(GameTime gameTime)
        {
            Animations.RemoveAll(a => a.Finished);
            foreach (Animation anim in Animations)
            {
                anim.Update(gameTime);
            }
        }

        public void GenerateMapAnimation(Building[,] Map, GameTime gameTime)
        {
            var config = ConfigurationManager.GetConfig();
            Random rand = new Random();
            for (int y = 0; y < Map.GetLength(0); y++)
            {
                for (int x = 0; x < Map.GetLength(1); x++)
                {
                    if (Map[y, x] is Water)
                    {
                        if (rand.NextDouble() < config.Animation.bubblesSpawnRate * gameTime.ElapsedGameTime.TotalSeconds)
                        {
                            Animations.Add(new BubbleAnimation(new Vector2(x*Constants.TileSize, y*Constants.TileSize), gameTime));
                        }
                        else if(rand.NextDouble() < config.Animation.fishSpawnRate * gameTime.ElapsedGameTime.TotalSeconds)
                        {
                            Animations.Add(new FishAnimation(new Vector2(x*Constants.TileSize, y*Constants.TileSize), gameTime));
                        }
                    }
                }
            }
        }

        public void DrawAnimations(SpriteBatchWrapper spriteBatch, GameTime gameTime)
        {
            foreach(Animation anim in Animations)
            {
                anim.Draw(spriteBatch, gameTime);
            }
        }
    }
}