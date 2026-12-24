#include <stdio.h>
#include <stdlib.h>
#include <string.h>
int main(int c,char**v){ // stdin ASC -> f4 stdout, header to stderr
 static char buf[1<<22]; setvbuf(stdin,buf,_IOFBF,sizeof buf); char k[64],w[64];for(int i=0;i<6;i++){if(scanf("%63s %63s",k,w)!=2)return 1;fprintf(stderr,"%s %s\n",k,w);}
 static float o[1<<16];int n=0;int ch=getchar_unlocked();
 for(;;){while(ch==' '||ch=='\n'||ch=='\r'||ch=='\t')ch=getchar_unlocked();if(ch==EOF)break;int s=1;if(ch=='-'){s=-1;ch=getchar_unlocked();}double a=0,f=1;while(ch>='0'&&ch<='9'){a=a*10+ch-'0';ch=getchar_unlocked();}if(ch=='.'||ch==','){ch=getchar_unlocked();while(ch>='0'&&ch<='9'){f*=.1;a+=f*(ch-'0');ch=getchar_unlocked();}}
  if(ch!=' '&&ch!='\n'&&ch!='\r'&&ch!='\t'&&ch!=EOF){fprintf(stderr,"zeichen %d\n",ch);return 2;}
  o[n++]=s*a;if(n==1<<16){fwrite(o,4,n,stdout);n=0;}}
 fwrite(o,4,n,stdout);return 0;}
