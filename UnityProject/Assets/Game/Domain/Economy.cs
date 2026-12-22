using System;

namespace Valley.Domain
{
    [Serializable]
    public sealed class Profile
    {
        public int schemaVersion=3, contentVersion=1;
        public long revision;
        public string utc="", lastOrder="";
        public int[] stock=Catalog.Initial;
        public bool dock, village;
        public int x=6,y=8;
        public float zoom=1.25f;
        public bool examined, fishing, memory, lit, calm;
        public int answer, best;
        public bool sora,workshop,m2,l2,stone,pavilion,m3,yui;
        public int ending,scenery,activePuzzle,best2,best3;
        public int Zones=>l2?3:lit?2:1;
        public bool Built(int n)=>n==1?dock:n==2?workshop:n==3&&pavilion;

        public Profile Copy()
        {
            var copy=(Profile)MemberwiseClone();
            copy.stock=(int[])stock.Clone();
            return copy;
        }

        public bool Valid => schemaVersion==3 && contentVersion==1 && revision>=0 && revision<long.MaxValue
            && (!(sora||workshop) || lit) && (!m2 || workshop) && (!l2 || (sora && m2))
            && (!(stone||pavilion) || l2) && (!m3 || pavilion) && (!yui || (m3 && stone))
            && (ending==0 ? scenery==0 : yui && ending>=1 && ending<=2 && scenery>=1 && scenery<=2)
            && (activePuzzle==0 || (!fishing && activePuzzle>=2 && activePuzzle<=3 && Built(activePuzzle)))
            && best2>=0 && best3>=0
            && (!memory || dock) && (!fishing || dock) && answer>=0 && answer<=2
            && (answer==0 || memory) && (!lit || (examined && answer!=0))
            && best>=0 && (best==0 || memory)
            && stock!=null && stock.Length==3 && Array.TrueForAll(stock,n=>n>=0 && n<=Catalog.Limit)
            && zoom>=.75f && zoom<=1.6f;
    }

    public static class Economy
    {
        public static int[] Missing(Profile p,string building)
        {
            var cost=Catalog.Buildings[building].cost;
            var result=new int[3];
            for(int i=0;i<3;i++)
                result[i]=(Math.Max(0,cost[i]-p.stock[i])+Catalog.Yield[i]-1)/Catalog.Yield[i];
            return result;
        }

        public static bool Apply(Profile p,string action,string building,int lanterns)
        {
            if(!p.Valid || string.IsNullOrEmpty(action)) return false;
            int index=Array.IndexOf(Catalog.Resources,action);
            if(index>=0)
            {
                if(p.stock[index]>=Catalog.Limit) return false;
                p.stock[index]=Math.Min(Catalog.Limit,p.stock[index]+Catalog.Yield[index]);
                return true;
            }
            int n=building=="B01"?1:building=="B02"?2:building=="B03"?3:0;
            if(n==0 || !Catalog.Buildings.TryGetValue(building,out var item)
               || item.gate>lanterns || p.Built(n)) return false;
            var missing=Missing(p,building);
            bool enough=Array.TrueForAll(missing,n=>n==0);
            if(action=="lot" && !enough)
            {
                for(int i=0;i<3;i++)
                    p.stock[i]=Math.Min(Catalog.Limit,p.stock[i]+missing[i]*Catalog.Yield[i]);
                return true;
            }
            if(!enough || action!=building || n>p.Zones) return false;
            for(int i=0;i<3;i++) p.stock[i]-=item.cost[i];
            if(n==1) p.dock=true;
            else if(n==2) p.workshop=true;
            else p.pavilion=true;
            return true;
        }
    }
}
