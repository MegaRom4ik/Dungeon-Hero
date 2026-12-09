using System;
using System.Runtime.InteropServices;

namespace DungeoHero {
    [StructLayout(LayoutKind.Sequential)]
    public struct HeroStats {
        public int Health, MaxHealth, Damage, Level, Experience, Potions;
    }
    // C ABI: only integer handles and a fixed-size blittable structure cross the boundary.
    public sealed class NativeActor : IDisposable {
        // Separate loader identity from the earlier module cached by an open Unity Editor.
        const string Library = "dungeo_native_v5";
#if UNITY_EDITOR_OSX
        // Unity retains plugin-name mappings between Play sessions after native asset renames.
        // Resolve the current file directly in the macOS editor; players use Unity's plugin loader.
        static int dh_version()=>NativeEditorModule.Version();
        static int dh_create(int kind)=>NativeEditorModule.Create(kind);
        static void dh_destroy(int handle)=>NativeEditorModule.Destroy(handle);
        static int dh_stats(int handle,out HeroStats stats)=>NativeEditorModule.Stats(handle,out stats);
        static int dh_attack(int attacker,int target)=>NativeEditorModule.Attack(attacker,target);
        static int dh_attack_scaled(int attacker,int target,int percent)=>NativeEditorModule.AttackScaled(attacker,target,percent);
        static int dh_damage(int target,int amount)=>NativeEditorModule.Damage(target,amount);
        static int dh_potion(int player)=>NativeEditorModule.Potion(player);
        static int dh_give_potion(int player)=>NativeEditorModule.GivePotion(player);
        static int dh_add_potion(int player)=>NativeEditorModule.AddPotion(player);
        static int dh_rest(int player)=>NativeEditorModule.Rest(player);
        public static int dh_active_handles()=>NativeEditorModule.ActiveHandles();
#else
        [DllImport(Library, CallingConvention=CallingConvention.Cdecl)] static extern int dh_version();
        [DllImport(Library, CallingConvention=CallingConvention.Cdecl)] static extern int dh_create(int kind);
        [DllImport(Library, CallingConvention=CallingConvention.Cdecl)] static extern void dh_destroy(int handle);
        [DllImport(Library, CallingConvention=CallingConvention.Cdecl)] static extern int dh_stats(int handle, out HeroStats stats);
        [DllImport(Library, CallingConvention=CallingConvention.Cdecl)] static extern int dh_attack(int attacker, int target);
        [DllImport(Library, CallingConvention=CallingConvention.Cdecl)] static extern int dh_attack_scaled(int attacker,int target,int percent);
        [DllImport(Library, CallingConvention=CallingConvention.Cdecl)] static extern int dh_damage(int target, int amount);
        [DllImport(Library, CallingConvention=CallingConvention.Cdecl)] static extern int dh_potion(int player);
        [DllImport(Library, CallingConvention=CallingConvention.Cdecl)] static extern int dh_give_potion(int player);
        [DllImport(Library, CallingConvention=CallingConvention.Cdecl)] static extern int dh_add_potion(int player);
        [DllImport(Library, CallingConvention=CallingConvention.Cdecl)] static extern int dh_rest(int player);
        [DllImport(Library, CallingConvention=CallingConvention.Cdecl)] public static extern int dh_active_handles();
#endif
        int handle;
        public NativeActor(int kind) {
            if (dh_version()!=1) throw new InvalidOperationException("C++ plugin API version mismatch.");
            handle=dh_create(kind);
            if(handle<=0) throw new InvalidOperationException($"C++ actor creation failed (kind={kind}).");
        }
        void EnsureAlive() { if(handle==0) throw new ObjectDisposedException(nameof(NativeActor)); }
        public HeroStats Stats {
            get { EnsureAlive(); if(dh_stats(handle,out HeroStats s)!=0) throw new InvalidOperationException("Invalid native actor handle."); return s; }
        }
        static int Result(int value) { if(value<0) throw new InvalidOperationException("Native API rejected a handle."); return value; }
        public int Strike(NativeActor target) { EnsureAlive();target.EnsureAlive();return Result(dh_attack(handle,target.handle)); }
        public int StrikeScaled(NativeActor target,int percent) { EnsureAlive();target.EnsureAlive();return Result(dh_attack_scaled(handle,target.handle,percent)); }
        public int Damage(int amount) { EnsureAlive();return Result(dh_damage(handle,amount)); }
        public int Drink() { EnsureAlive();return Result(dh_potion(handle)); }
        public bool GivePotion() { EnsureAlive();return Result(dh_give_potion(handle))==1; }
        public bool AddPotion() { EnsureAlive();return Result(dh_add_potion(handle))==1; }
        public int Rest() { EnsureAlive();return Result(dh_rest(handle)); }
        public void Dispose() { if(handle!=0) { dh_destroy(handle); handle=0; } }
    }
}
