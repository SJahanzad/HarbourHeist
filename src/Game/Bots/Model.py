from stable_baselines3 import PPO
import PythonServer

env = MonoGameEnv()
model = PPO("MlpPolicy", env, verbose=1)
model.learn(total_timesteps=100_000)
