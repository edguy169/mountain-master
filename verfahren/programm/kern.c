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

/* Lawinen (P101), Eisschlag (P102) und abbrechende Wechten (P114): Teilchen laufen je Zone bergab, Schwung und Bremsen nach Perla
   (wie referenz/rechnung/gelaende.py fall). Gitter C Meter. Zone i hat die Zellen zc[zs[i]..zs[i+1]).
   N    (nl mal h mal w, darf 0 sein) zaehlt je Stufe, wie viele verschiedene Zonen eine Zelle treffen
   RI   Bitmaske der Himmelsrichtungen der Zonen (zbit je Zone), darf 0 sein
   S    (darf 0 sein) Summe zgew je Zone mal Anteil der Teilchen, die durch die Zelle laufen (nur Stufe 0)
   zwand je Zone 1, wenn ein Teilchen der Stufe wl ueber eine Zelle mit wand laeuft
   TA   (darf 0 sein) je Stufe der Tangens des Paerchenwinkels (alpha, referenz/rechnung/gelaende.py ALPHA): faellt die Linie vom
        Startpunkt des Teilchens zur jetzigen Zelle flacher als alpha, bleibt die Lawine dieser Stufe liegen (Schritt 4c, A18)
   kmin eine Zone trifft eine Zelle erst, wenn mindestens kmin ihrer Teilchen dort durchlaufen (1 wie bisher); die aeussersten
        Teilchen der Zufallswege zaehlen so nicht als Lawine (Schritt 4c, A18) */
void faelle(int h,int w,const float*z,float C,int nz,const long*zs,const int*zc,int np_,int nl,const float*MU,const float*MD,
            uint16_t*N,const uint8_t*zbit,uint8_t*RI,const float*zgew,float*S,const uint8_t*wand,uint8_t*zwand,int wl,uint32_t saat,const float*TA,int kmin,const float*BR,const float*BZ){
  /* BZ (darf 0 sein) für Eisschlag je Abbruch die Breite zu jeder Seite statt BR[0] (KARTEN-S 8). */
  /* BR (darf 0 sein) je Stufe, wie viele Meter eine Lawine zu jeder Seite neben dem Weg ihrer Teilchen noch trifft (EICHEN-J).
     Verbreitert wird erst, wenn alle Teilchen einer Zone gelaufen sind, und nur von ihrem Weg aus, nie vom neuen Rand. */
  int32_t*kern_=0,*breit=0; long nk=0,platz=0; float*se=0;
  if(N&&BR){ breit=(int32_t*)calloc((size_t)nl*h*w,sizeof(int32_t)); platz=(long)h*w; kern_=(int32_t*)malloc(platz*sizeof(int32_t)); }
  if(S&&((BR&&BR[0]>0)||BZ)) se=(float*)calloc((size_t)h*w,sizeof(float));
/* Eine Zelle gehoert zum Weg der Zone: ohne BR gleich gezaehlt, sonst gemerkt */
#define TRIFF(o) { if(!breit){ if(N[o]<65535) N[o]++; } else { if(nk>=platz){ platz*=2; kern_=(int32_t*)realloc(kern_,platz*sizeof(int32_t)); } kern_[nk++]=(int32_t)(o); } }
  long n=(long)h*w; int32_t*st=N?(int32_t*)calloc((size_t)nl*n,sizeof(int32_t)):0; uint8_t*ct=(N&&kmin>1)?(uint8_t*)calloc((size_t)nl*n,1):0; if(kmin>255) kmin=255;
  const int di[8]={-1,-1,-1,0,0,1,1,1},dj[8]={-1,0,1,-1,1,-1,0,1}; const float ln[8]={1.414f,1,1.414f,1,1,1.414f,1,1.414f};
  uint32_t s=saat?saat:1; if(nl>4) nl=4;
  for(int zi=0;zi<nz;zi++){ long a=zs[zi],b=zs[zi+1]; if(b<=a) continue;
    if(N) for(long q=a;q<b;q++){ long c=zc[q]; for(int L=0;L<nl;L++) if(st[L*n+c]!=zi+1){ st[L*n+c]=zi+1; if(N[L*n+c]<65535) N[L*n+c]++; } if(RI&&zbit) RI[c]|=zbit[zi]; }
    for(int p=0;p<np_;p++){ long cur=zc[a+zufall(&s)%(uint32_t)(b-a)]; float v2[4]={25,25,25,25}; int al[4]={1,1,1,1},prev=-1; const long c0=cur; const float z0_=z[c0];
      for(int it=0;it<500;it++){ int any=0; for(int L=0;L<nl;L++) any|=al[L]; if(!any) break;
        int i=cur/w,j=cur%w; if(i<2||j<2||i>h-3||j>w-3) break;
        float pr[8],sum=0; for(int d=0;d<8;d++){ long t=(long)(i+di[d])*w+(j+dj[d]); float g=(z[cur]-z[t])/(ln[d]*C);
          float bon=0; if(prev>=0){int e=abs(d-prev); if(e>2)e=2; bon=.18f*(1.f-e/2.f);} float q=g+bon; q=q>0?q*q*q:0; pr[d]=q+1e-12f; sum+=pr[d]; }
        float u=(zufall(&s)>>8)*(1.f/16777216.f)*sum,acc=0; int d=0; for(;d<7;d++){acc+=pr[d]; if(acc>u) break;}
        long t=(long)(i+di[d])*w+(j+dj[d]); float l=ln[d]*C,dz=z[cur]-z[t];
        for(int L=0;L<nl;L++){ v2[L]=(v2[L]+2*9.81f*(dz-MU[L]*l))*expf(-2*l/MD[L]); if(!(v2[L]>4.f)) al[L]=0; }
        if(TA){ float hd=C*hypotf((float)(t/w-c0/w),(float)(t%w-c0%w)); if(hd>2*C) for(int L=0;L<nl;L++) if(z0_-z[t]<TA[L]*hd) al[L]=0; }
        cur=t; prev=d;
        for(int L=0;L<nl;L++) if(al[L]&&N){ long o=L*n+cur;
          if(!ct){ if(st[o]!=zi+1){ st[o]=zi+1; TRIFF(o) } }
          else{ if(st[o]!=zi+1&&st[o]!=-(zi+1)){ st[o]=-(zi+1); ct[o]=0; } if(st[o]==-(zi+1)&&++ct[o]>=kmin){ st[o]=zi+1; TRIFF(o) } } }
        if(al[0]&&S&&zgew){ if(!se) S[cur]+=zgew[zi]/np_; else { float B_=BZ?BZ[zi]:BR[0]; int r=(int)(B_/C+.5f),ci=cur/w,cj=cur%w; float m=(float)((long)zi*np_+p+1);
          for(int y=-r;y<=r;y++) for(int x=-r;x<=r;x++){ int a_=ci+y,b_=cj+x; if(a_<0||b_<0||a_>=h||b_>=w||(y*y+x*x)*C*C>B_*B_+1) continue; long o=(long)a_*w+b_; if(se[o]!=m){ se[o]=m; S[o]+=zgew[zi]/np_; } } } }
        if(RI&&zbit&&al[nl>2?2:nl-1]) RI[cur]|=zbit[zi];
        if(wand&&zwand&&al[wl<nl?wl:nl-1]&&wand[cur]) zwand[zi]=1; }
    }
    for(long k=0;k<nk;k++){ int L=(int)(kern_[k]/n); long c=kern_[k]%n; int r=(int)(BR[L]/C+.5f),ci=(int)(c/w),cj=(int)(c%w);
      for(int y=-r;y<=r;y++) for(int x=-r;x<=r;x++){ int a_=ci+y,b_=cj+x; if(a_<0||b_<0||a_>=h||b_>=w||(r&&(y*y+x*x)*C*C>BR[L]*BR[L]+1)) continue;
        long z_=(long)a_*w+b_,o=L*n+z_; if(breit[o]!=zi+1){ breit[o]=zi+1; if(N[o]<65535) N[o]++; if(RI&&zbit&&L==(nl>2?2:nl-1)) RI[z_]|=zbit[zi]; } } }
    nk=0; }
  if(st) free(st); if(ct) free(ct); if(kern_) free(kern_); if(breit) free(breit); if(se) free(se);
#undef TRIFF
}

/* Eisschlag je Abbruch (P102, KARTEN-S 9). Jede Zone bricht zgew mal am Tag, und jeder Abbruch hat eine von nk Groessen.
   Je Zone zi und Groesse k: GE Anteil an allen Abbruechen mal Korrektur fuer die Breite, TA wie flach die Linie vom Abbruch hoechstens
   sein darf, RA wie viele Zellen zu jeder Seite getroffen werden. Die Groessen stehen aufsteigend, die groesste laeuft am weitesten.
   S: Treffer je Tag und Zelle. SG (darf 0 sein): dasselbe nur fuer Groessen ab gross. */
void eisfall(int h,int w,const float*z,float C,int nz,const long*zs,const int*zc,int np_,float MU,float MD,const float*zgew,int nk,
             const float*GE,const float*TA,const int*RA,int gross,float*S,float*SG,uint32_t saat){
  const int di[8]={-1,-1,-1,0,0,1,1,1},dj[8]={-1,0,1,-1,1,-1,0,1}; const float ln[8]={1.414f,1,1.414f,1,1,1.414f,1,1.414f};
  long n=(long)h*w; int32_t*se=(int32_t*)calloc((size_t)nk*n,sizeof(int32_t)); int32_t marke=0; uint32_t s=saat?saat:1;
  for(int zi=0;zi<nz;zi++){ long a=zs[zi],b=zs[zi+1]; if(b<=a) continue; const float*ge=GE+(long)zi*nk,*ta=TA+(long)zi*nk; const int*ra=RA+(long)zi*nk;
    for(int p=0;p<np_;p++){ marke++; long cur=zc[a+zufall(&s)%(uint32_t)(b-a)]; const long c0=cur; const float z0=z[c0]; float v2=25; int prev=-1,ab=0;      /* ab: kleinste Groesse, die noch laeuft */
      for(int it=0;it<500&&ab<nk;it++){ int i=cur/w,j=cur%w; if(i<2||j<2||i>h-3||j>w-3) break;
        float pr[8],sum=0; for(int d=0;d<8;d++){ long t=(long)(i+di[d])*w+(j+dj[d]); float g=(z[cur]-z[t])/(ln[d]*C),bon=0;
          if(prev>=0){int e=abs(d-prev); if(e>2)e=2; bon=.18f*(1.f-e/2.f);} float q=g+bon; q=q>0?q*q*q:0; pr[d]=q+1e-12f; sum+=pr[d]; }
        float u=(zufall(&s)>>8)*(1.f/16777216.f)*sum,acc=0; int d=0; for(;d<7;d++){acc+=pr[d]; if(acc>u) break;}
        long t=(long)(i+di[d])*w+(j+dj[d]); float l=ln[d]*C; v2=(v2+2*9.81f*(z[cur]-z[t]-MU*l))*expf(-2*l/MD); if(!(v2>4.f)) break;
        float hd=C*hypotf((float)(t/w-c0/w),(float)(t%w-c0%w)); if(hd>2*C) while(ab<nk&&z0-z[t]<ta[ab]*hd) ab++;
        cur=t; prev=d; int ci=cur/w,cj=cur%w;
        for(int k=ab;k<nk;k++){ int r=ra[k]; float g=zgew[zi]*ge[k]/np_; int32_t*sk=se+(long)k*n;
          for(int y=-r;y<=r;y++) for(int x=-r;x<=r;x++){ int a_=ci+y,b_=cj+x; if(a_<0||b_<0||a_>=h||b_>=w||y*y+x*x>r*r) continue;
            long o=(long)a_*w+b_; if(sk[o]!=marke){ sk[o]=marke; S[o]+=g; if(SG&&k>=gross) SG[o]+=g; } } } } } }
  free(se);
}

/* Schartenhoehe aller Gipfel eines Rasters (P215). o: Zellen von oben nach unten sortiert. prom: Hoehe ueber der Scharte zum
   naechsten hoeheren Gipfel (0 fuer Zellen, die kein Gipfel sind), eltern: dessen Zelle (-1 beim hoechsten). */
static int pfind(int*el,int a){while(el[a]!=a){el[a]=el[el[a]];a=el[a];}return a;}
void prominenz(int h,int w,const float*z,const int*o,float*prom,int*eltern){
    long n=(long)h*w;int*el=(int*)malloc(n*sizeof(int)),*gip=(int*)malloc(n*sizeof(int));
    for(long i=0;i<n;i++){el[i]=-1;prom[i]=0;eltern[i]=-1;}
    for(long k=0;k<n;k++){
        int i=o[k],r=i/w,c=i%w;el[i]=i;gip[i]=i;
        for(int d=0;d<8;d++){
            int rr=r+(d==0||d==4||d==5?-1:(d==1||d==6||d==7?1:0)),cc=c+(d==2||d==4||d==6?-1:(d==3||d==5||d==7?1:0));
            if(rr<0||cc<0||rr>=h||cc>=w)continue;
            int j=rr*w+cc;if(el[j]<0)continue;
            int a=pfind(el,i),b=pfind(el,j);if(a==b)continue;
            int ga=gip[a],gb=gip[b];
            if(z[ga]<z[gb]){int t=a;a=b;b=t;t=ga;ga=gb;gb=t;}
            float p=z[gb]-z[i];
            if(gb!=i&&p>prom[gb]){prom[gb]=p;eltern[gb]=ga;}
            el[b]=a;
        }
    }
    free(el);free(gip);
}
