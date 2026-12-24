#include <math.h>
/* Strahl je Bildpunkt gegen ein Hoehenfeld (Meter, x nach Osten, y nach Sueden). Ergebnis: Treffer x,y,z und Entfernung, NaN wo Himmel ist */
void strahl(const float*z,int ny,int nx,float res,const double*o,const double*m,const double*r,const double*u,int W,int H,double fx,double nah,double fern,float*aus){
 #pragma omp parallel for schedule(dynamic,8)
 for(int j=0;j<H;j++)for(int i=0;i<W;i++){
  double a=(i-W/2.+.5)*fx,b=(H/2.-j-.5)*fx,d[3];for(int k=0;k<3;k++)d[k]=m[k]+a*r[k]+b*u[k];
  double l=sqrt(d[0]*d[0]+d[1]*d[1]+d[2]*d[2]);for(int k=0;k<3;k++)d[k]/=l;
  float*q=aus+4*((long)j*W+i);q[0]=q[1]=q[2]=q[3]=NAN;double t=nah,ta=nah;
  while(t<fern){double x=o[0]+d[0]*t,y=o[1]+d[1]*t,h=o[2]+d[2]*t;double c=x/res-.5,e=y/res-.5;
   if(c<0||e<0||c>=nx-2||e>=ny-2){ta=t;t+=30;continue;}
   int I=(int)c,J=(int)e;float p=c-I,s=e-J;const float*w=z+(long)J*nx+I;float g=(w[0]*(1-p)+w[1]*p)*(1-s)+(w[nx]*(1-p)+w[nx+1]*p)*s;double u_=h-g;
   if(u_<=0){for(int n=0;n<9;n++){double tm=(ta+t)/2;x=o[0]+d[0]*tm;y=o[1]+d[1]*tm;h=o[2]+d[2]*tm;c=x/res-.5;e=y/res-.5;if(c<0||e<0||c>=nx-2||e>=ny-2){ta=tm;continue;}I=(int)c;J=(int)e;p=c-I;s=e-J;w=z+(long)J*nx+I;g=(w[0]*(1-p)+w[1]*p)*(1-s)+(w[nx]*(1-p)+w[nx+1]*p)*s;if(h-g<=0)t=tm;else ta=tm;}
     q[0]=x;q[1]=y;q[2]=g;q[3]=t;break;}
   ta=t;double st=u_*.25;t+=st<1.5?1.5:(st>40?40:st);}
 }}
