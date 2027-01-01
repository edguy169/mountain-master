"""Schickt Python-Befehle an treiber.py:  python3 kl.py <Arbeitsordner> < befehle.py"""
import socket,sys
s=socket.socket(socket.AF_UNIX);s.connect(sys.argv[1]+'/sock');s.sendall(sys.stdin.buffer.read());s.shutdown(socket.SHUT_WR)
while d:=s.recv(65536):sys.stdout.buffer.write(d)
