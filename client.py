import socket;

HOST = "127.0.0.1"
PORT = 6969

with socket.socket(socket.AF_INET, socket.SOCK_STREAM) as s:
    s.connect((HOST, PORT))
    while True:
        inp = input("Give message: ")
        s.send(inp.encode())
        buffer = s.recv(2048)
        print(f"Recieved message: {buffer.decode()}")