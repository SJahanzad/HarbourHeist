/*
using Microsoft.Xna.Framework;
namespace GameLab
{
    public class RewardCalculator
    {
        private Vector2 lastPosition;
        private float lastDistanceToGoal;
        private float lastHealth;
        private int lastScore;

        public RewardCalculator(Vector2 initialPosition, float initialDistanceToGoal, float initialHealth, int initialScore)
        {
            lastPosition = initialPosition;
            lastDistanceToGoal = initialDistanceToGoal;
            lastHealth = initialHealth;
            lastScore = initialScore;
        }

        public float CalculateReward(Player player, Vector2 goalPosition)
        {
            float reward = 0f;

            // 🏃 Movement reward — small positive for progressing
            float distanceToGoal = Vector2.Distance(player.Position, goalPosition);
            float distanceDelta = lastDistanceToGoal - distanceToGoal;
            reward += distanceDelta * 0.1f; // tune this weight

            // 💥 Damage penalty
            float healthDelta = player.Health - lastHealth;
            if (healthDelta < 0)
                reward += healthDelta * 0.5f; // penalty for taking damage

            // 🎯 Goal reward
            if (distanceToGoal < 1.0f)
                reward += 5f; // bonus for reaching goal

            // 🎮 Pickup reward
            if (player.HasPickedUpItem)
                reward += 1.0f;

            // 📉 Death penalty
            if (player.IsDead)
                reward -= 10f;

            // 🎖 Score reward (optional)
            int scoreDelta = player.Score - lastScore;
            reward += scoreDelta * 0.2f;

            // 🔁 Update memory
            lastPosition = player.Position;
            lastDistanceToGoal = distanceToGoal;
            lastHealth = player.Health;
            lastScore = player.Score;

            return reward;
        }

        public void Reset(Vector2 newPos, float newDist, float newHealth, int newScore)
        {
            lastPosition = newPos;
            lastDistanceToGoal = newDist;
            lastHealth = newHealth;
            lastScore = newScore;
        }
    }
}*/