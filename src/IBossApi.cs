// ============================================================================
// ULTIMATE BOSS BATTLE - IBossApi Interface
// ============================================================================
// Implement this interface to create your boss AI logic!
// All properties and callbacks are called by the generated state machine.
// ============================================================================

public interface IBossApi
{
    // Stats that the state machine reads
    int BossHP { get; }
    int PlayerHP { get; }
    int ActionPoints { get; }
    float DistanceToPlayer { get; }
    int EnrageThreshold { get; }
    int RageMeter { get; }
    int FreezeDuration { get; }
    int ThreatLevel { get; }
    int StatusType { get; }
    int TacticalValue { get; }
    
    // Idle
    void on_idle_enter();
    void on_idle_exit();
    void scan_for_player();
    
    // Stances
    void on_enter_defensive();
    void on_exit_defensive();
    void maintain_defensive_form();
    void on_enter_aggressive();
    void on_exit_aggressive();
    void maintain_aggressive_form();
    void on_enter_balanced();
    void on_exit_balanced();
    void maintain_balanced_form();
    
    // Approach
    void on_approach_start();
    void on_approach_end();
    void move_toward_player();
    
    // Engage
    void on_engage_enter();
    void evaluate_player_threat();
    
    // Melee
    void on_melee_basic_start();
    void on_melee_basic_end();
    void on_heavy_strike_start();
    void on_heavy_strike_end();
    
    // Ranged
    void on_ranged_basic_start();
    void on_ranged_basic_end();
    void aim_at_player();
    void on_spread_shot();
    void on_spread_shot_end();
    
    // Special
    void on_fire_breath_start();
    void on_fire_breath_end();
    void channel_fire();
    void on_ice_blast_start();
    void on_ice_blast_end();
    void channel_ice();
    void on_lightning_storm_start();
    void on_lightning_storm_end();
    void track_lightning();
    
    // Status
    void on_no_effect_enter();
    void check_for_effects();
    void on_poison_start();
    void on_poison_end();
    void poison_tick();
    void on_burn_start();
    void on_burn_end();
    void burn_tick();
    void on_freeze_start();
    void on_freeze_end();
    void frozen_check();
    void on_stun_start();
    void on_stun_end();
    void stun_recovery();
    
    // Weakened
    void on_weakened_enter();
    void on_weakened_exit();
    void weakened_behavior();
    void on_rage_mode_start();
    void on_rage_mode_end();
    void rage_attack_pattern();
    
    // Defeated
    void on_death_animation();
    void on_death_animation_end();
    void death_animation_tick();
    void on_dead_idle();
    void wait_for_respawn();
    void on_respawn_start();
    void on_respawn_end();
    void respawn_progress();
}