// FM27 Media Mod (shared): where FM27 keeps the player's own files. Pure .NET; the same file is compiled into the builder,
// Press Room, the Treatment Room and Partnerships. MIT licence (see LICENSE).
//
// FM's user folder is Documents\Sports Interactive\Football Manager 27 unless the player has moved it, in FM's preferences
// (Preferences > Detailed > Your World > Change Folder) or with the --user_data_location launch option. Cloud saves sit in
// %LOCALAPPDATA%\Sports Interactive\Football Manager 27\cloud\games. Up to 0.9.4 every part looked only in Documents, so a
// moved folder or a cloud save meant no language (the builder) and no memory on load (Press Room, Treatment Room,
// Partnerships). A save the game names in its own load record (folder, name and extension) is now used as it is; the
// folders below are for finding one when it isn't named.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace FM27MediaMod
{
    internal static class FmFolders
    {
        const string Title = "Football Manager 27";
        // the load record's fields, as the four-character codes SI's records use
        internal const uint KeyName = 0x6C67666E /* nfgl */, KeyFolder = 0x6667666E /* nfgf */, KeyExt = 0x434E714D /* MqNC */;

        internal static string LocalDir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Sports Interactive", Title);
        internal static string DefaultUserDir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Sports Interactive", Title);
        internal static string CloudGames => Path.Combine(LocalDir, "cloud", "games");

        // set by the host to BepInEx\FM27MediaMod: the user folder learned from a loaded save is kept there for the builder
        internal static string StateDir = "";
        static string RememberFile => string.IsNullOrEmpty(StateDir) ? null : Path.Combine(StateDir, "fm user folder.txt");
        // the folder of the last save the game named
        internal static string SeenFolder = "";
        // for tests: the command line to read (null = this process's)
        internal static string[] Args = null;

        static string user, how;
        internal static string UserDir() { if (user == null) user = Find(out how); return user; }
        internal static string How { get { UserDir(); return how; } }
        internal static void Reset() { user = null; how = null; SeenFolder = ""; }

        static string Find(out string why)
        {
            var arg = FromArgs(Args ?? Environment.GetCommandLineArgs());
            if (arg != null) { var d = Resolve(arg); if (d != null) { why = "the --user_data_location launch option"; return d; } }
            var seen = FromSaveFolder(SeenFolder); if (seen != null) { why = "the save the game loaded"; return seen; }
            var kept = Remembered(); if (kept != null) { why = "the folder of a save loaded earlier"; return kept; }
            var pref = FromPrefs(); if (pref != null) { why = "FM's record of the last game saved"; return pref; }
            why = "the default"; return DefaultUserDir;
        }

        internal static string FromArgs(string[] a)
        {
            if (a == null) return null;
            const string opt = "user_data_location";
            for (int i = 0; i < a.Length; i++)
            {
                var t = (a[i] ?? "").Trim().TrimStart('-');
                if (!t.StartsWith(opt, StringComparison.OrdinalIgnoreCase)) continue;
                var rest = t.Substring(opt.Length);
                var v = rest.StartsWith("=") ? rest.Substring(1) : rest.Length == 0 && i + 1 < a.Length ? a[i + 1] : null;
                if (!string.IsNullOrWhiteSpace(v)) return v.Trim().Trim('"');
            }
            return null;
        }

        // the launch option or FM's own setting may name the Football Manager 27 folder itself or a folder above it
        internal static string Resolve(string p)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(p)) return null;
                foreach (var c in new[] { p, Path.Combine(p, Title), Path.Combine(p, "Sports Interactive", Title) })
                    if (LooksLikeUserDir(c)) return Full(c);
            }
            catch { }
            return null;
        }

        internal static bool LooksLikeUserDir(string p)
        {
            try
            {
                if (string.IsNullOrEmpty(p) || !Directory.Exists(p)) return false;
                if (Directory.Exists(Path.Combine(p, "languages"))) return true;
                return Directory.Exists(Path.Combine(p, "games")) && new[] { "editor data", "tactics", "views", "shortlists", "graphics" }.Any(n => Directory.Exists(Path.Combine(p, n)));
            }
            catch { return false; }
        }

        internal static bool InCloud(string p)
        {
            try { var c = Full(Path.Combine(LocalDir, "cloud")); var f = Full(p); return f.Equals(c, StringComparison.OrdinalIgnoreCase) || f.StartsWith(c + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase); }
            catch { return false; }
        }

        // a save's folder -> the user folder holding its "games" folder (never the cloud folder)
        internal static string FromSaveFolder(string dir)
        {
            try
            {
                if (string.IsNullOrEmpty(dir) || InCloud(dir)) return null;
                for (var d = new DirectoryInfo(Full(dir)); d != null; d = d.Parent)
                    if (d.Name.Equals("games", StringComparison.OrdinalIgnoreCase) && d.Parent != null && LooksLikeUserDir(d.Parent.FullName)) return Full(d.Parent.FullName);
            }
            catch { }
            return null;
        }

        static readonly Regex Value = new Regex("value=\"([^\"]+)\"");
        static int VersionOf(string dir) { var m = Regex.Match(Path.GetFileName(dir) ?? "", @"(\d+)\s*$"); return m.Success ? int.Parse(m.Groups[1].Value) : 0; }

        // FM's own preferences record the last game saved (%LOCALAPPDATA%\...\Preferences\version <n>\last_saved_game.xml)
        internal static string FromPrefs()
        {
            try
            {
                var prefs = Path.Combine(LocalDir, "Preferences");
                if (!Directory.Exists(prefs)) return null;
                foreach (var v in Directory.GetDirectories(prefs, "version *").OrderByDescending(VersionOf))
                    foreach (var name in new[] { "last_saved_game.xml", "last_saved_career.xml" })
                    {
                        var x = Path.Combine(v, name); if (!File.Exists(x)) continue;
                        var m = Value.Match(File.ReadAllText(x)); if (!m.Success) continue;
                        var save = m.Groups[1].Value.Replace("&amp;", "&").Replace("&apos;", "'").Replace("&quot;", "\"").Replace("&lt;", "<").Replace("&gt;", ">");
                        var d = FromSaveFolder(Path.GetDirectoryName(save.Replace('/', Path.DirectorySeparatorChar)));
                        if (d != null) return d;
                    }
            }
            catch { }
            return null;
        }

        static string Remembered()
        {
            try { var f = RememberFile; if (f == null || !File.Exists(f)) return null; var p = File.ReadAllText(f).Trim(); return LooksLikeUserDir(p) ? Full(p) : null; }
            catch { return null; }
        }
        static void Remember(string p)
        {
            try { var f = RememberFile; if (f == null || !Directory.Exists(StateDir)) return; if (File.Exists(f) && File.ReadAllText(f).Trim() == p) return; File.WriteAllText(f, p); }
            catch { }
        }

        // the save file a load or save record names: the game's own folder, name and extension first, then a full path,
        // then the name in the folders below
        internal static string SaveFrom(IEnumerable<KeyValuePair<uint, string>> fields)
        {
            string folder = "", name = "", ext = "", full = null, found = null;
            foreach (var kv in fields)
            {
                var s = kv.Value ?? "";
                if (kv.Key == KeyFolder) folder = s;
                else if (kv.Key == KeyName) name = s;
                else if (kv.Key == KeyExt) ext = s;
                else if (full == null && s.EndsWith(".fm", StringComparison.OrdinalIgnoreCase)) full = s;
            }
            try
            {
                if (folder.Length > 0 && name.Length > 0) { var p = Path.Combine(folder.Replace('/', Path.DirectorySeparatorChar), name + (ext.Length > 0 ? ext : ".fm")); if (File.Exists(p)) found = p; }
                if (found == null && full != null && File.Exists(full)) found = full;
                if (found == null && name.Length > 0 && name.Length < 200 && name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0)
                    foreach (var d in GamesDirs().ToList()) { var p = Path.Combine(d, name + ".fm"); if (File.Exists(p)) { found = p; break; } }
            }
            catch { }
            if (found == null) return null;
            found = Full(found);
            Seen(found);
            return found;
        }

        // a save the game named: its folder is searched first from now on, and the user folder above it is kept
        internal static void Seen(string savePath)
        {
            try
            {
                var dir = Path.GetDirectoryName(Full(savePath)); if (string.IsNullOrEmpty(dir)) return;
                SeenFolder = dir;
                var u = FromSaveFolder(dir);
                if (u != null) { user = u; how = "the save the game loaded"; Remember(u); }
            }
            catch { }
        }

        internal static IEnumerable<string> GamesDirs()
        {
            var had = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var d in new[] { SeenFolder, Path.Combine(UserDir(), "games"), Path.Combine(DefaultUserDir, "games"), CloudGames })
            {
                if (string.IsNullOrEmpty(d)) continue;
                string f; try { f = Full(d); } catch { continue; }
                if (Directory.Exists(f) && had.Add(f)) yield return f;
            }
        }

        // the newest save file in those folders, written within the window (a zero window = any age)
        internal static string Newest(TimeSpan within)
        {
            FileInfo best = null;
            foreach (var d in GamesDirs().ToList())
                try { foreach (var f in new DirectoryInfo(d).GetFiles("*.fm")) if (best == null || f.LastWriteTimeUtc > best.LastWriteTimeUtc) best = f; } catch { }
            if (best == null) return null;
            if (within != TimeSpan.Zero && DateTime.UtcNow - best.LastWriteTimeUtc > within) return null;
            return best.FullName;
        }

        static string Full(string p)
        {
            var f = Path.GetFullPath(p.Replace('/', Path.DirectorySeparatorChar));
            var root = Path.GetPathRoot(f);
            return f.Length > (root?.Length ?? 0) ? f.TrimEnd(Path.DirectorySeparatorChar) : f;
        }
    }
}
