import random
import gym
from gym.spaces import Discrete, Dict
import numpy as np
import socket
import json
import time
from typing import Dict

class MonoGameEnv(gym.Env):
    def __init__(self, host="127.0.0.1", port=1335):
        super().__init__()
        self.host = host
        self.port = port
        self.sock = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
        self.sock.connect((host, port))


        self.action_space1 = dict({
            "move": Discrete(5),  # [none, up, down, left, right]
            "inventory": Discrete(3),  # [none, left, right]
            # for these 0 = no action, 1 = action (the specified one)
            "Dash": Discrete(2),    
            "PickUpItem": Discrete(2),    
            "DropItem": Discrete(2),     
            "UsePowerUp": Discrete(2)
        })

        self.action_space2 = dict({
            "move": Discrete(5),  # [none, up, down, left, right]
            "inventory": Discrete(3),  # [none, left, right]
            # for these 0 = no action, 1 = action (the specified one)
            "Dash": Discrete(2),    
            "PickUpItem": Discrete(2),    
            "DropItem": Discrete(2),     
            "UsePowerUp": Discrete(2)
        })

        self.observation_space1 = gym.spaces.Box(
            low=-np.inf, 
            high=np.inf, 
            shape=(15 + #upper bound on amount of items on orderlist
                   4 + # position and velocity
                   3 + # items
                   4 + # teammate position and velocity
                   1,   # shipdistance
            ), 
            dtype=np.float32
        )

        self.observation_space2 = gym.spaces.Box(
            low=-np.inf, 
            high=np.inf, 
            shape=(15 + #upper bound on amount of items on orderlist
                   4 + # position and velocity
                   3 + # items
                   4 + # teammate position and velocity
                   1,   # shipdistance
            ), 
            dtype=np.float32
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
        self.send_json( { "action1": action1, "action2" : action2 } )
        response = self.recv_json()
        state = response["state"]
        reward = response["reward"]
        done = response["done"]
        return state, reward, done, {}

    def close(self):
        self.sock.close()

    def parseState(self, state):
        """
        public class BotState
            // Game Info
            public int[] OrderList; //e.g. [1,1,3,2]

            // Player Info:
            public float X;
            public float Y;
            public float VelocityX;
            public float VelocityY;
            public int[] Items; 
            public int SelectedItem;
            public int PowerupInventory;
            public int ActivePowerup;
            public float DashReload;

            //Map Info:
            public float[] ShopDistances;
            public float ShipDistance;
            public float[] PowerUpDistances;
            public float[] DroppedItemDistances; // do not model which ones currently

            // Teammate:
            public float TeammateX;
            public float TeammateY;
            public float TeammateVelocityX;
            public float TeammateVelocityY;
            public int[] TeammateItems;

        self.observation_space1 = gym.spaces.Box(
            low=-np.inf, 
            high=np.inf, 
            shape=(15 + #upper bound on amount of items on orderlist
                   4 + # position and velocity
                   3 + # items
                   4 + # teammate position and velocity
                   1,   # shipdistance
            ), 
            dtype=np.float32
        )
        """
        # we get an array of two states:
        if state == "":
            return []
        
        orderlist = self.paddedOrderList(state[0]["OrderList"])
        
        state = json.loads(state) 
        state1 = [ orderlist, 
                state[0]["X"], state[0]["Y"], state[0]["VelocityX"], state[0]["VelocityX"],
                state[0]["Items"][0], state[0]["Items"][1], state[0]["Items"][2],
                state[0]["TeammateX"], state[0]["TeammateY"], state[0]["TeammateVelocityX"], state[0]["TeammateVelocityX"],
                state[0]["ShipDistance"]
                ]
        state1 = np.array(state1, dtype=np.float32)

        state2 = [ orderlist, 
                state[1]["X"], state[1]["Y"], state[1]["VelocityX"], state[1]["VelocityX"],
                state[1]["Items"][0], state[1]["Items"][1], state[1]["Items"][2],
                state[1]["TeammateX"], state[1]["TeammateY"], state[1]["TeammateVelocityX"], state[1]["TeammateVelocityX"],
                state[1]["ShipDistance"]
                ]
        state2 = np.array(state1, dtype=np.float32)

        return state1, state2
    

    def paddedOrderList(orderList):
        padded_list = orderList + [0] * (15 - len(orderList))
        return padded_list
        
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
    
    def botActions(self):
        action1 = {key: space.sample() for key, space in self.action_space1.items()}
        action1 = self.parseAction(action1)

        action2 = {key: space.sample() for key, space in self.action_space2.items()}
        action2 = self.parseAction(action2)

        return action1, action2



if __name__ == "__main__":
    env = MonoGameEnv()
    # obs = env.reset()

    done = False
    total_reward = 0

    while not done:
        action1, action2 = env.botActions()

        # action1 = env.braindeadAction()
        # action2 = env.braindeadAction()

        state, reward, done, _ = env.step(action1, action2)
        total_reward += reward
        #print(f"Step -> Action: {action1} & {action2}, Reward: {reward}, Done: {done}")
        #print(f"state: {state}")
        if state != "":
            state = json.loads(state)
            print(f"X: {state[0]['X']}, Y: {state[0]['X']}")

    print(f"Total reward: {total_reward}")
    env.close()


"""

from stable_baselines3 import PPO

env = MonoGameEnv()
model = PPO("MlpPolicy", env, verbose=1)
model.learn(total_timesteps=100_000)

"""