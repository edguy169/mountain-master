"""Kopf aus dem freien Grundkörper von MakeHuman (CC0) zusammensetzen"""
import numpy as np,os,pickle
R='/home/claude/kopf/mh/makehuman/data/'
def lade():
    c='/home/claude/kopf/base.pkl'
    if os.path.exists(c):return pickle.load(open(c,'rb'))
    V=[];F={};g=None
    for l in open(R+'3dobjs/base.obj'):
        p=l.split()
        if not p:continue
        if p[0]=='v':V.append([float(x) for x in p[1:4]])
        elif p[0]=='g':g=p[1]
        elif p[0]=='f':F.setdefault(g,[]).append([int(x.split('/')[0])-1 for x in p[1:]])
    d=(np.array(V),F);pickle.dump(d,open(c,'wb'));return d
T={}
def ziel(n):
    if n not in T:
        i=[];d=[]
        for l in open(R+'targets/'+n+'.target'):
            if l[0]=='#' or not l.strip():continue
            p=l.split();i.append(int(p[0]));d.append([float(x) for x in p[1:4]])
        T[n]=(np.array(i,int),np.array(d).reshape(-1,3))
    return T[n]
def kopf(w):
    V,F=lade();V=V.copy()
    for n,g in w.items():
        if abs(g)<1e-4:continue
        i,d=ziel(n);V[i]+=d*g
    return V,F
