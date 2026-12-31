/* liest das 10 GB grosse Textraster der Region Aostatal von der Standardeingabe und schreibt den Ausschnitt als u2 in Dezimetern: ncols nrows spalten zeilen datei */
#include <stdio.h>
#include <stdlib.h>
#include <stdint.h>
static char buf[1<<22];static size_t n=0,p=0;
static inline int gc(){if(p==n){n=fread(buf,1,sizeof buf,stdin);p=0;if(!n)return -1;}return (unsigned char)buf[p++];}
int main(int c,char**v){int nc=atoi(v[1]),nr=atoi(v[2]),mc=atoi(v[3]),mr=atoi(v[4]);FILE*f=fopen(v[5],"wb");uint16_t*z=malloc(2*mc);
 int l=0;while(l<6){int q=gc();if(q=='\n')l++;}
 for(int r=0;r<mr;r++){for(int k=0;k<nc;k++){int q=gc();while(q==' '||q=='\n'||q=='\r')q=gc();int s=0;if(q=='-'){s=1;q=gc();}
   double a=0,e=1;int d=0;while((q>='0'&&q<='9')||q==','||q=='.'){if(q==','||q=='.')d=1;else{a=a*10+(q-'0');if(d)e*=10;}q=gc();}
   if(k<mc){a/=e;z[k]=(s||a<100||a>6000)?0:(uint16_t)(a*10+.5);}}
  fwrite(z,2,mc,f);}fclose(f);return 0;}
