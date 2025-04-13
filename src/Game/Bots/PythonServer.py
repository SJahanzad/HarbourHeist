import random
import gym
from gym.spaces import Discrete, Dict
import numpy as np
import socket
import json
import time
from typing import Dict

class MonoGameEnv(gym.Env):
    def __init__(self, host="127.0.0.1", port=1337):
        super().__init__()
        self.host = host
        self.port = port
        self.sock = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
        self.sock.connect((host, port))


        self.action_space = dict({
            "move": Discrete(5),  # [none, up, down, left, right]
            "inventory": Discrete(3),  # [none, left, right]
            # for these 0 = no action, 1 = action (the specified one)
            "Dash": Discrete(2),    
            "PickUpItem": Discrete(2),    
            "DropItem": Discrete(2),     
            "UsePowerUp": Discrete(2)
        })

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

    def step(self, action1, action2):
        self.send_json({ "action1": action1, "action2" : action2 })
        response = self.recv_json()
        state = np.array(response["state"], dtype=np.float32)
        reward = response["reward"]
        done = response["done"]
        return state, reward, done, {}

    def close(self):
        self.sock.close()

    def parseAction(self, action):
        """
        to match:
        public class BotResponse {
            public bool Up;
            public bool Down;
            public bool Left;
            public bool Right;
            public bool Dash;
            public bool PickupItem;
            public bool DropItem;
            public bool UsePowerup;
            public bool InventoryLeft;
            public bool InventoryRight;
        }
        """
        # parse this: "move": Discrete(5),  # [none, up, down, left, right]
        move = action["move"]
        del action["move"]
        action["Up"] = 0
        action["Down"] = 0
        action["Left"] = 0
        action["Right"] = 0
        if(move == 1):
            action["Up"] = 1
        elif(move == 2):
            action["Down"] = 1
        elif(move == 3):
            action["Left"] = 1
        elif(move == 4):
            action["Right"] = 1

        # "inventory": Discrete(3),  # [none, left, right]
        inventory = action["inventory"]
        del action["inventory"]
        action["InventoryLeft"] = 0
        action["InventoryRight"] = 0
        if(inventory == 1):
            action["InventoryLeft"] = 1
        elif(inventory == 2):
            action["InventoryRight"] = 1

        return action

    

    def braindeadAction(self):
        action = {
            "move" : random.randint(0, 5),
            "Dash" : 0,
            "PickUpItem": 0,
            "DropItem" : 0,
            "UsePowerUp" : 0,
            "inventory" : 0
        }
        return  self.parseAction(action)


if __name__ == "__main__":
    env = MonoGameEnv()
    # obs = env.reset()

    done = False
    total_reward = 0

    while not done:
        # action = env.action_space.sample()
        # action = env.parseAction(action)
        action1 = env.braindeadAction()
        action2 = env.braindeadAction()
        obs, reward, done, _ = env.step(action1, action2)
        total_reward += reward
        print(f"Step -> Action: {action1} & {action2}, Reward: {reward}, Done: {done}")

    print(f"Total reward: {total_reward}")
    env.close()