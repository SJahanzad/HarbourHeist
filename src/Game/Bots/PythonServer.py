import random
import gymnasium as gym
from gymnasium.spaces import MultiDiscrete
import numpy as np
import socket
import json
import time
from typing import Dict

class MonoGameEnv(gym.Env):
    def __init__(self, host="127.0.0.1", port=1341):
        super().__init__()
        self.host = host
        self.port = port
        self.sock = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
        self.sock.connect((host, port))

        """
        self.action_space = dict({
            # player 1:
            "move": Discrete(5),  # [none, up, down, left, right]
            "inventory": Discrete(3),  # [none, left, right]
            # for these 0 = no action, 1 = action (the specified one)
            "Dash": Discrete(2),    
            "PickUpItem": Discrete(2),    
            "DropItem": Discrete(2),     
            "UsePowerUp": Discrete(2),
            # player 2:
            "move2": Discrete(5),  # [none, up, down, left, right]
            "inventory2": Discrete(3),  # [none, left, right]
            # for these 0 = no action, 1 = action (the specified one)
            "Dash2": Discrete(2),    
            "PickUpItem2": Discrete(2),    
            "DropItem2": Discrete(2),     
            "UsePowerUp2": Discrete(2)
        })
        """

        self.action_space = MultiDiscrete([
            # player 1
            5,  # move, [none, up, down, left, right]
            3,  # inventory, [none, left, right]
            # 0 = no action, 1 = action 
            2,  # Dash
            2,  # PickUpItem
            2,  # DropItem
            2,  # UsePowerUp
            # player 2
            5,  # move2
            3,  # inventory2
            2,  # Dash2
            2,  # PickUpItem2
            2,  # DropItem2
            2   # UsePowerUp2
        ])

        self.observation_space = gym.spaces.Box(
            low=-np.inf, 
            high=np.inf, 
            shape=(15 + # upper bound on amount of items on orderlist
                # player 1
                4 +  # position and velocity
                3 +  # items
                4 +  # teammate position and velocity
                1 +  # shipdistance
                #player 2
                4 +  # position and velocity
                3 +  # items
                4 +  # teammate position and velocity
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

    def reset(self, seed=None, **kwargs):
        self.send_json({ "reset": True })
        response = self.recv_json()
        state = self.parseState(response["state"])
        metadata = ""
        return state, metadata

    def step(self, action):

        action1, action2  = self.parseAction(action)
        self.send_json( { "action1" : action1, "action2" : action2 } )

        response = self.recv_json()

        state = self.parseState( response["state"] )
        reward = response["reward"]
        done = response["done"]
        print(f"Step -> Action: {action}, Reward: {reward}")
        return state, reward, done, {}, {}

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

        shape=(15 + # upper bound on amount of items on orderlist
                # player 1
                4 +  # position and velocity
                3 +  # items
                4 +  # teammate position and velocity
                1 +  # shipdistance
                #player 2
                4 +  # position and velocity
                3 +  # items
                4 +  # teammate position and velocity
                1,   # shipdistance
            ), 
        """
        if state == "":
            return np.zeros((15 + 4 + 3 + 4 + 1 + 4 + 3 + 4 + 1))

        state = json.loads(state) 
        
        orderlist = self.paddedOrderList(state[0]["OrderList"])
        
        state = orderlist + [ 
                state[0]["X"], state[0]["Y"], state[0]["VelocityX"], state[0]["VelocityX"],
                state[0]["Items"][0], state[0]["Items"][1], state[0]["Items"][2],
                state[0]["TeammateX"], state[0]["TeammateY"], state[0]["TeammateVelocityX"], state[0]["TeammateVelocityX"],
                state[0]["ShipDistance"],
                state[1]["X"], state[1]["Y"], state[1]["VelocityX"], state[1]["VelocityX"],
                state[1]["Items"][0], state[1]["Items"][1], state[1]["Items"][2],
                state[1]["TeammateX"], state[1]["TeammateY"], state[1]["TeammateVelocityX"], state[1]["TeammateVelocityX"],
                state[1]["ShipDistance"]
                ]
        
        state = np.array(state, dtype=np.float32)

        return state
    

    def paddedOrderList(self, orderList):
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

            "move2": Discrete(5),  # [none, up, down, left, right]
            "inventory2": Discrete(3),  # [none, left, right]
            # for these 0 = no action, 1 = action (the specified one)
            "Dash2": Discrete(2),    
            "PickUpItem2": Discrete(2),    
            "DropItem2": Discrete(2),     
            "UsePowerUp2": Discrete(2)
        """
        action = action.tolist() 
        # convert multidiscrete into two actions
        action1 = {
            "move": action[0],  # Player 1 move
            "inventory": action[1],  # Player 1 inventory
            "Dash": action[2],  # Player 1 Dash
            "PickUpItem": action[3],  # Player 1 PickupItem
            "DropItem": action[4],  # Player 1 DropItem
            "UsePowerUp": action[5],  # Player 1 UsePowerUp
        }
        action2 = {
            "move": action[6],  # Player 2 move
            "inventory": action[7],  # Player 2 inventory
            "Dash": action[8],  # Player 2 Dash
            "PickUpItem": action[9],  # Player 2 PickupItem
            "DropItem": action[10],  # Player 2 DropItem
            "UsePowerUp": action[11],  # Player 2 UsePowerUp
        }

        action1 = self.expandAction(action1)
        action2 = self.expandAction(action2)

        return action1, action2
    
    def expandAction(self, action):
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



from stable_baselines3 import PPO

if __name__ == "__main__":
    trainmodel = False
    # Initialize environment
    env = MonoGameEnv()

    if trainmodel:
        # Initialize PPO model with the environment
        # model = PPO("MlpPolicy", env, verbose=1)
        model = PPO.load("ppo_monogame_model", env)


        # Train the model
        model.learn(total_timesteps=200_000)

        # Optionally: save the trained model
        model.save("ppo_monogame_model")

        # Test the trained model
        obs = env.reset()
        done = False
        total_reward = 0
        while not done:
            action = model.predict(obs, deterministic=True)
            obs, reward, done, info = env.step(action)
            total_reward += reward
            print(f"Step -> Action: {action}, Reward: {reward}, Done: {done}")

        print(f"Total reward: {total_reward}")

    else:
        model = PPO.load("ppo_monogame_model")

        # Test the trained model
        obs, metadata = env.reset()
        done = False
        total_reward = 0
        while not done:
            action, other = model.predict(obs, deterministic=True)
            print(action)
            obs, reward, done, info, other = env.step(action)
            total_reward += reward
            print(f"Step -> Action: {action}, Reward: {reward}, Done: {done}")

        print(f"Total reward: {total_reward}")

    """
    else:
        # obs = env.reset()

        done = False
        total_reward = 0

        while not done:
            action = env.action_space.sample()

            state, reward, done, _ = env.step(action)
            total_reward += reward
            print(f"Step -> Action: {action}, Reward: {reward}, Done: {done}")

        print(f"Total reward: {total_reward}")
    """
    env.close()