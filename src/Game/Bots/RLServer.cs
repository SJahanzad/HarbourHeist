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

public class RLServer
{
    private TcpListener server;
    private TcpClient client;
    private NetworkStream stream;
    public bool Connected;

    public RLServer(int port)
    {
        server = new TcpListener(IPAddress.Any, port);
        server.Start();
        // Console.WriteLine("Waiting for agent...");
        client = server.AcceptTcpClient();
        stream = client.GetStream();
        // Console.WriteLine("Agent connected!");
        Connected = true;
    }

    public string Receive()
    {
        byte[] buffer = new byte[1024];
        int readBytes = stream.Read(buffer, 0, buffer.Length);
        return Encoding.UTF8.GetString(buffer, 0, readBytes);
    }

    public void Send(string message)
    {
        byte[] buffer = Encoding.UTF8.GetBytes(message);
        stream.Write(buffer, 0, buffer.Length);
    }

    public void Close()
    {
        stream.Close();
        client.Close();
        server.Stop();
    }
}

public class RLResponse
{
    public float[] state { get; set; }
    public float reward { get; set; }
    public bool done { get; set; }
}
