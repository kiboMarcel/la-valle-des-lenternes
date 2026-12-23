using UnityEngine;

// Rangées de 4 variantes, dans la bande libre de Village.valleyart.
internal static class ValleyGround
{
    static readonly Color32[] Paper={
        new Color32(167,190,122,255),new Color32(117,167,128,255),
        new Color32(147,162,175,255),new Color32(224,191,135,255),
        new Color32(68,139,147,255)
    };

    public static void Paint(Texture2D atlas)
    {
        for(int row=0;row<5;row++)
        for(int k=0;k<4;k++)
        {
            var pixels=new Color32[256*128];
            var rng=new System.Random(755+row*31+k);
            var baseColor=Paper[row];
            for(int y=0;y<128;y++)
            for(int x=0;x<256;x++)
            {
                float edge=Mathf.Clamp01((120-Mathf.Abs(x-128)-2*Mathf.Abs(y-64))/18f);
                float wash=Mathf.PerlinNoise(k*17+x*.024f,row*12+y*.048f)-.5f;
                int tone=(int)(edge*(wash*45+rng.Next(-8,9)));
                pixels[x+256*y]=new Color32((byte)(baseColor.r+tone),(byte)(baseColor.g+tone),(byte)(baseColor.b+tone),255);
            }
            void Stroke(int x,int y,int dx,int dy,int width,Color ink)
            {
                int steps=Mathf.Max(Mathf.Abs(dx),Mathf.Abs(dy));
                for(int j=0;j<=steps;j++)
                for(int t=-width;t<=width;t++)
                {
                    int u=x+dx*j/steps+(Mathf.Abs(dx)<Mathf.Abs(dy)?t:0);
                    int v=y+dy*j/steps+(Mathf.Abs(dx)>=Mathf.Abs(dy)?t:0);
                    if(Mathf.Abs(u-128)+2*Mathf.Abs(v-64)>111) continue;
                    int index=u+256*v;
                    pixels[index]=Color.Lerp(pixels[index],ink,.63f);
                }
            }
            var dark=Color.Lerp(baseColor,new Color(.07f,.19f,.22f),.5f);
            var gold=Color.Lerp(baseColor,new Color(1,.91f,.63f),.64f);
            for(int j=0;j<14;j++)
            {
                int x=rng.Next(39,213),y=rng.Next(30,96);
                if(row==0 && j<5)
                {
                    Stroke(x,y,-5,7,1,dark);
                    Stroke(x,y,2,10,1,dark);
                    Stroke(x+2,y,6,5,1,gold);
                }
                else if(row==1)
                {
                    int d=j%2==0?-1:1;
                    Stroke(x,y,d*14,6,1,dark);
                    Stroke(x+d*4,y+1,d*8,4,1,gold);
                }
                else if(row==4)
                {
                    Stroke(x,y,23,2,1,dark);
                    Stroke(x+5,y+3,12,1,0,gold);
                }
                else
                {
                    int r=rng.Next(3,row==2?18:10);
                    Stroke(x,y,r,r/3,2,dark);
                    Stroke(x+1,y+2,r-1,r/3,1,gold);
                }
            }
            atlas.SetPixels32(k*256,360+row*128,256,128,pixels);
        }
    }
}
