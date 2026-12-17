"""Kleiner Server zum Ausprobieren: python3 ansicht/server.py [Port]. Liefert ansicht/ aus und /massive aus ../massive."""
import http.server,os,sys
H=os.path.dirname(os.path.abspath(__file__))
class S(http.server.SimpleHTTPRequestHandler):
    def translate_path(s,p):
        p=p.split('?')[0].split('#')[0]
        return os.path.join(H,'..',p.lstrip('/')) if p.startswith('/massive/') else os.path.join(H,p.lstrip('/'))
    def log_message(s,*a):pass
if __name__=='__main__':http.server.ThreadingHTTPServer(('127.0.0.1',int(sys.argv[1]) if len(sys.argv)>1 else 8765),S).serve_forever()
