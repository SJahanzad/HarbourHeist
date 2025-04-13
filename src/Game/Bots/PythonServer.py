import gym
import numpy as np
import socket
import json
import time

"""
If your game supports:

Move Left

Move Right

Jump

Then the action space is gym.spaces.Discrete(3) and your C# side should interpret:

0: Left

1: Right

2: Jump

Your game logic (in C#) must map these to real actions.
"""

class MonoGameEnv(gym.Env):
    def __init__(self, host="127.0.0.1", port=1337):
        super().__init__()
        self.host = host
        self.port = port
        self.sock = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
        self.sock.connect((host, port))

        # === Define your action space ===
        # Example: 0 = left, 1 = right, 2 = jump
        self.action_space = gym.spaces.Discrete(3)

        # === Define your observation space ===
        # Example: agent x, y, velocity x/y, distance to goal
        self.observation_space = gym.spaces.Box(
            low=-np.inf, high=np.inf, shape=(5,), dtype=np.float32
        )

    def send_json(self, obj):
        msg = json.dumps(obj).encode("utf-8")
        self.sock.sendall(msg)

    def recv_json(self):
        data = self.sock.recv(4096).decode("utf-8")
        return json.loads(data)

    def reset(self):
        self.send_json({ "reset": True })
        response = self.recv_json()
        return np.array(response["state"], dtype=np.float32)

    def step(self, action):
        self.send_json({ "action": action })
        response = self.recv_json()
        state = np.array(response["state"], dtype=np.float32)
        reward = response["reward"]
        done = response["done"]
        return state, reward, done, {}

    def close(self):
        self.sock.close()


if __name__ == "__main__":
    env = MonoGameEnv()
    obs = env.reset()

    done = False
    total_reward = 0

    while not done:
        action = env.action_space.sample()
        obs, reward, done, _ = env.step(action)
        total_reward += reward
        print(f"Step -> Action: {action}, Reward: {reward}, Done: {done}")

    print(f"Total reward: {total_reward}")
    env.close()


"""
import gym
import numpy as np
import socket
import json

class MonoGameEnv(gym.Env):
    def __init__(self):
        self.sock = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
        self.sock.connect(("localhost", 1337))  # Match C# port
        self.action_space = gym.spaces.Discrete(3)  # Example: left, right, jump
        self.observation_space = gym.spaces.Box(low=0, high=100, shape=(5,), dtype=np.float32)

    def step(self, action):
        self.sock.send(json.dumps({"action": action}).encode())
        response = json.loads(self.sock.recv(1024).decode())
        state = np.array(response["state"])
        reward = response["reward"]
        done = response["done"]
        return state, reward, done, {}

    def reset(self):
        self.sock.send(json.dumps({"reset": True}).encode())
        response = json.loads(self.sock.recv(1024).decode())
        return np.array(response["state"])

        """