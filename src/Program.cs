// ============================================================================
// ULTIMATE BOSS BATTLE - Complete C# Implementation
// ============================================================================

using System;
using System.Text;

public class BossApi : IBossApi
{
    public int BossHP { get; set; } = 10000;
    public int PlayerHP { get; set; } = 100;
    public int ActionPoints { get; set; } = 100;
    public float DistanceToPlayer { get; set; } = 100f;
    public int EnrageThreshold { get; set; } = 3000;
    public int RageMeter { get; set; }
    public int TacticalValue { get; set; } = 50;
    public int FreezeDuration { get; set; }
    public int ThreatLevel { get; set; }
    public int StatusType { get; set; }
    
    private readonly Random _random = new();
    private readonly StringBuilder _log = new();
    
    public string GetLog() => _log.ToString();
    public void ClearLog() => _log.Clear();
    
    private void Log(string msg) => _log.AppendLine($"  │ {msg}");
    
    // Idle
    public void on_idle_enter() => Log("IDLE: Boss awakens...");
    public void on_idle_exit() => Log("IDLE: Player detected!");
    public void scan_for_player() { DistanceToPlayer = _random.Next(10, 50); Log("IDLE: Scanning..."); }
    
    // Stances
    public void on_enter_defensive() => Log("STANCE: [DEFENSIVE]");
    public void on_exit_defensive() => Log("STANCE: Exiting defensive");
    public void maintain_defensive_form() => Log("STANCE: [Defensive] Blocking...");
    public void on_enter_aggressive() => Log("STANCE: [AGGRESSIVE]");
    public void on_exit_aggressive() => Log("STANCE: Exiting aggressive");
    public void maintain_aggressive_form() => Log("STANCE: [Aggressive] Attacking!");
    public void on_enter_balanced() => Log("STANCE: [BALANCED]");
    public void on_exit_balanced() => Log("STANCE: Exiting balanced");
    public void maintain_balanced_form() => Log("STANCE: [Balanced] Evaluating...");
    
    // Approach
    public void on_approach_start() => Log($"APPROACH: Moving ({DistanceToPlayer:F0}m)...");
    public void on_approach_end() => Log("APPROACH: Reached!");
    public void move_toward_player() { DistanceToPlayer -= 5; if (DistanceToPlayer < 0) DistanceToPlayer = 0; Log($"APPROACH: {DistanceToPlayer:F0}m"); }
    
    // Engage
    public void on_engage_enter() => Log("ENGAGE: Evaluating...");
    public void evaluate_player_threat() { ThreatLevel = _random.Next(20, 100); Log($"ENGAGE: Threat: {ThreatLevel}"); }
    
    // Melee
    public void on_melee_basic_start() => Log("MELEE: Basic swing!");
    public void on_melee_basic_end() => Log("MELEE: Swing done");
    public void on_heavy_strike_start() => Log("MELEE: Heavy strike!");
    public void on_heavy_strike_end() => Log("MELEE: Heavy released!");
    
    // Ranged
    public void on_ranged_basic_start() => Log("RANGED: Drawing bow...");
    public void on_ranged_basic_end() => Log("RANGED: Ready");
    public void aim_at_player() => Log($"RANGED: Aiming ({DistanceToPlayer}m)...");
    public void on_spread_shot() => Log("RANGED: Spread shot!");
    public void on_spread_shot_end() => Log("RANGED: Done");
    
    // Special
    public void on_fire_breath_start() => Log("SPECIAL: [FIRE]");
    public void on_fire_breath_end() => Log("SPECIAL: [FIRE] done");
    public void channel_fire() => Log("SPECIAL: [FIRE] Burning!");
    public void on_ice_blast_start() => Log("SPECIAL: [ICE]");
    public void on_ice_blast_end() => Log("SPECIAL: [ICE] done");
    public void channel_ice() { FreezeDuration = 2; Log("SPECIAL: [ICE] Frozen!"); }
    public void on_lightning_storm_start() => Log("SPECIAL: [LIGHTNING]");
    public void on_lightning_storm_end() => Log("SPECIAL: [LIGHTNING] done");
    public void track_lightning() => Log("SPECIAL: [LIGHTNING] *CRACK*");
    
    // Status
    public void on_no_effect_enter() { }
    public void check_for_effects() => Log("STATUS: Checking effects...");
    public void on_poison_start() => Log("STATUS: [POISON]");
    public void on_poison_end() => Log("STATUS: [POISON] Cured");
    public void poison_tick() { BossHP -= 100; Log($"STATUS: [POISON] {BossHP} HP"); }
    public void on_burn_start() => Log("STATUS: [BURN]");
    public void on_burn_end() => Log("STATUS: [BURN] Extinguished");
    public void burn_tick() { BossHP -= 150; Log($"STATUS: [BURN] {BossHP} HP"); }
    public void on_freeze_start() { FreezeDuration = 3; Log("STATUS: [FROZEN]"); }
    public void on_freeze_end() => Log("STATUS: [FROZEN] Thawed");
    public void frozen_check() { FreezeDuration--; Log($"STATUS: [FROZEN] {FreezeDuration} turns"); }
    public void on_stun_start() => Log("STATUS: [STUNNED]");
    public void on_stun_end() => Log("STATUS: [STUNNED] Recovered");
    public void stun_recovery() => Log("STATUS: [STUNNED] Recovering...");
    
    // Weakened
    public void on_weakened_enter() => Log($"WEAKENED: {BossHP}/10000!");
    public void on_weakened_exit() => Log("WEAKENED: Recovered");
    public void weakened_behavior() { RageMeter += 10; BossHP += 50; Log($"WEAKENED: Rage {RageMeter}%"); }
    public void on_rage_mode_start() => Log("RAGE: ══════════════════");
    public void on_rage_mode_end() => Log("RAGE: ══════════════════");
    public void rage_attack_pattern() => Log($"RAGE: {RageMeter}% POWER!");
    
    // Defeated
    public void on_death_animation() => Log("DEFEATED: Falls...");
    public void on_death_animation_end() => Log("DEFEATED: Final breath...");
    public void death_animation_tick() => Log("DEFEATED: Fading...");
    public void on_dead_idle() => Log("DEFEATED: Lying...");
    public void wait_for_respawn() => Log("DEFEATED: Waiting...");
    public void on_respawn_start() => Log("DEFEATED: Respawning!");
    public void on_respawn_end() => Log("DEFEATED: Respawned!");
    public void respawn_progress() { BossHP += 500; if (BossHP > 10000) BossHP = 10000; Log($"DEFEATED: {BossHP}/10000"); }
}

public class Program
{
    public static void Main()
    {
        Console.Clear();
        Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║     ULTIMATE BOSS BATTLE - StateSmith C# Demo             ║");
        Console.WriteLine("║     4-Level Hierarchy • Guards • Self-Transitions          ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
        Console.WriteLine();
        
        var api = new BossApi();
        var sm = new UltimateBossBattle(api);
        
        Console.WriteLine("▶ Starting Boss AI...");
        sm.Start();
        PrintState("Initial", api);
        
        Console.WriteLine("\n═════════════════════════ COMBAT ═════════════════════════");
        
        sm.DispatchEvent(UltimateBossBattle.EventId.PLAYER_DETECTED);
        PrintState("Player Detected", api);
        
        sm.DispatchEvent(UltimateBossBattle.EventId.COMBAT_START);
        PrintState("Combat Start", api);
        
        sm.DispatchEvent(UltimateBossBattle.EventId.POSITION_UPDATE);
        PrintState("Approaching", api);
        
        api.DistanceToPlayer = 3;
        sm.DispatchEvent(UltimateBossBattle.EventId.ARRIVED);
        PrintState("Arrived", api);
        
        sm.DispatchEvent(UltimateBossBattle.EventId.EVALUATION_COMPLETE);
        PrintState("Evaluated", api);
        
        sm.DispatchEvent(UltimateBossBattle.EventId.INITIATE_ATTACK);
        PrintState("Attacking", api);
        
        sm.DispatchEvent(UltimateBossBattle.EventId.COMBO_INPUT);
        PrintState("Heavy Strike", api);
        
        sm.DispatchEvent(UltimateBossBattle.EventId.HEAVY_RELEASE);
        PrintState("Heavy Done", api);
        
        sm.DispatchEvent(UltimateBossBattle.EventId.ATTACK_COMPLETE);
        sm.DispatchEvent(UltimateBossBattle.EventId.TACTICAL_UPDATE);
        PrintState("Stance Switch", api);
        
        // Damage
        api.BossHP = 2500;
        sm.DispatchEvent(UltimateBossBattle.EventId.DAMAGED);
        PrintState("Damaged (25%)", api);
        
        // Stunned
        sm.DispatchEvent(UltimateBossBattle.EventId.STUN_EVT);
        PrintState("Stunned", api);
        
        sm.DispatchEvent(UltimateBossBattle.EventId.EXIT_STUN);
        PrintState("Recovered", api);
        
        // Special attacks
        sm.DispatchEvent(UltimateBossBattle.EventId.ENGAGE_PLAYER);
        sm.DispatchEvent(UltimateBossBattle.EventId.SELECT_ATTACK);
        PrintState("Special (Fire)", api);
        
        sm.DispatchEvent(UltimateBossBattle.EventId.FIRE_COMPLETE);
        sm.DispatchEvent(UltimateBossBattle.EventId.ELEMENT_SHIFT);
        PrintState("Element: Ice", api);
        
        sm.DispatchEvent(UltimateBossBattle.EventId.ICE_COMPLETE);
        sm.DispatchEvent(UltimateBossBattle.EventId.ELEMENT_SHIFT);
        PrintState("Element: Lightning", api);
        
        sm.DispatchEvent(UltimateBossBattle.EventId.STORM_COMPLETE);
        PrintState("Storm Done", api);
        
        sm.DispatchEvent(UltimateBossBattle.EventId.ATTACK_COMPLETE);
        PrintState("Attack Done", api);
        
        Console.WriteLine("\n╔══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                    DEMO COMPLETE!                          ║");
        Console.WriteLine("║                                                            ║");
        Console.WriteLine("║  Features: 4-level hierarchy, guards, self-transitions  ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
    }
    
    static void PrintState(string phase, BossApi api)
    {
        Console.WriteLine($"\n─── {phase} ──────────────────────────────");
        Console.Write(api.GetLog());
        Console.WriteLine($"Boss HP: {api.BossHP}/10000 | Dist: {api.DistanceToPlayer:F0}m");
        api.ClearLog();
    }
}