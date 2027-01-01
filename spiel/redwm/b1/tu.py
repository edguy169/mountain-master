import sys,socket
c=sys.argv[2] if len(sys.argv)>2 else sys.stdin.read()
s=socket.create_connection(('127.0.0.1',int(sys.argv[1])));b=c.encode();s.sendall(str(len(b)).encode()+b'\n'+b)
while d:=s.recv(65536):sys.stdout.write(d.decode(errors='replace'))
