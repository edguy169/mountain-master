// Deflate mitten im Strom aufnehmen: Bitanfang eines dynamischen Blocks suchen, dann entpacken. Unbekannte Bytes (Bezug vor den Anfang) = 256
#include <stdint.h>
#include <string.h>
#include <stdlib.h>
typedef struct{const uint8_t*b;int64_t n,p;}B; // p in Bits
static inline uint32_t gb(B*s,int k){uint64_t v=0;int64_t q=s->p>>3;if(q+8<=s->n)memcpy(&v,s->b+q,8);else for(int i=0;i<8&&q+i<s->n;i++)v|=(uint64_t)s->b[q+i]<<(8*i);v>>=s->p&7;return v&((1ull<<k)-1);}
typedef struct{uint16_t c[16],s[320];uint16_t t[1<<15];}H; // Tabelle 15 Bit: len<<12.. zu klein, daher zwei
typedef struct{uint32_t t[1<<15];}T;
static int bau(T*h,const uint8_t*l,int n,int streng){int c[16]={0};for(int i=0;i<n;i++)c[l[i]]++;c[0]=0;int left=1;int m=0;for(int i=1;i<16;i++){left=left*2-c[i];if(left<0)return -1;m+=c[i];}
 if(left>0&&(streng||m>1))return -1;int nx[16];int k=0;for(int i=1;i<16;i++){k=(k+c[i-1])<<1;nx[i]=k;}if(1){k=0;c[0]=0;for(int i=1;i<16;i++){k=(k+c[i-1])<<1;nx[i]=k;}}
 memset(h->t,0xff,sizeof h->t);for(int s=0;s<n;s++)if(l[s]){int L=l[s],v=nx[L]++,r=0;for(int i=0;i<L;i++)r|=((v>>i)&1)<<(L-1-i);for(int x=r;x<32768;x+=1<<L)h->t[x]=(L<<16)|s;}return 0;}
static const int lb[]={3,4,5,6,7,8,9,10,11,13,15,17,19,23,27,31,35,43,51,59,67,83,99,115,131,163,195,227,258},le[]={0,0,0,0,0,0,0,0,1,1,1,1,2,2,2,2,3,3,3,3,4,4,4,4,5,5,5,5,0},
 db[]={1,2,3,4,5,7,9,13,17,25,33,49,65,97,129,193,257,385,513,769,1025,1537,2049,3073,4097,6145,8193,12289,16385,24577},de[]={0,0,0,0,1,1,2,2,3,3,4,4,5,5,6,6,7,7,8,8,9,9,10,10,11,11,12,12,13,13},od[]={16,17,18,0,8,7,9,6,10,5,11,4,12,3,13,2,14,1,15};
static __thread T TL,TD,TC;
// ein Block, Ausgabe ab o; Rückgabe neue Ausgabelänge, -1 Fehler, -2 Eingabe zu Ende
static int64_t block(B*s,uint16_t*o,int64_t w,int64_t max,int nurdyn){
 if(s->p+64>s->n*8)return -2;int f=gb(s,1),t=gb(s,3)>>1;s->p+=3;if(nurdyn&&(f||t!=2))return -1;if(f&&!nurdyn)return -3;
 if(t==0){s->p=(s->p+7)&~7ll;uint32_t v=gb(s,32);s->p+=32;if((v&0xffff)!=((~v>>16)&0xffff))return -1;int L=v&0xffff;if((s->p>>3)+L+8>s->n)return -2;if(w+L>max)return -4;for(int i=0;i<L;i++)o[w++]=s->b[(s->p>>3)+i];s->p+=8ll*L;return w;}
 if(t==3)return -1;uint8_t l[320]={0};int nl=288,nd=30;
 if(t==1){for(int i=0;i<288;i++)l[i]=i<144?8:i<256?9:i<280?7:8;bau(&TL,l,288,1);uint8_t q[30];memset(q,5,30);bau(&TD,q,30,0);memset(TD.t,0xff,0);for(int x=0;x<32768;x++){int r=0;for(int i=0;i<5;i++)r|=((x>>i)&1)<<(4-i);TD.t[x]=r<30?(5<<16)|r:0xffffffff;}}
 else{nl=gb(s,5)+257;s->p+=5;nd=gb(s,5)+1;s->p+=5;int nc=gb(s,4)+4;s->p+=4;if(nl>286||nd>30)return -1;uint8_t c[19]={0};for(int i=0;i<nc;i++){c[od[i]]=gb(s,3);s->p+=3;}if(bau(&TC,c,19,1))return -1;
  int i=0;while(i<nl+nd){uint32_t e=TC.t[gb(s,15)];if(e==0xffffffff)return -1;s->p+=e>>16;int y=e&0xffff;if(y<16)l[i++]=y;else{int v=0,k;if(y==16){if(!i)return -1;v=l[i-1];k=3+gb(s,2);s->p+=2;}else if(y==17){k=3+gb(s,3);s->p+=3;}else{k=11+gb(s,7);s->p+=7;}if(i+k>nl+nd)return -1;while(k--)l[i++]=v;}}
  if(!l[256])return -1;if(bau(&TL,l,nl,1))return -1;if(bau(&TD,l+nl,nd,0))return -1;}
 for(;;){if(s->p+64>s->n*8)return -2;uint32_t e=TL.t[gb(s,15)];if(e==0xffffffff)return -1;s->p+=e>>16;int y=e&0xffff;if(y<256){if(w>=max)return -4;o[w++]=y;}else if(y==256)return w;else{y-=257;if(y>28)return -1;int L=lb[y]+gb(s,le[y]);s->p+=le[y];e=TD.t[gb(s,15)];if(e==0xffffffff)return -1;s->p+=e>>16;int d=e&0xffff;int64_t D=db[d]+gb(s,de[d]);s->p+=de[d];if(w+L>max)return -4;for(int i=0;i<L;i++,w++)o[w]=w-D>=0?o[w-D]:256;}}}
// sucht ab Bit 'ab' den ersten Anfang, ab dem drei Blöcke gültig sind; gibt Bitlage oder -1
int64_t suche(const uint8_t*b,int64_t n,int64_t ab,int64_t bis,uint16_t*o,int64_t max){for(int64_t p=ab;p<bis;p++){B s={b,n,p};uint32_t v=gb(&s,3);if(v!=4&&v!=0)continue;if(v==0){int64_t q=(p+10)&~7ll;B k={b,n,q};uint32_t u=gb(&k,32);if((u&0xffff)!=((~u>>16)&0xffff)||(u&0xffff)<500)continue;}int64_t w=0;int g=0;for(;g<4;g++){int64_t r=block(&s,o,w,max,g==0&&v==4);if(r<0)break;if(g==0&&r<1000)break;w=r;}if(g==4)return p;}return -1;}
int64_t auspacken(const uint8_t*b,int64_t n,int64_t ab,uint16_t*o,int64_t max){B s={b,n,ab};int64_t w=0;for(;;){int64_t r=block(&s,o,w,max,0);if(r==-2||r==-4){return w;}if(r<0)return r==-3?w:-w-10;w=r;}}
