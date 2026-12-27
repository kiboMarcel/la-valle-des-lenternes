using System;
using System.IO;
using UnityEngine;
using Valley.Application;
using Valley.Domain;

namespace Valley.Infrastructure
{
    public sealed class FileStore : ISaveStore, ITransfer
    {
        static readonly object Sync=new object();
        readonly string root;
        public string Current=>Path.Combine(root,"profil.json");
        public string Temp=>Path.Combine(root,"temporaire.json");
        public string Backup=>Path.Combine(root,"secours.json");
        string[] Candidates=>new[]{Current,Temp,Backup};
        public FileStore(string path) => root=path;

        // La représentation canonique évite de valider des champs absents
        // remplis par défaut par JsonUtility.
        static Profile Parse(string text,out bool future)
        {
            future=false;
            try
            {
                var p=JsonUtility.FromJson<Profile>(text);
                if(p==null) return null;
                future=p.schemaVersion>4 || p.contentVersion>1;
                if(p.schemaVersion>=1 && p.schemaVersion<=3)
                {
                    // Vérifier la représentation exacte de P02 avant toute migration en mémoire.
                    string canonical=JsonUtility.ToJson(p);
                    string marker=p.schemaVersion==1?",\"examined\":":p.schemaVersion==2?",\"sora\":":",\"life\":";
                    int boundary=canonical.IndexOf(marker,StringComparison.Ordinal);
                    if(boundary<0 || canonical.Substring(0,boundary)+"}"!=text) return null;
                    p.schemaVersion=4;
                    p.life=new VillageLife();
                    return p.Valid?p:null;
                }
                return p.Valid && JsonUtility.ToJson(p)==text ? p : null;
            }
            catch(ArgumentException) { return null; }
        }

        LoadResult Scan(out string best)
        {
            best=null;
            Profile selected=null;
            bool found=false;
            try
            {
                foreach(string file in Candidates)
                {
                    if(!File.Exists(file)) continue;
                    found=true;
                    var p=Parse(File.ReadAllText(file),out bool future);
                    if(future) return new LoadResult(null,"Sauvegarde plus récente. Version compatible requise.");
                    if(p!=null && (selected==null || p.revision>selected.revision))
                    {
                        best=file;
                        selected=p;
                    }
                }
            }
            catch(Exception e) when(e is IOException || e is UnauthorizedAccessException)
            {
                return new LoadResult(null,"Lecture impossible. Réessayez.");
            }
            if(!found) return new LoadResult(new Profile(),newGame:true);
            if(selected==null) return new LoadResult(null,"Fichiers illisibles. Réessayez ou archivez-les.",true);
            return new LoadResult(selected,best==Current?"":"Sauvegarde récupérée.");
        }

        public LoadResult Load()
        {
            lock(Sync) return Scan(out _);
        }

        public bool Save(Profile p)
        {
            lock(Sync)
            {
                var previous=Scan(out string best).Profile;
                if(previous==null || !p.Valid || p.revision<previous.revision) return false;
                string json=JsonUtility.ToJson(p);
                if(best!=null && previous.revision==p.revision && JsonUtility.ToJson(previous)!=json) return false;
                Directory.CreateDirectory(root);
                // Toujours conserver le meilleur candidat intact pendant la copie.
                if(best==Temp) File.Copy(Temp,Backup,true);
                using(var stream=new FileStream(Temp,FileMode.Create,FileAccess.Write,FileShare.None))
                using(var writer=new StreamWriter(stream))
                {
                    writer.Write(json);
                    writer.Flush();
                    stream.Flush(true);
                }
                var verified=File.ReadAllText(Temp);
                if(verified!=json || Parse(verified,out _)==null) return false;
                if(best==Current && previous.revision<p.revision) File.Copy(Current,Backup,true);
                if(!File.Exists(Backup)) File.Copy(Temp,Backup);
                if(File.Exists(Current)) File.Replace(Temp,Current,null);
                else File.Move(Temp,Current);
                return true;
            }
        }

        public string Export()
        {
            lock(Sync)
            {
                var profile=Scan(out _).Profile;
                return profile==null?null:JsonUtility.ToJson(profile);
            }
        }

        public Profile Preview(string text)
        {
            if(string.IsNullOrEmpty(text) || text.Length>65536) return null;
            var profile=Parse(text,out bool future);
            return future?null:profile;
        }

        public bool Import(string text,long expected)
        {
            lock(Sync)
            {
                var next=Preview(text);
                var current=Scan(out _).Profile;
                if(next==null || current==null || current.revision!=expected || expected>=long.MaxValue-1) return false;
                next.revision=expected+1;
                next.utc=DateTime.UtcNow.ToString("O");
                Directory.CreateDirectory(root);
                var path=Path.Combine(root,"avant-import-"+Guid.NewGuid().ToString("N")+".json");
                string previous=JsonUtility.ToJson(current);
                File.WriteAllText(path,previous);
                return File.ReadAllText(path)==previous && Save(next);
            }
        }

        public bool Archive()
        {
            lock(Sync)
            {
                if(!Scan(out _).CanArchive) return false;
                try
                {
                    var folder=Path.Combine(root,"archive-"+Guid.NewGuid().ToString("N"));
                    Directory.CreateDirectory(folder);
                    foreach(string file in Candidates)
                        if(File.Exists(file)) File.Move(file,Path.Combine(folder,Path.GetFileName(file)));
                    return true;
                }
                catch(Exception e) when(e is IOException || e is UnauthorizedAccessException) { return false; }
            }
        }
    }
}
