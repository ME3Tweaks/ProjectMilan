// Source: ME3, Patch_SFXHostMigrationMP
// Decompiled 11/23/2026 10:55:53 PM
// MILAN CHANGE - 11/29/2026 - Mgamerz
// Client payout transfers across host migration since host is not trustworthy
Class SFXHostMigrationMP extends SFXHostMigration
    transient;

struct HMMatch 
{
    var SFXWaveCoordinator.WaveEventInfo Wave;
    var SFXHostMigrationMP.HMGame Game;
    var array<SFXHostMigrationMP.HMPlayer> Players;
    var bool bValidGame;
    var bool bValidPlayers;
    var bool bValidWave;
    var bool bIsMissionComplete;
    
    structdefaultproperties
    {
        Game = {
                SquadMedals = (), 
                PrivacySetting = 0, 
                MapSetting = 0, 
                EnemySetting = 0, 
                DifficultySetting = 0, 
                bRandomMap = FALSE, 
                bRandomEnemy = FALSE
               }
    }
};
struct HMGame 
{
    var array<int> SquadMedals;
    var int PrivacySetting;
    var int MapSetting;
    var int EnemySetting;
    var int DifficultySetting;
    var bool bRandomMap;
    var bool bRandomEnemy;
    
    structdefaultproperties
    {
        PrivacySetting = 0
    }
};
struct HMPlayer 
{
    var OnlineSubsystem.UniqueNetId NetId;
    var string PlayerName;
    var array<int> PlayerMedals;
    var array<SFXSaveManagerMP.ActiveMatchConsumable> ActiveMatchConsumables;
    var SFXPRI.ScoreInfo Score;
};

var SFXHostMigrationMP.HMMatch Match;
// MILAN CHANGE - 11/29/2026 - Mgamerz
// Local credits
var transient float SavedLocalCredits;
var transient bool bSavedLocalCreditsValid;
// MILAN CHANGE - Mgamerz - 2026-12-21
// The local player's consumables, for host migration restoration
var transient array<SFXSaveManagerMP.ActiveMatchConsumable> SavedLocalConsumables;
// END MILAN CHANGE

public function bool CanRestoreWave()
{
    return bNeedRestoration && Match.bValidWave;
}
public function bool FindPlayer(out SFXHostMigrationMP.HMPlayer OutPlayer, OnlineSubsystem.UniqueNetId NetId, string PlayerName)
{
    local SFXHostMigrationMP.HMPlayer Player;
    
    foreach Match.Players(Player, )
    {
        if (Class'OnlineSubsystem'.static.AreUniqueNetIdsEqual(Player.NetId, NetId) && Player.PlayerName == PlayerName)
        {
            OutPlayer = Player;
            return TRUE;
        }
    }
    return FALSE;
}
public function SFXWaveCoordinator.WaveEventInfo GetWaveToRestore()
{
    return Match.Wave;
}
public function bool HasCompleteAndValidState(SFXGRI GRI)
{
    if (GRI != None && Match.bValidGame && Match.bValidPlayers)
    {
        return GRI.IsA('SFXGRIMP_Lobby') || Match.bValidWave;
    }
    return FALSE;
}
public function InvalidateAll()
{
    Match.bValidPlayers = FALSE;
    Match.bValidWave = FALSE;
    Match.bValidGame = FALSE;
    // MILAN CHANGE - 11/29/2026 - Mgamerz
    bSavedLocalCreditsValid = FALSE;
    SavedLocalConsumables.Length = 0;
    // END MILAN CHANGE
}
public function ResetWaveToRestore()
{
    local int i;

    // MILAN CHANGE - 11/29/2026 - Mgamerz
    SavedLocalCredits = 0.0;
    bSavedLocalCreditsValid = FALSE;
    SavedLocalConsumables.Length = 0;
    // END MILAN CHANGE
    Match.Wave.HordeWaveIndex = 0;
    Match.Wave.OperationWaveIndex = 0;
    Match.Wave.HordeWaveType = None;
    Match.Wave.WaveNumber = 0;
    Match.Game.SquadMedals.Length = 0;
    for (i = 0; i < Match.Players.Length; i++)
    {
        Match.Players[i].Score.Score = 0.0;
        Match.Players[i].Score.Credits = 0.0;
        Match.Players[i].PlayerMedals.Length = 0;
        // MILAN CHANGE - Mgamerz - 12/21/2026 - Clear consumables
        Match.Players[i].ActiveMatchConsumables.Length = 0;
        // END MILAN CHANGE
    }
}
public function RestorePRI(SFXPRI PRI)
{
    local SFXPRIMP PRIMP;
    local SFXHostMigrationMP.HMPlayer Player;
    local int i;
    
    PRIMP = SFXPRIMP(PRI);
    if (bNeedRestoration && Match.bValidPlayers && PRIMP != None)
    {
        if (FindPlayer(Player, PRIMP.UniqueId, PRIMP.PlayerName))
        {
            PRIMP.AddPoints(Player.Score.Score);
            PRIMP.AddCredits(Player.Score.Credits);
            for (i = 0; i < Player.PlayerMedals.Length; i++)
            {
                PRIMP.AddPlayerMedal(Player.PlayerMedals[i], , FALSE);
            }
            for (i = 0; i < Player.ActiveMatchConsumables.Length; i++)
            {
                PRIMP.AddActiveMatchConsumable(Player.ActiveMatchConsumables[i].ClassNameID, Player.ActiveMatchConsumables[i].Value);
            }
        }
    }
}
public function SaveGRI(SFXGRI GRI)
{
    local PlayerReplicationInfo PRI;
    local SFXPRIMP PRIMP;
    local SFXHostMigrationMP.HMPlayer Player;
    local SFXGRIMP GRIMP;
    local SFXGRIMP_Lobby GRILobby;
    local int i;

    // MILAN CHANGE - 11/29/2026 - Mgamerz
    SaveLocalCredits(GRI);
    // END MILAN CHANGE
    if (bNeedRestoration)
    {
        return;
    }
    Match.bValidGame = FALSE;
    GRIMP = SFXGRIMP(GRI);
    if (GRIMP != None)
    {
        Match.bValidGame = TRUE;
        Match.Game.PrivacySetting = GRIMP.PrivacySetting;
        Match.Game.MapSetting = GRIMP.MapSetting;
        Match.Game.bRandomMap = GRIMP.bRandomMap;
        Match.Game.EnemySetting = GRIMP.EnemySetting;
        Match.Game.bRandomEnemy = GRIMP.bRandomEnemy;
        Match.Game.DifficultySetting = GRIMP.DifficultySetting;
        Match.Game.SquadMedals.Length = 10;
        for (i = 0; i < Match.Game.SquadMedals.Length; i++)
        {
            Match.Game.SquadMedals[i] = GRIMP.SquadMedals[i];
        }
        Match.bIsMissionComplete = GRIMP.bIsMissionComplete;
    }
    else
    {
        GRILobby = SFXGRIMP_Lobby(GRI);
        if (GRILobby != None)
        {
            Match.bValidGame = TRUE;
            Match.Game.PrivacySetting = GRILobby.PrivacySetting;
            Match.Game.MapSetting = GRILobby.MapSetting;
            Match.Game.bRandomMap = GRILobby.bRandomMap;
            Match.Game.EnemySetting = GRILobby.EnemySetting;
            Match.Game.bRandomEnemy = GRILobby.bRandomEnemy;
            Match.Game.DifficultySetting = GRILobby.DifficultySetting;
        }
    }
    Match.Players.Length = 0;
    foreach GRI.PRIArray(PRI, )
    {
        PRIMP = SFXPRIMP(PRI);
        if (PRIMP != None && PRIMP.PlayerID != 0)
        {
            Player.NetId = PRIMP.UniqueId;
            Player.PlayerName = PRIMP.PlayerName;
            Player.Score = PRIMP.ReplicatedScoreInfo;
            Player.PlayerMedals.Length = 10;
            for (i = 0; i < Player.PlayerMedals.Length; i++)
            {
                Player.PlayerMedals[i] = PRIMP.PlayerMedals[i];
            }
            PRIMP.GetActiveMatchConsumables(Player.ActiveMatchConsumables);
            Match.Players.AddItem(Player);
        }
    }
    Match.bValidPlayers = Match.Players.Length > 0;
}
// MILAN CHANGE - 11/29/2026 - Mgamerz
// Restore client credits
public function SaveLocalCredits(SFXGRI GRI)
{
    local SFXPRIMP LocalPRI;
    local PlayerController LocalPC;

    if (SFXGRIMP(GRI) == None)
    {
        return;
    }
    LocalPC = GRI.WorldInfo.GetALocalPlayerController();
    if (LocalPC == None)
    {
        return;
    }
    LocalPRI = SFXPRIMP(LocalPC.PlayerReplicationInfo);
    if (LocalPRI == None)
    {
        return;
    }
    LocalPRI.SeedLocalCreditsFromHostMigration();
    LocalPRI.CommitPendingLocalCredits();
    if (bNeedRestoration)
    {
        return;
    }
    SavedLocalCredits = LocalPRI.LocalCreditsEarned;
    bSavedLocalCreditsValid = TRUE;
}
public function SeedLocalCredits(SFXPRIMP PRI)
{
    if (PRI == None || !bNeedRestoration || !bSavedLocalCreditsValid)
    {
        return;
    }
    PRI.LocalCreditsEarned += SavedLocalCredits;
    LogInternal("Restored " $ SavedLocalCredits $ " credits after host migration", );
}
// MILAN CHANGE - Mgamerz - 12/21/2026
// Restore client match consumables
public function SaveLocalConsumables(SFXPRIMP PRI)
{
    PRI.GetActiveMatchConsumables(SavedLocalConsumables);
}
// Restores host-migrated saved data on entry to the level
// DO NOT RENAME - used by MilanHost!
public function RestoreLocalPlayer(SFXPRIMP PRI)
{
    local int i;

    if (!bNeedRestoration || PRI == None)
    {
        return;
    }
    if (SFXGRIMP(PRI.WorldInfo.GRI) != None)
    {
        PRI.SeedLocalCreditsFromHostMigration();
        for (i = 0; i < SavedLocalConsumables.Length; i++)
        {
            if (SavedLocalConsumables[i].ClassNameID != 0 && SavedLocalConsumables[i].bShouldDeactivateAfterMatch)
            {
                PRI.RestorePaidMatchConsumable(SavedLocalConsumables[i].ClassNameID, SavedLocalConsumables[i].Value);
            }
        }
        if (PRI.Role < ENetRole.ROLE_Authority)
        {
            bNeedRestoration = FALSE;
        }
    }
    else if (PRI.Role < ENetRole.ROLE_Authority)
    {
        EnableRestoration(FALSE);
        SaveGRI(SFXGRI(PRI.WorldInfo.GRI));
    }
}
// END MILAN CHANGE
public function SetWaveToRestore(SFXWaveCoordinator.WaveEventInfo InWave)
{
    Match.bValidWave = TRUE;
    Match.Wave = InWave;
}
public function bool IsReadyToStartMatch(int ConnectedPlayerCount)
{
    local SFXOnlineSubsystem OnlineSubsystem;
    local ISFXOnlineComponentGame OnlineGame;
    
    if (bNeedRestoration)
    {
        OnlineSubsystem = Class'SFXOnlineSubsystem'.static.GetOnlineSubsystem();
        if (OnlineSubsystem != None)
        {
            OnlineGame = OnlineSubsystem.GetComponentGame();
            if (OnlineGame != None)
            {
                return ConnectedPlayerCount >= OnlineGame.GetPlayerCount();
            }
        }
    }
    return TRUE;
}
public function RestoreGRI(SFXGRI GRI)
{
    local SFXGRIMP GRIMP;
    local SFXGRIMP_Lobby GRILobby;
    local int i;
    
    if (bNeedRestoration && Match.bValidGame && GRI != None)
    {
        GRIMP = SFXGRIMP(GRI);
        if (GRIMP != None)
        {
            GRIMP.PrivacySetting = Match.Game.PrivacySetting;
            GRIMP.MapSetting = Match.Game.MapSetting;
            GRIMP.bRandomMap = Match.Game.bRandomMap;
            GRIMP.EnemySetting = Match.Game.EnemySetting;
            GRIMP.bRandomEnemy = Match.Game.bRandomEnemy;
            GRIMP.DifficultySetting = Match.Game.DifficultySetting;
            for (i = 0; i < Match.Game.SquadMedals.Length; i++)
            {
                GRIMP.AddSquadMedal(Match.Game.SquadMedals[i]);
            }
            GRIMP.bIsMissionComplete = Match.bIsMissionComplete;
        }
        else
        {
            GRILobby = SFXGRIMP_Lobby(GRI);
            if (GRILobby != None)
            {
                GRILobby.PrivacySetting = Match.Game.PrivacySetting;
                GRILobby.MapSetting = Match.Game.MapSetting;
                GRILobby.bRandomMap = Match.Game.bRandomMap;
                GRILobby.EnemySetting = Match.Game.EnemySetting;
                GRILobby.bRandomEnemy = Match.Game.bRandomEnemy;
                GRILobby.DifficultySetting = Match.Game.DifficultySetting;
            }
        }
    }
}

//class default properties can be edited in the Properties tab for the class's Default__ object.
defaultproperties
{
}