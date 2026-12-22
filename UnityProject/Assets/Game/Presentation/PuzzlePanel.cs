using UnityEngine;
using UnityEngine.UI;

namespace Valley.Presentation
{
    public sealed partial class ShoreView
    {
        RectTransform puzzle;
        readonly Image[] pieces=new Image[3];
        readonly Image[] grid=new Image[9];
        readonly Image[] beam=new Image[12];
        readonly Image[] reeds=new Image[5];
        RectTransform chime;
        readonly string[] forms={"Feuille","Lune","Vague"};
        Text puzzleTitle,puzzleInfo,helpLabel,exitLabel;
        Image guide,exit,change;
        bool leaving,changeAfter;
        static Vector2 CellCenter(int x,int y)=>new Vector2((x-1)*215,40+(1-y)*215);

        void BuildPuzzleUI()
        {
            puzzle=Box(safe,"Activité",0,0,0,0,ink);
            puzzle.anchorMin=Vector2.zero;
            puzzle.anchorMax=Vector2.one;
            puzzleTitle=Label(Box(puzzle,"Nom",0,-106,1040,135,Color.clear,1),"",58,gold);
            puzzleInfo=Label(Box(puzzle,"Consigne",0,-305,1030,235,Color.clear,1),"",40,cream);
            chime=Box(puzzle,"Carillon",0,410,790,18,gold,.5f);
            for(int i=0;i<5;i++)
            {
                float length=182+52*(2-Mathf.Abs(i-2));
                var stem=Box(chime,"Brin"+i,(i-2)*152,-length*.5f-18,128,length,slate,.5f);
                reeds[i]=stem.GetComponent<Image>();
                Box(stem,"Corde",0,9,6,18,gold,1);
                Box(stem,"Nœud",0,-18,120,5,ink,1);
                Box(stem,"Base",0,18,120,5,ink);
                Label(stem,"",33,cream);
            }
            for(int i=0;i<9;i++)
            {
                var c=CellCenter(i%3,i/3);
                grid[i]=Box(puzzle,"Dalle",c.x,c.y,206,206,slate,.5f).GetComponent<Image>();
            }
            for(int i=0;i<beam.Length;i++)
                beam[i]=Box(puzzle,"Rayon",0,0,0,0,gold,.5f).GetComponent<Image>();
            for(int i=0;i<3;i++)
            {
                int index=i;
                pieces[i]=ButtonAt(puzzle,"Piece"+i,"",0,0,205,()=>PlayPiece(index),.5f);
            }
            helpLabel=ButtonAt(puzzle,"Indice","", -245,410,470,HintPuzzle).GetComponentInChildren<Text>();
            guide=ButtonAt(puzzle,"Guider","Guider",245,410,470,()=>{
                if(leaving) { leaving=false; DrawPuzzle(); }
                else PlayPiece(session.Board.Hint);
            });
            exit=ButtonAt(puzzle,"RetourJeu","Retour",0,243,960,RequestExit);
            exitLabel=exit.GetComponentInChildren<Text>();
            change=ButtonAt(puzzle,"ChangerJeu","Changer de mode",0,80,960,()=>{
                changeAfter=true;
                RequestExit();
            });
            puzzle.gameObject.SetActive(false);
        }

        void StartPuzzle(int n,bool delegated)
        {
            if(!session.BeginPuzzle(n)) { if(session.Pending) Show("Sauvegarde"); return; }
            if(delegated) { ResolvePuzzle(true); return; }
            leaving=changeAfter=false;
            puzzle.gameObject.SetActive(true);
            DrawPuzzle();
        }

        void PlayPiece(int i)
        {
            if(leaving || session.Board==null) return;
            bool ok=session.Board.Play(i);
            if(session.Board.Done) ResolvePuzzle(false);
            else DrawPuzzle(ok?"":"Ce brin est à refaire.");
        }

        void ResolvePuzzle(bool delegated)
        {
            int n=session.Board.Chapter;
            puzzle.gameObject.SetActive(false);
            session.FinishPuzzle(delegated);
            Show(n==2?"Carillon tressé":"Fragment de ciel");
        }

        void RequestExit()
        {
            if(!leaving) { leaving=true; DrawPuzzle(); return; }
            bool swap=changeAfter;
            ClosePuzzle();
            if(swap) Mode(!Village);
        }

        void ClosePuzzle()
        {
            int n=session.Board.Chapter;
            puzzle.gameObject.SetActive(false);
            session.CancelPuzzle();
            Show(n==2?"Atelier":"Pavillon");
        }

        void HintPuzzle()
        {
            if(leaving) { leaving=changeAfter=false; DrawPuzzle(); return; }
            DrawPuzzle("",true);
        }

        void DrawPuzzle(string error="",bool show=false)
        {
            var board=session.Board;
            bool braid=board.Chapter==2;
            chime.gameObject.SetActive(braid);
            puzzleTitle.text=braid?"Le carillon de bambou":"Les miroirs du col";
            helpLabel.text=leaving?"Continuer":braid?"Montrer":"Indice";
            guide.gameObject.SetActive(!braid && !leaving);
            change.gameObject.SetActive(!leaving);
            exitLabel.text=leaving?"Confirmer la sortie":"Retour";
            foreach(var tile in grid) tile.gameObject.SetActive(!braid);
            foreach(var line in beam) line.gameObject.SetActive(false);
            for(int i=0;i<3;i++)
            {
                var p=pieces[i];
                var label=p.GetComponentInChildren<Text>();
                p.rectTransform.anchoredPosition=braid?new Vector2((i-1)*332,0):CellCenter(i==2?2:0,i==0?2:0);
                p.rectTransform.sizeDelta=braid?new Vector2(310,198):new Vector2(198,198);
                label.rectTransform.sizeDelta=p.rectTransform.sizeDelta-new Vector2(10,10);
                label.text=braid?forms[i]:board.Slash[i]?"/":"\\";
                label.fontSize=braid?46:126;
                bool mark=show && board.Hint==i;
                p.color=mark?gold:new Color32(68,113,109,255);
                label.color=mark?ink:cream;
            }
            if(braid)
            {
                var sequence=System.Array.ConvertAll(board.Sequence,i=>forms[i]);
                for(int i=0;i<5;i++)
                {
                    var label=reeds[i].GetComponentInChildren<Text>();
                    label.text=sequence[i];
                    label.color=i<board.Progress?ink:cream;
                    reeds[i].color=i<board.Progress?(Story.life.Upgraded(2)?new Color32(246,169,184,255):gold):
                        i==board.Progress?new Color32(54,122,110,255):slate;
                }
                puzzleInfo.text=string.Join(" · ",sequence)+"\n"+board.Progress+" / 5 brins tressés\n"+
                    (show?"Choisissez "+forms[board.Hint]:error==""?"Suivez l’ordre de gauche à droite.":error);
            }
            else
            {
                puzzleInfo.text="Guidez le rayon vers la cible dorée en bas à droite.\n"+
                    (show?"Retournez le miroir surligné.":"Touchez un miroir pour le retourner.");
                for(int i=1;i<board.Ray.Count;i++)
                {
                    var a=board.Ray[i-1]; var b=board.Ray[i];
                    var r=beam[i-1].rectTransform;
                    r.anchoredPosition=(CellCenter(a.x,a.y)+CellCenter(b.x,b.y))*.5f;
                    r.sizeDelta=a.x==b.x?new Vector2(14,220):new Vector2(220,14);
                    r.gameObject.SetActive(true);
                }
                var goal=beam[11].rectTransform;
                goal.anchoredPosition=new Vector2(215,-338);
                goal.sizeDelta=new Vector2(145,35);
                goal.gameObject.SetActive(true);
            }
            if(leaving) puzzleInfo.text="Quitter sans obtenir le souvenir ?";
        }
    }
}
