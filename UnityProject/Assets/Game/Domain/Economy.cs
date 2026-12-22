using System;

namespace Valley.Domain
{
    [Serializable]
    public sealed class Profile
    {
        public int schemaVersion=2, contentVersion=1;
        public long revision;
        public string utc="", lastOrder="";
        public int[] stock=Catalog.Initial;
        public bool dock, village;
        public int x=6,y=8;
        public float zoom=1.25f;
        public bool examined, fishing, memory, lit, calm;
        public int answer, best;

        public Profile Copy()
        {
            var copy=(Profile)MemberwiseClone();
            copy.stock=(int[])stock.Clone();
            return copy;
        }

        public bool Valid => schemaVersion==2 && contentVersion==1 && revision>=0 && revision<long.MaxValue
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
            if(string.IsNullOrEmpty(building) || !Catalog.Buildings.TryGetValue(building,out var item)
               || item.gate>lanterns || (building=="B01" && p.dock)) return false;
            var missing=Missing(p,building);
            bool enough=Array.TrueForAll(missing,n=>n==0);
            if(action=="lot" && !enough)
            {
                for(int i=0;i<3;i++)
                    p.stock[i]=Math.Min(Catalog.Limit,p.stock[i]+missing[i]*Catalog.Yield[i]);
                return true;
            }
            if(!enough || action!="B01" || building!="B01") return false;
            for(int i=0;i<3;i++) p.stock[i]-=item.cost[i];
            p.dock=true;
            return true;
        }
    }
}
