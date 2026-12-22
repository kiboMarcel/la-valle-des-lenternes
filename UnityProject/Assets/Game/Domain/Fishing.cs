using System;

namespace Valley.Domain
{
    public sealed class Fishing
    {
        bool assisted,used;
        public int Hits { get; private set; }
        public int Misses { get; private set; }
        public double Phase { get; private set; }
        public bool Complete => Hits==2;
        public bool Ready => !used && Phase>=2 && Phase<=3.5;
        public bool CanAssist => !assisted && Misses>=2;
        public bool Used => used;
        public Fishing(bool calm) => assisted=calm;

        public void Assist()
        {
            if(CanAssist) assisted=true;
        }

        public void Advance(double seconds)
        {
            if(Complete || seconds<=0) return;
            if(assisted && !used && Phase<=3.5 && Phase+seconds>=2)
            {
                Phase=Math.Max(Phase,2);
                return;
            }
            Phase+=seconds;
            if(Phase<4) return;
            used=false;
            Phase=assisted?Math.Min(2,Phase-4):Phase%4;
        }

        public bool Strike()
        {
            if(Complete || used) return false;
            bool success=Ready;
            used=true;
            if(success) Hits++;
            else Misses++;
            return success;
        }
    }
}
