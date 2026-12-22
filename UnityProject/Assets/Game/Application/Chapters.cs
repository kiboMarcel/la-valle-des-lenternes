using Valley.Domain;

namespace Valley.Application
{
    public sealed partial class GameSession
    {
        public Puzzle Board { get; private set; }
        public bool MeetSora()=>State.lit && !State.sora && Record(p=>p.sora=true);
        public bool Hang()=>State.sora && State.m2 && !State.l2 && Record(p=>p.l2=true);
        public bool ReadStone()=>State.l2 && !State.stone && Record(p=>p.stone=true);
        public bool MeetYui()=>State.stone && State.m3 && !State.yui && Record(p=>p.yui=true);
        public bool End(int choice)=>State.yui && State.ending==0 && (choice==1||choice==2)
            && Record(p=>p.ending=p.scenery=choice);
        public bool SwitchScene()=>State.ending!=0 && Record(p=>p.scenery=3-p.scenery);
        public bool BeginPuzzle(int chapter)
        {
            if(chapter<2 || chapter>3 || !State.Built(chapter) || Board!=null ||
                !Record(p=>p.activePuzzle=chapter)) return false;
            int seed=chapter==2 && State.m2?new System.Random().Next(1,int.MaxValue):0;
            Board=new Puzzle(chapter,seed);
            return true;
        }
        public void CancelPuzzle()
        {
            Board=null;
            if(State.activePuzzle!=0) Record(p=>p.activePuzzle=0);
        }
        public bool FinishPuzzle(bool delegated)
        {
            var board=Board;
            if(board==null || State.activePuzzle!=board.Chapter || (!delegated && !board.Done)) return false;
            Board=null;
            return Record(p=>{
                p.activePuzzle=0;
                if(board.Chapter==2)
                {
                    p.m2=true;
                    if(!delegated && (p.best2==0||board.Moves<p.best2)) p.best2=board.Moves;
                }
                else
                {
                    p.m3=true;
                    if(!delegated && (p.best3==0||board.Moves<p.best3)) p.best3=board.Moves;
                }
            });
        }
    }
}
