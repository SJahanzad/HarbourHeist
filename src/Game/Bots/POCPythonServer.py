import socket
import json

sock = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
sock.connect(("localhost", 1337))

print("Connected!")

# Send a fake action
message = json.dumps({ "action": 1 }).encode("utf-8")
sock.sendall(message)

# Receive the response
data = sock.recv(1024).decode("utf-8")
response = json.loads(data)

print("Received from game:", response)

sock.close()