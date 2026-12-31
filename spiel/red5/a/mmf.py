"""felder.mmf wie im Spiel auspacken (Daten/Packung.cs): gzip, Kopf MMF1, je Spalte Byte-Ebenen."""
import json,gzip,struct,array
T={'f4':'f','i4':'i','u4':'I','u2':'H','i2':'h','u1':'B','i1':'b'}
def felder(d):
    f=json.load(open(d+'/felder.json'));b=open(d+'/felder.mmf','rb').read()
    if b[:2]==b'\x1f\x8b':b=gzip.decompress(b)
    assert b[:4]==b'MMF1';n=struct.unpack_from('<i',b,4)[0];o=8;S={}
    for s in f['spalten']:
        k=array.array(T[s['typ']]).itemsize;roh=bytearray(n*k)
        for e in range(k):roh[e::k]=b[o+e*n:o+(e+1)*n]
        a=array.array(T[s['typ']]);a.frombytes(bytes(roh));S[s['name']]=a;o+=n*k
    return f,n,S
