using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Valley.Presentation
{
    public sealed partial class ShoreView
    {
        UnityEngine.UI.Image filesButton;
        bool picking;
        void FilesPage(string info)
        {
            Page("Sauvegarde",info);
            Choice("Export","Exporter",()=>SelectFile(true));
            Choice("Import","Importer",()=>SelectFile(false));
        }

        void SelectFile(bool export)
        {
            if(picking) return;
            try
            {
                StopForConstruction();
                session.FlushTime();
                if(session.Transfer==null) { Show("Sauvegarde"); return; }
                string data=export?session.Transfer.Export():"";
                if(export && string.IsNullOrEmpty(data)) { FilesPage("Lecture impossible."); return; }
#if UNITY_ANDROID && !UNITY_EDITOR
                using var player=new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity=player.GetStatic<AndroidJavaObject>("currentActivity");
                using var picker=new AndroidJavaClass("com.koffi.valley.ProfilePicker");
                picker.CallStatic("open",activity,data);
                picking=true;
                Page("Sauvegarde","Choisissez un fichier sur le téléphone.");
#else
                FilesPage("Sélecteur disponible sur Android.");
#endif
            }
            catch(Exception e) { FileError(e); }
        }

        void FileError(Exception error)
        {
            picking=false;
            Debug.LogWarning("Transfert interrompu. "+error.GetType().Name);
            FilesPage("Transfert impossible. Vérifiez le fichier et l’espace disponible.");
        }

        void PollFile()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if(!picking || suspended) return;
            try
            {
                using var picker=new AndroidJavaClass("com.koffi.valley.ProfilePicker");
                var result=picker.CallStatic<string>("take");
                if(result==null) return;
                picking=false;
                if(result=="saved") FilesPage("Copie exportée.");
                else if(result=="cancel") FilesPage("Transfert annulé.");
                else if(result.StartsWith("read",StringComparison.Ordinal)) PreviewFile(result.Substring(4));
                else FilesPage("Fichier inaccessible ou trop volumineux.");
            }
            catch(Exception e) { FileError(e); }
#endif
        }

        void PreviewFile(string text)
        {
            var profile=session.Transfer?.Preview(text);
            if(profile==null) { FilesPage("Fichier invalide ou incompatible. Profil conservé."); return; }
            long expected=Story.revision;
            Page("Remplacer la partie ?","Lanternes dans le fichier  "+profile.Lanterns+" / 3\nPartie actuelle  "+Story.Lanterns+" / 3\nUne copie locale sera conservée.");
            Choice("CancelImport","Annuler",()=>FilesPage("Profil conservé."));
            Choice("ConfirmImport","Remplacer",()=>{
                try
                {
                    if(session.Restore(text,expected)) SceneManager.LoadScene("World");
                    else FilesPage("Import refusé. Vérifiez la sauvegarde.");
                }
                catch(Exception e) { FileError(e); }
            });
        }
    }
}
