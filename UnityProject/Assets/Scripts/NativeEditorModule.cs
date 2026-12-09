#if UNITY_EDITOR_OSX
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
namespace DungeoHero {
    // The macOS editor can keep native modules mapped across Play sessions.
    internal static class NativeEditorModule {
        [DllImport("/usr/lib/libSystem.B.dylib",CallingConvention=CallingConvention.Cdecl)] static extern IntPtr dlopen(string path,int flags);
        [DllImport("/usr/lib/libSystem.B.dylib",CallingConvention=CallingConvention.Cdecl)] static extern IntPtr dlsym(IntPtr module,string name);
        [DllImport("/usr/lib/libSystem.B.dylib",CallingConvention=CallingConvention.Cdecl)] static extern IntPtr dlerror();
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] internal delegate int NoArgs();
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] internal delegate int OneInt(int a);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] internal delegate int TwoInts(int a,int b);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] internal delegate int ThreeInts(int a,int b,int c);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] internal delegate void Release(int handle);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] internal delegate int ReadStats(int handle,out HeroStats stats);
        // Keep module and delegates alive for every native handle in the managed domain.
        // Do not dlclose while Unity may still invoke destruction callbacks.
        static readonly IntPtr module;
        internal static readonly NoArgs Version,ActiveHandles;
        internal static readonly OneInt Create,Potion,GivePotion,AddPotion,Rest;
        internal static readonly TwoInts Attack,Damage;
        internal static readonly ThreeInts AttackScaled;
        internal static readonly Release Destroy;
        internal static readonly ReadStats Stats;
        static NativeEditorModule(){
            string source=Path.GetFullPath(Path.Combine(UnityEngine.Application.dataPath,"Plugins/macOS/libdungeo_native_v5.dylib"));
            if(!File.Exists(source))throw new DllNotFoundException("Native editor module is missing: "+source);
            string path=EditorCopy(source);
            module=dlopen(path,2|4); // RTLD_NOW | RTLD_LOCAL.
            if(module==IntPtr.Zero)throw new DllNotFoundException("Cannot load native editor module: "+path+". "+Marshal.PtrToStringAnsi(dlerror()));
            Version=Bind<NoArgs>("dh_version");ActiveHandles=Bind<NoArgs>("dh_active_handles");Create=Bind<OneInt>("dh_create");Destroy=Bind<Release>("dh_destroy");Stats=Bind<ReadStats>("dh_stats");Attack=Bind<TwoInts>("dh_attack");AttackScaled=Bind<ThreeInts>("dh_attack_scaled");Damage=Bind<TwoInts>("dh_damage");Potion=Bind<OneInt>("dh_potion");GivePotion=Bind<OneInt>("dh_give_potion");AddPotion=Bind<OneInt>("dh_add_potion");Rest=Bind<OneInt>("dh_rest");
            UnityEngine.Debug.Log("DUNGEO_EDITOR_NATIVE_LOADED "+path);
        }
        static string EditorCopy(string source){
            // A new binary must get a new path so dyld does not reuse a mapped image.
            byte[] contents=File.ReadAllBytes(source);
            string hash;
            using(var sha=SHA256.Create())hash=BitConverter.ToString(sha.ComputeHash(contents)).Replace("-","").ToLowerInvariant();
            string project=Path.GetDirectoryName(UnityEngine.Application.dataPath);
            string folder=Path.Combine(project,"Library","DungeoNative",hash);
            Directory.CreateDirectory(folder);
            string path=Path.Combine(folder,Path.GetFileName(source));
            if(!File.Exists(path)){
                string pending=path+"."+Guid.NewGuid().ToString("N")+".tmp";
                try{
                    File.WriteAllBytes(pending,contents);
                    try{File.Move(pending,path);}
                    catch(IOException) when(File.Exists(path)){ }
                }finally{
                    if(File.Exists(pending))File.Delete(pending);
                }
            }
            return path;
        }
        static T Bind<T>(string name) where T:Delegate {IntPtr address=dlsym(module,name);if(address==IntPtr.Zero)throw new EntryPointNotFoundException("Native module export missing: "+name);return Marshal.GetDelegateForFunctionPointer<T>(address);}
    }
}
#endif
