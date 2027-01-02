using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

public enum JourneySlot { Automatic, Manual }

public static class JourneyFiles
{
    static string PathFor(string key) => Path.Combine(Application.persistentDataPath, Hash(key) + ".journey");
    static string Hash(string payload)
    {
        using var sha = SHA256.Create();
        return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(payload))).Replace("-", "");
    }

    const string Auto = ".auto";

    public static bool Exists(string key, JourneySlot? slot = null)
    {
        string path = PathFor(key);
        return (slot != JourneySlot.Manual && (File.Exists(path+Auto) || File.Exists(path+Auto+".bak"))) ||
            (slot != JourneySlot.Automatic && (File.Exists(path) || File.Exists(path+".bak") || PlayerPrefs.HasKey(key)));
    }

    static DateTime Written(string path)
    {
        try { return File.GetLastWriteTimeUtc(path); }
        catch (IOException) { return DateTime.MinValue; }
        catch (UnauthorizedAccessException) { return DateTime.MinValue; }
    }

    static string Read(string path)
    {
        try
        {
            if (!File.Exists(path) || new FileInfo(path).Length > 4194304) return null;
            string data = File.ReadAllText(path);
            if (data.Length < 66 || data[64] != '\n') return null;
            string payload = data.Substring(65);
            return Hash(payload) == data.Substring(0,64) ? payload : null;
        }
        catch (IOException) { return null; }
        catch (UnauthorizedAccessException) { return null; }
    }

    public static bool Load(string key, Func<string,bool> restore) => Load(key, null, restore, out _);

    public static bool Load(string key, JourneySlot? slot, Func<string,bool> restore, out DateTime written)
    {
        string path = PathFor(key);
        // An explicit choice can only recover from its own backup. Legacy saves are manual.
        var candidates = slot switch
        {
            JourneySlot.Automatic => new[]{path+Auto,path+Auto+".bak"},
            JourneySlot.Manual => new[]{path,path+".bak"},
            _ => new[]{path,path+Auto,path+".bak",path+Auto+".bak"}
        };
        written = DateTime.MinValue;
        foreach (var candidate in candidates.Where(File.Exists).Select(p => (path:p, time:Written(p))).OrderByDescending(c => c.time))
        {
            var json = Read(candidate.path);
            if (json == null || !restore(json)) continue;
            written = candidate.time;
            return true;
        }
        return slot != JourneySlot.Automatic && PlayerPrefs.HasKey(key) && restore(PlayerPrefs.GetString(key));
    }

    public static bool Write(string key, string json, bool automatic = false)
    {
        string path = PathFor(key) + (automatic ? Auto : "");
        string temp = path+".tmp";
        try
        {
            File.WriteAllText(temp, Hash(json)+"\n"+json);
            if (Read(temp) != json) return false;
            if (File.Exists(path)) File.Replace(temp,path,Read(path)==null ? null : path+".bak");
            else File.Move(temp,path);
            if (Read(path+".bak")==null) File.Copy(path,path+".bak",true);
            return true;
        }
        catch (IOException) { return false; }
        catch (UnauthorizedAccessException) { return false; }
    }

#if UNITY_EDITOR
    public static string TestPath(string key, bool automatic = false) => PathFor(key) + (automatic ? Auto : "");
    public static void RemoveTestSlot(string key)
    {
        if (!key.StartsWith("TECHIN.test.", StringComparison.Ordinal)) throw new ArgumentException();
        foreach (var slot in new[]{PathFor(key),PathFor(key)+Auto})
            foreach (var suffix in new[]{"",".bak",".tmp"}) File.Delete(slot+suffix);
    }
#endif
}
