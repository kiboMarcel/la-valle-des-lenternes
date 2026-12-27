using System;
using System.IO;
using Valley.Domain;

namespace Valley.Application
{
    public interface ITransfer
    {
        string Export();
        Profile Preview(string text);
        bool Import(string text,long expected);
    }

    public interface ISaveStore
    {
        LoadResult Load();
        bool Save(Profile profile);
        bool Archive();
    }

    public sealed class LoadResult
    {
        public readonly Profile Profile;
        public readonly string Notice;
        public readonly bool CanArchive;
        public readonly bool NewGame;
        public LoadResult(Profile profile,string notice="",bool canArchive=false,bool newGame=false)
        {
            Profile=profile;
            Notice=notice;
            CanArchive=canArchive;
            NewGame=newGame;
        }
    }

    public sealed class Order
    {
        public readonly string Id=Guid.NewGuid().ToString("N");
        public readonly string Action;
        public readonly long Revision;
        public readonly string Building;
        public readonly int Plot;
        public Order(string action,long revision,string building="B01",int plot=-1)
        { Action=action; Revision=revision; Building=building; Plot=plot; }
    }

    public sealed partial class GameSession
    {
        readonly ISaveStore store;
        public Profile State { get; private set; }
        public bool Pending { get; private set; }
        public bool NewGame { get; private set; }
        public bool Locked { get; private set; }
        public bool CanArchive { get; private set; }
        public string Notice { get; private set; }
        public Fishing Round { get; private set; }

        public GameSession(ISaveStore source)
        {
            store=source;
            Reload();
        }

        void Reload()
        {
            Round=null;
            var result=store.Load();
            NewGame=result.NewGame;
            State=result.Profile??new Profile();
            Locked=result.Profile==null;
            CanArchive=result.CanArchive;
            Notice=result.Notice;
            if(!Shore.Walkable(State,(State.x,State.y)))
            {
                State.x=State.y=6;
                Notice="Nao a été replacé sur la place.";
            }
        }

        public ITransfer Transfer=>Pending || Locked ? null : store as ITransfer;

        public bool Restore(string text,long expected)
        {
            if(Transfer==null || State.revision!=expected || !Transfer.Import(text,expected)) return false;
            Reload();
            return !Locked;
        }

        public bool ArchiveAndRestart()
        {
            if(!Locked || !CanArchive || !store.Archive()) return false;
            Reload();
            return !Locked;
        }

        public bool Retry()
        {
            if(Locked) { Reload(); return !Locked; }
            if(!Pending) return true;
            try { Pending=!store.Save(State); }
            catch(Exception e) when(e is IOException || e is UnauthorizedAccessException) { Pending=true; }
            Notice=Pending?"Sauvegarde en attente":"";
            return !Pending;
        }

        void Commit(Profile next)
        {
            unsaved=0;
            NewGame=false;
            next.revision++;
            next.utc=DateTime.UtcNow.ToString("O");
            State=next;
            Pending=true;
            Retry();
        }

        public void Checkpoint((int x,int y) cell,bool village,float zoom)
        {
            if(Locked || Pending || !Shore.Walkable(State,cell)) return;
            if(State.x==cell.x && State.y==cell.y && State.village==village && State.zoom==zoom) return;
            var next=State.Copy();
            next.x=cell.x;
            next.y=cell.y;
            next.village=village;
            next.zoom=zoom;
            Commit(next);
        }

        bool Record(Action<Profile> change)
        {
            if(Pending || Locked) return false;
            var next=State.Copy();
            change(next);
            if(!next.Valid) return false;
            Commit(next);
            return !Pending;
        }

        public void FinishArrival()
        {
            if(NewGame && !Pending && !Locked) Commit(State.Copy());
        }

        public bool Examine()=>!State.examined && Record(p=>p.examined=true);
        public bool Answer(int choice)=>State.memory && State.answer==0 && (choice==1 || choice==2)
            && Record(p=>p.answer=choice);
        public bool Light()=>State.examined && State.answer!=0 && !State.lit && Record(p=>p.lit=true);
        public bool ToggleCalm()=>Round==null && Record(p=>p.calm=!p.calm);

        public bool BeginFishing()
        {
            if(!State.dock || Round!=null || !Record(p=>p.fishing=true)) return false;
            Round=new Fishing(State.calm);
            return true;
        }

        public void CancelFishing()
        {
            Round=null;
            if(State.fishing) Record(p=>p.fishing=false);
        }

        public bool FinishFishing(bool delegated)
        {
            var attempt=Round;
            if(!State.fishing || attempt==null || (!delegated && !attempt.Complete)) return false;
            Round=null;
            return Record(p=>{
                p.fishing=false;
                p.memory=true;
                // 0 indique l'absence de résultat manuel. Chaque partie réussie compte deux prises.
                int touches=2+attempt.Misses;
                if(!delegated && (p.best==0 || touches<p.best)) p.best=touches;
            });
        }

        public bool Execute(Order order)
        {
            if(Locked || Pending) return false;
            if(order==null || order.Revision!=State.revision || order.Id==State.lastOrder)
            {
                Notice="Actualiser";
                return false;
            }
            var next=State.Copy();
            if(!Economy.Apply(next,order.Action,order.Building,State.Lanterns,order.Plot))
            {
                Notice="Action indisponible";
                return false;
            }
            next.lastOrder=order.Id;
            Commit(next);
            return true;
        }
    }
}
