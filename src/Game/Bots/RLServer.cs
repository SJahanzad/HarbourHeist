using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Newtonsoft.Json; // Add via NuGet


/*
On the C# side, you'd return something like:

json
Copy
Edit
{
  "state": [agent.x, agent.y, agent.vx, agent.vy, distanceToGoal],
  "reward": 0.2,
  "done": false
}
That matches:

python
Copy
Edit
observation_space = gym.spaces.Box(
    low=-np.inf, high=np.inf, shape=(5,), dtype=np.float32
)
So your C# method ToVector() should look like:

csharp
Copy
Edit
public float[] ToVector()
{
    return new float[] {
        player.Position.X,
        player.Position.Y,
        player.Velocity.X,
        player.Velocity.Y,
        Vector2.Distance(player.Position, goal.Position)
    };
}
*/
namespace GameLab
{
    public class RLServer
    {
        private TcpListener _server;
        private TcpClient _client;
        private NetworkStream _stream;
        private Player[] _players;
        private RewardCalculator[] _rewards;
        public bool Connected;

        public RLServer(int port, Player[] players)
        {
            _players = players;
            InitRewardCalc();

            _server = new TcpListener(IPAddress.Any, port);
            _server.Start();
            // Console.WriteLine("Waiting for agent...");
            _client = _server.AcceptTcpClient();
            _stream = _client.GetStream();
            // Console.WriteLine("Agent connected!");
            Connected = true;
        }

        private void InitRewardCalc() {
            _rewards = new RewardCalculator[_players.Length];
            for(int i = 0; i < _players.Length; i++) {
                _rewards[i] = new RewardCalculator(_players[i]);
            }
        }

        public float GetCumulativeReward(GameState gameState) {
            float cumulativeReward = 0f;
            foreach(var reward in _rewards) {
                cumulativeReward += reward.CalculateReward(gameState);
            }
            return cumulativeReward/_rewards.Length;
        }

        public string Receive()
        {
            byte[] buffer = new byte[1024];
            int readBytes = _stream.Read(buffer, 0, buffer.Length);
            return Encoding.UTF8.GetString(buffer, 0, readBytes);
        }

        public void Send(string message)
        {
            byte[] buffer = Encoding.UTF8.GetBytes(message);
            _stream.Write(buffer, 0, buffer.Length);
        }

        public void Close()
        {
            _stream.Close();
            _client.Close();
            _server.Stop();
        }

        public BotState GetBotStateForPlayer(Player player) {
            return player.CreateBotState();
        }

        public void UpdateBotMovement(GameState gameState) {
            string input = Receive();
            Console.WriteLine(input);
            while(input.Contains("reset") || input == "" || input == null) {
                var response = new RLResponse
                {
                    state = "",
                    reward = 0f,
                    done = false
                };
                string json = JsonConvert.SerializeObject(response);
                Send(json);
                input = Receive();
                Console.WriteLine(input);
            }
            Dictionary<string, BotResponse> botActions = 
                JsonConvert.DeserializeObject<Dictionary<string, BotResponse>>(input);
            Console.WriteLine($"input: {input}");
            BotResponse botResponse1 = botActions["action1"];
            BotResponse botResponse2 = botActions["action2"];
            AllPlayerInput.AcceptBotResponses(botResponse1, botResponse2);
            // TODO: fix this
            _players[0].AcceptBotResponse(botResponse1);
            _rewards[0].UpdateInputs(botResponse1);
            _players[1].AcceptBotResponse(botResponse2);
            _rewards[1].UpdateInputs(botResponse2);
        }
        public void SendBotStates(GameState gameState) {
            bool doneCondition = gameState == GameState.GameOver;
            string states = "";
            if(gameState == GameState.InGame) {
                BotState botState1 = GetBotStateForPlayer(_players[0]);
                _rewards[0].UpdateState(botState1);
                BotState botState2 = GetBotStateForPlayer(_players[1]);
                _rewards[1].UpdateState(botState2);
                states = JsonConvert.SerializeObject(new[] { botState1, botState2 });
            } else {
                states = "";
            }
            var response = new RLResponse
            {
                state = states,
                reward = GetCumulativeReward(gameState),
                done = doneCondition
            };
            string json = JsonConvert.SerializeObject(response);
            Send(json);
        }
    }

    public class RLResponse
    {
        public string state { get; set; }
        public float reward { get; set; }
        public bool done { get; set; }
    }
}