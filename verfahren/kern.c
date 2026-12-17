/* Mountain Master, schwere Rechnungen. Bauen: gcc -O3 -march=native -fopenmp -shared -fPIC -o kern.so kern.c -lm
   felder():      zerlegt ein Raster (Gelaende von oben oder Wand von vorn) in Felder. Jeder gueltige Punkt bekommt genau ein Feld.
   steinschlag(): laesst Steine aus steilem Fels bergab laufen und zaehlt, wo sie durchkommen (Formel aus referenz/rechnung/stein.py). */
#include <stdlib.h>
#include <string.h>
#include <math.h>
#include <stdint.h>

typedef struct { float x,y,z,nx,ny,nz,s; int kl; double sx,sy,sz,snx,sny,snz; int n; int pi,pj; } Kern;

static inline float dist(const Kern*k,float x,float y,float z,float nx,float ny,float nz,float wn){
  float dx=x-k->x,dy=y-k->y,dz=z-k->z; float d=sqrtf(dx*dx+dy*dy+dz*dz)/k->s;
  float c=nx*k->nx+ny*k->ny+nz*k->nz; return d+wn*(1.f-c);
}

/* X,Y,Z Ort je Punkt, N* Flaechenrichtung, kl Klasse (0 = kein Feld, z. B. Luft), S Zielgroesse in m, lab Ausgabe (-1 = keins).
   schritt0 kleinster Kernabstand in Punkten, wn Gewicht der Flaechenrichtung, minpix kleinstes Feld. Rueckgabe Zahl der Felder. */
int felder(int h,int w,const float*X,const float*Y,const float*Z,const float*NX,const float*NY,const float*NZ,
           const int32_t*kl,const float*S,const float*pix,int32_t*lab,int schritt0,float wn,int iters,int minpix){
  long n=(long)h*w; Kern*K=NULL; int nk=0,cap=0;
  for(long i=0;i<n;i++) lab[i]=-1;
  /* Kerne auf einem Gitter, dessen Weite sich in Zweierschritten der Zielgroesse anpasst */
  for(int i=schritt0/2;i<h;i+=schritt0) for(int j=schritt0/2;j<w;j+=schritt0){
    long p=(long)i*w+j; if(!kl[p]) continue;
    float want=S[p]/pix[p]; int st=schritt0; while(st*2<=want && st<4096) st*=2;
    if(((i-schritt0/2)%st)||((j-schritt0/2)%st)) continue;
    if(nk==cap){cap=cap?cap*2:4096;K=realloc(K,sizeof(Kern)*cap);}
    Kern*k=&K[nk++]; k->x=X[p];k->y=Y[p];k->z=Z[p];k->nx=NX[p];k->ny=NY[p];k->nz=NZ[p];k->s=S[p];k->kl=kl[p];k->pi=i;k->pj=j;
  }
  float*best=malloc(sizeof(float)*n);
  for(int it=0;it<iters;it++){
    for(long i=0;i<n;i++) best[i]=1e30f;
    for(int c=0;c<nk;c++){ Kern*k=&K[c];
      int r=(int)(2.2f*k->s/ (pix[(long)k->pi*w+k->pj]>0?pix[(long)k->pi*w+k->pj]:1.f))+2; if(r>600) r=600;
      int i0=k->pi-r<0?0:k->pi-r,i1=k->pi+r>=h?h-1:k->pi+r,j0=k->pj-r<0?0:k->pj-r,j1=k->pj+r>=w?w-1:k->pj+r;
      for(int i=i0;i<=i1;i++) for(int j=j0;j<=j1;j++){ long p=(long)i*w+j; if(kl[p]!=k->kl) continue;
        float d=dist(k,X[p],Y[p],Z[p],NX[p],NY[p],NZ[p],wn); if(d<best[p]&&d<2.2f){best[p]=d;lab[p]=c;} }
    }
    for(int c=0;c<nk;c++){K[c].sx=K[c].sy=K[c].sz=K[c].snx=K[c].sny=K[c].snz=0;K[c].n=0;}
    double *si=calloc(nk,sizeof(double)),*sj=calloc(nk,sizeof(double));
    for(int i=0;i<h;i++) for(int j=0;j<w;j++){ long p=(long)i*w+j; int c=lab[p]; if(c<0) continue; Kern*k=&K[c];
      k->sx+=X[p];k->sy+=Y[p];k->sz+=Z[p];k->snx+=NX[p];k->sny+=NY[p];k->snz+=NZ[p];k->n++;si[c]+=i;sj[c]+=j; }
    for(int c=0;c<nk;c++){ Kern*k=&K[c]; if(!k->n) continue; double m=1.0/k->n;
      k->x=k->sx*m;k->y=k->sy*m;k->z=k->sz*m; double l=sqrt(k->snx*k->snx+k->sny*k->sny+k->snz*k->snz)+1e-9;
      k->nx=k->snx/l;k->ny=k->sny/l;k->nz=k->snz/l;k->pi=(int)(si[c]*m);k->pj=(int)(sj[c]*m); }
    free(si);free(sj);
  }
  free(best);free(K);
  /* Zusammenhang: jedes zusammenhaengende Stueck gleicher Nummer und Klasse wird ein Feld. Punkte ohne Kern wachsen zu Stuecken bis Zielgroesse. */
  int32_t*neu=malloc(sizeof(int32_t)*n); for(long i=0;i<n;i++) neu[i]=-1;
  long*q=malloc(sizeof(long)*n); int nf=0; const int di[4]={-1,1,0,0},dj[4]={0,0,-1,1};
  int cs=0,cc=0; int*cnt=NULL;
  for(long p0=0;p0<n;p0++){ if(!kl[p0]||neu[p0]>=0) continue;
    long a=0,b=0; q[b++]=p0; neu[p0]=nf; int l0=lab[p0]; float x0=X[p0],y0=Y[p0],z0=Z[p0],r=S[p0]*0.55f;
    while(a<b){ long p=q[a++]; int i=p/w,j=p%w;
      for(int d=0;d<4;d++){ int ii=i+di[d],jj=j+dj[d]; if(ii<0||jj<0||ii>=h||jj>=w) continue; long t=(long)ii*w+jj;
        if(neu[t]>=0||kl[t]!=kl[p0]) continue;
        if(l0>=0){ if(lab[t]!=l0) continue; }
        else { if(lab[t]>=0) continue; float dx=X[t]-x0,dy=Y[t]-y0,dz=Z[t]-z0; if(dx*dx+dy*dy+dz*dz>r*r) continue; }
        neu[t]=nf; q[b++]=t; } }
    if(nf==cs){cs=cs?cs*2:65536;cnt=realloc(cnt,sizeof(int)*cs);} cnt[nf]=(int)b; nf++; (void)cc;
  }
  /* zu kleine Stuecke an den Nachbarn gleicher Klasse mit der laengsten gemeinsamen Grenze haengen (mehrere Durchgaenge) */
  int32_t*ziel=malloc(sizeof(int32_t)*nf);
  for(int runde=0;runde<3;runde++){
    for(int f=0;f<nf;f++) ziel[f]=f;
    int geaendert=0;
    /* fuer jedes kleine Feld den ersten passenden Nachbarn nehmen, der groesser ist */
    for(int i=0;i<h;i++) for(int j=0;j<w;j++){ long p=(long)i*w+j; int f=neu[p]; if(f<0||cnt[f]>=minpix||ziel[f]!=f) continue;
      for(int d=0;d<4;d++){ int ii=i+di[d],jj=j+dj[d]; if(ii<0||jj<0||ii>=h||jj>=w) continue; long t=(long)ii*w+jj; int g=neu[t];
        if(g<0||g==f||kl[t]!=kl[p]) continue; if(cnt[g]>=cnt[f]){ziel[f]=g;geaendert=1;break;} } }
    if(!geaendert) break;
    for(int f=0;f<nf;f++){ int g=f,s=0; while(ziel[g]!=g&&s++<50) g=ziel[g]; ziel[f]=g; }
    for(int f=0;f<nf;f++) if(ziel[f]!=f){cnt[ziel[f]]+=cnt[f];cnt[f]=0;}
    for(long p=0;p<n;p++) if(neu[p]>=0) neu[p]=ziel[neu[p]];
  }
  /* dicht nummerieren */
  int m=0; for(int f=0;f<nf;f++) ziel[f]=cnt[f]>0?m++:-1;
  for(long p=0;p<n;p++) lab[p]=neu[p]>=0?ziel[neu[p]]:-1;
  free(neu);free(q);free(cnt);free(ziel); return m;
}

static inline uint32_t zufall(uint32_t*s){ uint32_t x=*s; x^=x<<13; x^=x>>17; x^=x<<5; return *s=x; }

/* z Hoehen, res Gitterweite, gew Gewicht der Quelle je Punkt (0 = keine), R Ausgabe (Last je Punkt), W Steine je Quelle */
void steinschlag(int h,int w,const float*z,float res,const float*gew,float*R,int W,uint32_t saat){
  long n=(long)h*w; memset(R,0,sizeof(float)*n);
  const int di[8]={-1,-1,-1,0,0,1,1,1},dj[8]={-1,0,1,-1,1,-1,0,1}; const float ln[8]={1.414f,1,1.414f,1,1,1.414f,1,1.414f};
  uint32_t s=saat?saat:1;
  for(long p0=0;p0<n;p0++){ if(gew[p0]<=0) continue;
    for(int k=0;k<W;k++){ long cur=p0; float v2=25.f; int prev=-1; float g0=gew[p0]/W;
      for(int it=0;it<600;it++){ int i=cur/w,j=cur%w; if(i<2||j<2||i>h-3||j>w-3||v2<=9.f) break;
        float pr[8],sum=0; for(int d=0;d<8;d++){ long t=(long)(i+di[d])*w+(j+dj[d]); float g=(z[cur]-z[t])/(ln[d]*res);
          float bon=0; if(prev>=0){int a=abs(d-prev); if(a>2)a=2; bon=.25f*(1.f-a/2.f);} float q=g+bon; q=q>0?q*q*q:0; pr[d]=q+1e-12f; sum+=pr[d]; }
        float u=(zufall(&s)>>8)*(1.f/16777216.f)*sum,acc=0; int d=0; for(;d<7;d++){acc+=pr[d]; if(acc>u) break;}
        long t=(long)(i+di[d])*w+(j+dj[d]); float l=ln[d]*res;
        v2=(v2+2*9.81f*(z[cur]-z[t]-.58f*l))*expf(-2*l/900.f); if(v2>2500.f) v2=2500.f;
        cur=t; prev=d; if(v2>9.f) R[cur]+=g0; }
    } }
}

/* Jedes zusammenhaengende Stueck gleicher Nummer bekommt eine eigene, dichte Nummer. lab wird ueberschrieben, -1 bleibt. Rueckgabe Zahl der Felder. */
int zusammenhang(int h,int w,int32_t*lab){
  long n=(long)h*w; int32_t*neu=malloc(sizeof(int32_t)*n); long*q=malloc(sizeof(long)*n); int nf=0; const int di[4]={-1,1,0,0},dj[4]={0,0,-1,1};
  for(long i=0;i<n;i++) neu[i]=-1;
  for(long p0=0;p0<n;p0++){ if(lab[p0]<0||neu[p0]>=0) continue; long a=0,b=0; q[b++]=p0; neu[p0]=nf; int l0=lab[p0];
    while(a<b){ long p=q[a++]; int i=p/w,j=p%w; for(int d=0;d<4;d++){ int ii=i+di[d],jj=j+dj[d]; if(ii<0||jj<0||ii>=h||jj>=w) continue; long t=(long)ii*w+jj; if(neu[t]<0&&lab[t]==l0){neu[t]=nf;q[b++]=t;} } }
    nf++; }
  memcpy(lab,neu,sizeof(int32_t)*n); free(neu); free(q); return nf;
}

/* tiefster und hoechster Wert je Feld (lab<0 zaehlt nicht) */
void spanne(long n,const int*lab,const float*a,const float*b,double*lo,double*hi){
    for(long i=0;i<n;i++){int l=lab[i];if(l<0)continue;if(a[i]<lo[l])lo[l]=a[i];if(b[i]>hi[l])hi[l]=b[i];}
}
