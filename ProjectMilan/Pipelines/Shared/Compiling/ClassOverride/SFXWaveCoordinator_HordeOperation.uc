// Source: ME3, Patch_WaveCoord_HordeOperation
// Decompiled 9/20/2026 9:50:31 PM
// MILAN CHANGE - 09/21/2026 - Mgamerz
// Change how wave loading works so host pushes archetypes to client
// so that modding waves is easier and allows us to make dynamic wavelists.
// 10/13/2026 - Dev-only "None" faction (NO_ENEMIES_SETTING_ID) that never starts waves.
Class SFXWaveCoordinator_HordeOperation extends SFXWaveCoordinator
    transient
    config(Game);

struct OperationWave 
{
    var int WaveNumber;
    var float CreditScale;
};

var transient repnotify WaveEventInfo ReplicatedWaveEventInfo;
var config array<OperationWave> OperationWaves;
var config biodynamicload string BioSimpleDialogClassName;
var transient array<bool> HasSeenEnemyType;
var array<Class<Object>> ForcedClasses;
var protectedwrite Class<SFXWave> HordeWaveType;
var protectedwrite Class<SFXWave> OperationWaveType;
var config int NumWaves;
var config float InitialStartDelay;
var config float InitialInstructionDelay;
var config float BetweenWaveDelay;
var config stringref srWaveNumberPopup;
var config stringref srWaveCompletePopup;
var config float ManDownVOCooldown;
var transient float LastSawEnemyTypeShoutTime;
var privatewrite int CurrentWaveNumber;
var protectedwrite float PercentageOfWavesComplete;
var float TimeUntilWaveStart;
var float ManDownVOTimestamp;
var protectedwrite SFXWaveManager_Horde HordeManager;
var protectedwrite SFXWaveManager_Operation OperationManager;
var protectedwrite int HordeWaveIndex;
var protectedwrite int OperationWaveIndex;
var protectedwrite BioSimpleDialog SimpleDialogPlayer;
var protectedwrite transient SFXHostMigration HostMigration;
var config float OperationEnemyBudgetMultiplier;
var config bool bExtractionWaveEnabled;
var bool ShouldStartNewWaves;
var bool bForceOperationWave;

// MILAN CHANGE ------
// NEW: Random Waves / Random Enemies additions
const RANDOM_WAVES_ENEMY_SETTING_ID = 1;   // Must match ID in config for Random Waves
const NO_ENEMIES_SETTING_ID = 99;          // Must match the dev-only "None" faction ID in MPLevels.cs (not registered in SHIPPING_RELEASE builds)
var config bool bRandomizeWaveTypePerWave;

// Host-authoritative "what to spawn and what to load" for the CURRENT wave, always populated
// (not just for Random Enemies) - every SFXWave_Horde reads composition/archetypes from here
// instead of resolving its own perobjectconfig data locally, so a host-only wavelist edit
// (via ModMaker) reaches unmodified clients regardless of same/cross-faction changes.
struct ReplicatedArchetypeEntry
{
    var Name EnemyType;
    var string EnemyArchetypeName;
    var int MinCount;
    var int MaxCount;
    var int MaxPerWave;
};
struct ReplicatedWaveComposition
{
    var int WaveNumber;                            // Horde wave this composition belongs to
    var array<Name> Types;                        // ChooseEnemyToSpawn() selects from this
    var array<ReplicatedArchetypeEntry> Archetypes; // Name -> asset path, for precache/loading
};
// Not replicated: UE3 drops dynamic arrays from replicated structs, so clients only ever saw
// WaveNumber. The host encodes the composition into ReplicatedCompositionString, and clients
// rebuild this struct from it in DecodeComposition().
var transient ReplicatedWaveComposition ReplicatedComposition;
// "<WaveNumber>|<Type>,<Archetype>,<Min>,<Max>,<MaxPerWave>;..." - one value per wave, so it
// arrives whole (no partial compositions) and always changes between waves.
var transient repnotify string ReplicatedCompositionString;
// END MILAN CHANGE ---
// MILAN CHANGE - 11/24/2026 - Mgamerz
// Player count difficulty tiering
var transient int DebugScalingPlayers;
var transient int ScalingPlayers;
var transient int HostEnemyScoreBudget;
var transient int LastScalingTier;
var transient bool bSeenScalingTier;
var transient int PendingScalingMessage;
var stringref srEnemyReinforcements;
var stringref srEnemyStronger;
var stringref srEnemyWeaker;
// END MILAN CHANGE
// MILAN CHANGE - 11/29/2026 - Mgamerz
// Client side credit payout
var transient int LocalJoinInProgressFriendlyWave;
// END MILAN CHANGE
// MILAN CHANGE - 12/17/2026 - Mgamerz
// Kill enemies that are stuck
struct StuckEnemyInfo
{
    var BioPawn Enemy;
    var Vector StuckLocation;
    var Vector LastLocation;
    var float StuckTime;
    var float LastAnchorFailedTime;
    var int FailedMoves;
    var int CustomAction;
    var float CustomActionTime;
};
var transient array<StuckEnemyInfo> StuckEnemies;
var float StuckEnemyTimeout;
var float StuckEnemyRadius;
var int StuckEnemyMinFailedMoves;
// END MILAN CHANGE

public simulated function PostBeginPlay()
{
    local Class<BioSimpleDialogContainer> BioSimpleDialogClass;
    local BioSimpleDialogContainer Container;
    
    Super(Actor).PostBeginPlay();
    BioSimpleDialogClass = Class<BioSimpleDialogContainer>(Class'SFXEngine'.static.GetSeekFreeObject(BioSimpleDialogClassName, Class'Class'));
    if (BioSimpleDialogClass != None)
    {
        Container = new (Self) BioSimpleDialogClass;
        SimpleDialogPlayer = Container.Dialog;
    }
    if (WorldInfo.NetMode == ENetMode.NM_Client)
    {
        SetTimer(1.0, FALSE, 'SyncWithServer', );
    }
    HasSeenEnemyType.Length = 20;
}
public simulated function PreBeginPlay()
{
    HostMigration = Class'SFXHostMigration'.static.GetHostMigration();
    Super(Actor).PreBeginPlay();
}
public event simulated function ReplicatedEvent(Name VarName)
{
    if (VarName == 'ReplicatedWaveEventInfo')
    {
        ReplicatedWaveEventUpdated();
    }
    // MILAN CHANGE
    // Rebuild the composition SFXWave_Horde reads; BeginWaveLoading() waits for its WaveNumber.
    else if (VarName == 'ReplicatedCompositionString')
    {
        DecodeComposition(ReplicatedCompositionString);
    }
    // END MILAN CHANGE
    else
    {
        Super(Actor).ReplicatedEvent(VarName);
    }
}
public function EndWaves()
{
    ShouldStartNewWaves = FALSE;
    Super.EndWaves();
}
public simulated function float GetEnemyScoreBudget()
{
    local SFXWave_Horde pHordeWave;
    local SFXWave_Operation pOperationWave;
    
    // MILAN CHANGE - 11/24/2026 - Mgamerz
    // Clients use the host's budget for this wave
    if (Role != ENetRole.ROLE_Authority && ReplicatedComposition.WaveNumber == CurrentWaveNumber && HostEnemyScoreBudget > 0)
    {
        return float(HostEnemyScoreBudget);
    }
    // END MILAN CHANGE
    pHordeWave = SFXWave_Horde(GetWaveOfType('SFXWave_Horde'));
    pOperationWave = SFXWave_Operation(GetWaveOfType('SFXWave_Operation'));
    if (pOperationWave != None)
    {
        return pHordeWave.GetScoreBudget() * OperationEnemyBudgetMultiplier;
    }
    return pHordeWave.GetScoreBudget();
}
public simulated function int GetFriendlyCurrentWaveNumber()
{
    return CurrentWaveNumber + 1;
}
public simulated function float GetObjectiveCreditBudget()
{
    local SFXWave_Operation pOperationWave;
    
    pOperationWave = SFXWave_Operation(GetWaveOfType('SFXWave_Operation'));
    if (pOperationWave == None)
    {
        return 0.0;
    }
    return pOperationWave.GetCreditBudget();
}
public simulated function float GetObjectiveScoreBudget()
{
    local SFXWave_Operation pOperationWave;
    
    pOperationWave = SFXWave_Operation(GetWaveOfType('SFXWave_Operation'));
    if (pOperationWave == None)
    {
        return 0.0;
    }
    return pOperationWave.OperationScoreReward;
}
public simulated function float GetPercentOfWavesCompleted()
{
    return PercentageOfWavesComplete;
}
public function HandleHostMigration()
{
    RecoverFromWaveEventInfo(FALSE, HostMigration.GetWaveToRestore());
}
protected simulated function OnAllWavesFinished()
{
    local SFXGRI GRI;
    local bool bIsGameOver;
    local BioWorldInfo oWorldInfo;
    local bool bLastWave;
    
    ReplicateWaveEventInfo(3);
    Super.OnAllWavesFinished();
    oWorldInfo = BioWorldInfo(WorldInfo);
    if (oWorldInfo != None)
    {
        if (oWorldInfo.GRI != None)
        {
            if (SFXGRI(oWorldInfo.GRI).ObjectPool != None)
            {
                bLastWave = CurrentWaveNumber + 1 >= NumWaves;
                SFXGRI(oWorldInfo.GRI).ObjectPool.CleanUpPools(FALSE, , !bLastWave);
                Class'RvrClientEffectManager'.static.GetClientEffectManager().CleanUpPools();
                oWorldInfo.RescheduleGarbageCollectionTimer(2.0);
            }
        }
    }
    ClearAllTimers();
    GRI = SFXGRI(WorldInfo.GRI);
    bIsGameOver = GRI.IsGameOver();
    if (Role == ENetRole.ROLE_Authority)
    {
        if (GRI.NumLivingPlayers() > 0 && !bIsGameOver)
        {
            SetTimer(1.0, FALSE, 'PlayEndWaveCongratulationsVO', );
            if (CurrentWaveNumber + 1 == NumWaves / 2)
            {
                SetTimer(3.5, FALSE, 'PlayHalfWavesDoneVO', );
            }
            else if (CurrentWaveNumber + 1 < NumWaves)
            {
                SetTimer(3.5, FALSE, 'PlayHordeWaveDoneVO', );
            }
        }
        else
        {
            SimpleDialogPlayer.PlayVOEventRandomLine('MissionFailed');
        }
        if (CurrentWaveNumber + 1 < NumWaves)
        {
            if (ShouldStartNewWaves)
            {
                AdvanceToNextWave();
                TimeUntilWaveStart = BetweenWaveDelay;
                DisplayDebugCountdown();
                SetTimer(1.0, TRUE, 'DisplayDebugCountdown', );
            }
        }
        else
        {
            WorldInfo.Game.GotoState('MatchOver', , , );
        }
    }
    SetTimer(1.0, FALSE, 'EndOfWave', );
    Class'SFXEngine'.static.ValidateNetObjectIndex();
}
protected simulated function OnAllWavesFinishedLoading()
{
    local SFXWave WaveIter;
    local bool CurrentWaveIsAnOperation;
    local string WaveTextPopup;
    
    Super.OnAllWavesFinishedLoading();
    BioWorldInfo(WorldInfo).ShowDebugMessage("Starting wave");
    if (Role == ENetRole.ROLE_Authority)
    {
        CurrentWaveIsAnOperation = IsCurrentWaveAnOperation();
        if (CurrentWaveNumber != 0)
        {
            if (!CurrentWaveIsAnOperation)
            {
                SimpleDialogPlayer.PlayVOEventRandomLine('HordeWaveStarted');
                PlayPlayerAcknowledgment(SimpleDialogPlayer.LastEventDuration + 0.5);
            }
        }
        // MILAN CHANGE - 12/17/2026 - Mgamerz
        StuckEnemies.Length = 0;
        SetTimer(1.0, TRUE, 'CheckStuckEnemies', );
        // END MILAN CHANGE
    }
    if (CurrentWaveNumber + 1 < NumWaves)
    {
        ClearCustomTokens();
        SetCustomToken(0, string(GetFriendlyCurrentWaveNumber()));
        WaveTextPopup = GetTokenisedString(srWaveNumberPopup);
        SFXPlayerController(WorldInfo.GetALocalPlayerController()).DisplayTextPopup(WaveTextPopup);
        Class'SFXGUIInteraction'.static.GetInstance().PlayGuiSound('MPNewWaveBegun');
    }
    else
    {
        Class'SFXGUIInteraction'.static.GetInstance().PlayGuiSound('MPFinalWaveBegun');
    }
    if (CurrentWaveIsAnOperation)
    {
        SFXWave_Horde(GetWaveOfType('SFXWave_Horde')).SetEndlessWaves(TRUE);
    }
    foreach ActiveWaves(WaveIter, )
    {
        WaveIter.BeginWave();
    }
}
public simulated function OnWaveFinished(SFXWave Wave)
{
    local BioPlayerController PC;
    local SFXWave_Horde HordeWave;
    local SFXWeapon oWeapon;
    local float AmmoRefillOnWaveEnd;
    local float ReviveHealthReturn;
    local float EndWaveHealthReturn;
    local SFXPawn_Player Player;
    local SFXModule_Damage DamageMod;
    local SFXPRI PRI;
    
    Super.OnWaveFinished(Wave);
    if (SFXWave_Operation(Wave) != None)
    {
        HordeWave = SFXWave_Horde(GetWaveOfType('SFXWave_Horde'));
        if (HordeWave != None)
        {
            HordeWave.SetEndlessWaves(FALSE);
            HordeWave.StopSpawningNewEnemies();
            HordeWave.UpdateObjectiveStatus();
            OperationWaveIndex = -1;
        }
    }
    else if (Role == ENetRole.ROLE_Authority)
    {
        AmmoRefillOnWaveEnd = SFXGRI(WorldInfo.GRI).DifficultyHandler.GetFloat('AmmoRefillOnWaveEnd', 'MPGlobal');
        ReviveHealthReturn = SFXGRI(WorldInfo.GRI).DifficultyHandler.GetFloat('ReviveHealthReturn', 'MPGlobal');
        EndWaveHealthReturn = SFXGRI(WorldInfo.GRI).DifficultyHandler.GetFloat('EndWaveHealthReturn', 'MPGlobal');
        foreach WorldInfo.AllControllers(Class'BioPlayerController', PC)
        {
            Player = SFXPawn_Player(PC.Pawn);
            if (Player != None)
            {
                if (Player.IsInState('Downed', ) || Player.IsDead())
                {
                    Player.Resurrect(ReviveHealthReturn, FALSE);
                }
                DamageMod = Player.GetModule(Class'SFXModule_Damage');
                if (DamageMod != None)
                {
                    DamageMod.SetCurrentHealth(FClamp(DamageMod.GetCurrentHealth() + EndWaveHealthReturn * DamageMod.GetMaxHealth(), 0.0, DamageMod.GetMaxHealth()), TRUE);
                }
                if (Player.InvManager != None)
                {
                    foreach Player.InvManager.InventoryActors(Class'SFXWeapon', oWeapon)
                    {
                        if (SFXHeavyWeapon(oWeapon) == None)
                        {
                            oWeapon.AddAmmo(int(float(oWeapon.GetMaxSpareAmmo()) * AmmoRefillOnWaveEnd));
                        }
                    }
                }
            }
        }
    }
    PC = BioPlayerController(WorldInfo.GetALocalPlayerController());
    if (Role == ENetRole.ROLE_Authority && PC != None)
    {
        PRI = SFXPRI(PC.PlayerReplicationInfo);
        if (PRI != None)
        {
            if (IsCurrentWaveAnOperation() == FALSE || SFXWave_Operation(Wave) != None)
            {
                Class'SFXTelemetryHooksMP'.static.SendWaveComplete(CurrentWaveNumber, string(Wave.@Class), IsCurrentWaveAnOperation(), int(PRI.GetTotalCredits()), int(PRI.GetTotalPoints()), 0);
            }
        }
    }
}
public simulated function PawnDowned(BioPawn Pawn)
{
    Super.PawnDowned(Pawn);
    if (!IsTimerActive('PlayManDownVO'))
    {
        SetTimer(1.0, FALSE, 'PlayManDownVO', );
    }
}

protected simulated function StartNewWave()
{
    local SFXWave NewHordeWave;
    local SFXWave NewOperationWave;
    local SFXScoreManager ScoreManager;
    local SFXGRI GRI;
    local SFXEngine LocalEngine;
    local int WaveNumber;
    local Name TriggerName;
    local Name TierName;
    local string StateString;
    local string TriggerString;
    local string OperationString;
    local BioPlayerController PC;
    local PlayerReplicationInfo PRI;
    local int NumPlayers;
    
    if (Role == ENetRole.ROLE_Authority && !ShouldStartNewWaves)
    {
        return;
    }
    // MILAN CHANGE
    if (Role == ENetRole.ROLE_Authority)
    {
    	// Server side only: Resets ReplicatedComposition struct each new wave
	    ReplicatedComposition.WaveNumber = -1;
    	ReplicatedComposition.Types.Length = 0;
        ReplicatedComposition.Archetypes.Length = 0;
    }
    // END MILAN CHANGE
    ActiveWaves.Length = 0;
    NewHordeWave = HordeManager.GetNewWave(HordeWaveIndex, HordeWaveType);
    NewHordeWave.SetWaveCoordinator(Self);
    ActiveWaves.AddItem(NewHordeWave);
    // MILAN CHANGE - 11/24/2026 - Mgamerz
    // Scale before publishing so Biased Random Enemies rolls against the scaled budget and cap
    if (Role == ENetRole.ROLE_Authority)
    {
        ApplyPlayerScaling(SFXWave_Horde(NewHordeWave));
    }
    // END MILAN CHANGE
    if (IsCurrentWaveAnOperation() && OperationWaveIndex != -1)
    {
        NewOperationWave = OperationManager.GetNewWave(OperationWaveIndex, OperationWaveType);
        if (NewOperationWave != None)
        {
            NewOperationWave.SetWaveCoordinator(Self);
            ActiveWaves.AddItem(NewOperationWave);
        }
    }
    // MILAN CHANGE - 11/24/2026 - Mgamerz
    // Published after the operation wave is added so the encoded score budget includes it
    if (Role == ENetRole.ROLE_Authority)
    {
        PublishEnemyComposition(SFXWave_Horde(NewHordeWave));
    }
    // END MILAN CHANGE
    BeginWaveLoading();
    GRI = SFXGRI(WorldInfo.GRI);
    if (GRI != None)
    {
        ScoreManager = GRI.GetScoreManager();
        if (ScoreManager != None)
        {
            ScoreManager.NewWaveStarted();
        }
        if (HostMigration != None)
        {
            HostMigration.SaveGRI(GRI);
        }
    }
	// MILAN CHANGE - Remove RemoteLogger
	
    SetTimer(BetweenWaveDelay, FALSE, 'OnAllWavesFinishedLoading', );
    ReplicateWaveEventInfo(1);
}

protected simulated function BeginWaveLoading()
{
    local SFXWave WaveIter;
    local SFXWave_Horde HordeWave;

    // On the host, StartNewWave() has already published the composition. On a
    // client the replicated struct can arrive a frame after the wave event, so
    // wait for the composition belonging to this exact wave before allowing
    // the base coordinator to start its loading/update loop.
    if (Role != ENetRole.ROLE_Authority && ReplicatedComposition.WaveNumber != CurrentWaveNumber)
    {
        // TEMP WAVEDBG
        LogInternal("[WAVEDBG] BeginWaveLoading: waiting for composition, role=" $ int(Role) $ " compWave=" $ ReplicatedComposition.WaveNumber $ " curWave=" $ CurrentWaveNumber);
        SetTimer(0.1, FALSE, 'BeginWaveLoading', );
        return;
    }

    foreach ActiveWaves(WaveIter, )
    {
        HordeWave = SFXWave_Horde(WaveIter);
        if (HordeWave != None && !HordeWave.PrepareWaveAssetLoadData())
        {
            SetTimer(0.1, FALSE, 'BeginWaveLoading', );
            return;
        }
        // TEMP WAVEDBG
        LogInternal("[WAVEDBG] BeginWaveLoading: BeginLoading on " $ WaveIter.Name $ " role=" $ int(Role) $ " assets=" $ WaveIter.AssetLoadData.Length $ " curWave=" $ CurrentWaveNumber);
        WaveIter.BeginLoading();
    }
    WavesAreLoading = TRUE;
    SetTimer(0.2, TRUE, 'UpdateWaveLoading', );
    UpdateWaveLoading();
}

// TEMP WAVEDBG - remove once the async-load stall is diagnosed.
// Dumps every not-yet-complete asset each poll (status 3 == ASYNC_LOAD_COMPLETE).
public simulated function UpdateWaveLoading()
{
    local SFXWave WaveIter;
    local int i;

    Super.UpdateWaveLoading();
    foreach ActiveWaves(WaveIter, )
    {
        for (i = 0; i < WaveIter.AssetLoadData.Length; i++)
        {
            if (int(WaveIter.AssetLoadData[i].AssetLoadStatus) != 3)
            {
                LogInternal("[WAVEDBG] UpdateWaveLoading: role=" $ int(Role) $ " wave=" $ WaveIter.Name $ " asset='" $ WaveIter.AssetLoadData[i].AssetToLoad $ "' status=" $ int(WaveIter.AssetLoadData[i].AssetLoadStatus) $ " loaded=" $ (WaveIter.AssetLoadData[i].LoadedAsset != None) $ " timerActive=" $ IsTimerActive('UpdateWaveLoading'));
            }
        }
    }
}

public simulated function StartWaves()
{
    local SFXPlayerController PC;
    local int EnemyTypesIndex;

    // MILAN CHANGE - Dev-only "None" faction: create the managers other code expects to exist,
    // but never start a wave, so the level loads with no enemies. EW_StartWaves is never
    // replicated, and ShouldStartNewWaves stays FALSE, so clients (including join-in-progress) stay idle too.
    if (SFXGRI(WorldInfo.GRI).GetEnemyWaveTypeID() == NO_ENEMIES_SETTING_ID)
    {
        if (Role == ENetRole.ROLE_Authority)
        {
            if (HordeManager == None)
            {
                HordeManager = Spawn(Class'SFXWaveManager_Horde', Self);
                HordeManager.GenerateEnemySpawnPointList();
            }
            if (OperationManager == None)
            {
                OperationManager = Spawn(Class'SFXWaveManager_Operation', Self);
            }
        }
        LogInternal("No Enemies faction selected; waves will not be started");
        return;
    }
    // END MILAN CHANGE
    if (Role == ENetRole.ROLE_Authority)
    {
        if (HordeManager == None)
        {
            HordeManager = Spawn(Class'SFXWaveManager_Horde', Self);
            HordeManager.GenerateEnemySpawnPointList();
        }
        if (HordeWaveType == None)
        {
        	// MILAN CHANGE
        	// Determine if we're doing randomized faction per wave
            if (SFXGRI(WorldInfo.GRI).GetEnemyWaveTypeID() == RANDOM_WAVES_ENEMY_SETTING_ID)
            {
                bRandomizeWaveTypePerWave = TRUE;
                HordeWaveType = PickRandomFactionWaveType();
            }
            else
            {
	            // Original Logic
                EnemyTypesIndex = Class'SFXOnlineGameSettings'.default.EnemyTypes.Find('Id', SFXGRI(WorldInfo.GRI).GetEnemyWaveTypeID());
                if (EnemyTypesIndex == -1)
                {
                    HordeWaveType = Class'SFXWave_Horde';
                }
                else
                {
                    HordeWaveType = Class<SFXWave>(FindObject(Class'SFXOnlineGameSettings'.default.EnemyTypes[EnemyTypesIndex].WaveClass, Class'Class'));
                    if (HordeWaveType == None)
                    {
                        HordeWaveType = Class<SFXWave>(Class'SFXEngine'.static.GetSeekFreeObject(Class'SFXOnlineGameSettings'.default.EnemyTypes[EnemyTypesIndex].WaveClass, Class'Class'));
                    }
                }
            }
            // END MILAN CHANGE
        }
        if (OperationManager == None)
        {
            OperationManager = Spawn(Class'SFXWaveManager_Operation', Self);
        }
        SetTimer(InitialInstructionDelay, FALSE, 'PlayInstructionVO', );
        SetTimer(InitialStartDelay, FALSE, 'StartNewWave', );
    }
    else if (HordeManager == None || OperationManager == None)
    {
        SetTimer(0.100000001, FALSE, 'StartWaves', );
        return;
    }
    SetTimer(InitialStartDelay + BetweenWaveDelay, FALSE, 'OnAllWavesFinishedLoading', );
    GenerateHordeWaveList(HordeWaveType);
    GenerateOperationWaveList(OperationWaveType);
    if (Role == ENetRole.ROLE_Authority)
    {
        UpdateCurrentWaveNumber(0);
        ReplicateWaveEventInfo(0);
    }
    ShouldStartNewWaves = TRUE;
    PC = SFXPlayerController(WorldInfo.GetALocalPlayerController());
    if (PC != None)
    {
        PC.UpdateInGameConsumableUI();
    }
}
public simulated function SyncClientMatchTimer(float OperationTime)
{
    if (OperationManager != None)
    {
        OperationManager.SyncClientMatchTimer(OperationTime, GetWaveOfType('SFXWave_Operation'));
    }
}
private final simulated function bool IsCurrentWaveAnOperation()
{
    return IsSpecifiedWaveAnOperation(CurrentWaveNumber) || bForceOperationWave;
}
private final simulated function bool IsSpecifiedWaveAnOperation(int WaveNumber)
{
    if (OperationManager == None || OperationManager.PotentialWaves.Length == 0)
    {
        return FALSE;
    }
    else
    {
        return OperationWaves.Find('WaveNumber', WaveNumber) != -1;
    }
}
public function OnSingleEnemyRemaining()
{
    local SFXPawn_Player PlayerPawnSpeaker;
    local BioBaseSquad PlayerSquad;
    local BioWorldInfo BWI;
    
    SimpleDialogPlayer.PlayVOEventRandomLine('SingleEnemyLeft');
    BWI = BioWorldInfo(WorldInfo);
    if (BWI != None)
    {
        PlayerSquad = BioWorldInfo(WorldInfo).m_playerSquad;
        if (PlayerSquad != None && PlayerSquad.Members.Length > 0)
        {
            PlayerPawnSpeaker = SFXPawn_Player(PlayerSquad.Members[Rand(PlayerSquad.Members.Length)]);
        }
        if (PlayerPawnSpeaker != None)
        {
            SFXGRI(WorldInfo.GRI).TriggerVocalizationEvent(29, PlayerPawnSpeaker, , SimpleDialogPlayer.LastEventDuration + 0.5, , TRUE);
        }
    }
}
public final function float PlayAssassinationVOEvent(Name EventName)
{
    SimpleDialogPlayer.PlayVOEventRandomLine(EventName);
    return SimpleDialogPlayer.LastEventDuration;
}
protected function PlayEndWaveCongratulationsVO()
{
    local SFXPawn_Player PlayerPawnSpeaker;
    local BioBaseSquad PlayerSquad;
    local BioWorldInfo BWI;
    
    SimpleDialogPlayer.PlayVOEventRandomLine('EndWaveCongratulations');
    BWI = BioWorldInfo(WorldInfo);
    if (BWI != None)
    {
        PlayerSquad = BioWorldInfo(WorldInfo).m_playerSquad;
        if (PlayerSquad != None && PlayerSquad.Members.Length > 0)
        {
            PlayerPawnSpeaker = SFXPawn_Player(PlayerSquad.Members[Rand(PlayerSquad.Members.Length)]);
        }
        if (PlayerPawnSpeaker != None)
        {
            SFXGRI(WorldInfo.GRI).TriggerVocalizationEvent(30, PlayerPawnSpeaker, , SimpleDialogPlayer.LastEventDuration + 0.5, , TRUE);
        }
    }
}
protected function PlayHalfWavesDoneVO()
{
    SimpleDialogPlayer.PlayVOEventRandomLine('HalfHordeWavesDone');
}
protected function PlayHordeGameStartedVO()
{
    SimpleDialogPlayer.PlayVOEventRandomLine('HordeGameStarted');
    PlayPlayerAcknowledgment(SimpleDialogPlayer.LastEventDuration + 0.5);
}
protected function PlayHordeWaveDoneVO()
{
    SimpleDialogPlayer.PlayVOEventRandomLine('HordeWaveDone');
}
protected function PlayInstructionVO()
{
    SimpleDialogPlayer.PlayVOEventRandomLine('MissionInstructions');
    SetTimer(SimpleDialogPlayer.LastEventDuration + 0.5, FALSE, 'PlayHordeGameStartedVO', );
}
protected function PlayManDownVO()
{
    if (WorldInfo.TimeSeconds - ManDownVOTimestamp > ManDownVOCooldown)
    {
        ManDownVOTimestamp = WorldInfo.TimeSeconds;
        SimpleDialogPlayer.PlayVOEventRandomLine('ManDown');
    }
}
public final function PlayPlayerAcknowledgment(optional float DelayTime = 3.0, optional bool PlayObjectiveBegin = FALSE)
{
    local SFXGRI GRI;
    local SFXPawn_Player PlayerPawnSpeaker;
    local BioBaseSquad PlayerSquad;
    
    if (Role == ENetRole.ROLE_Authority)
    {
        PlayerSquad = BioWorldInfo(WorldInfo).m_playerSquad;
        if (PlayerSquad != None && PlayerSquad.Members.Length > 0)
        {
            PlayerPawnSpeaker = SFXPawn_Player(PlayerSquad.Members[Rand(PlayerSquad.Members.Length)]);
        }
        GRI = SFXGRI(WorldInfo.GRI);
        if (GRI != None)
        {
            GRI.TriggerVocalizationEvent(133, PlayerPawnSpeaker, , DelayTime, , TRUE);
            if (PlayObjectiveBegin)
            {
                GRI.TriggerVocalizationEvent(118, PlayerPawnSpeaker, , DelayTime + 2.0, , TRUE);
            }
        }
    }
}
public simulated function RecoverFromWaveEventInfo(bool bStartNewWaveNow, WaveEventInfo NewWaveEventInfo)
{
    HordeWaveType = NewWaveEventInfo.HordeWaveType;
    StartWaves();
    UpdateCurrentWaveNumber(NewWaveEventInfo.WaveNumber);
    OperationWaveIndex = NewWaveEventInfo.OperationWaveIndex;
    HordeWaveIndex = NewWaveEventInfo.HordeWaveIndex;
    if (bStartNewWaveNow)
    {
        if (CurrentWaveNumber > -1)
        {
            StartNewWave();
        }
    }
}
public simulated function ReplicatedWaveEventUpdated()
{
    if (Role == ENetRole.ROLE_Authority)
    {
        return;
    }
    if (HostMigration != None && (ReplicatedWaveEventInfo.WaveEvent == EWaveCoordinator_HordeOpEvent.EW_BeginWave || ReplicatedWaveEventInfo.WaveEvent == EWaveCoordinator_HordeOpEvent.EW_JoinInProgress))
    {
        HostMigration.SetWaveToRestore(ReplicatedWaveEventInfo);
    }
    switch (ReplicatedWaveEventInfo.WaveEvent)
    {
        case EWaveCoordinator_HordeOpEvent.EW_StartWaves:
            HordeWaveType = ReplicatedWaveEventInfo.HordeWaveType;
            StartWaves();
            break;
        case EWaveCoordinator_HordeOpEvent.EW_BeginWave:
            FinishActiveWaves();
            UpdateCurrentWaveNumber(ReplicatedWaveEventInfo.WaveNumber);
            HordeWaveIndex = ReplicatedWaveEventInfo.HordeWaveIndex;
            OperationWaveIndex = ReplicatedWaveEventInfo.OperationWaveIndex;
            HordeWaveType = ReplicatedWaveEventInfo.HordeWaveType;
            StartNewWave();
            break;
        case EWaveCoordinator_HordeOpEvent.EW_FinishWave:
            FinishActiveWaves();
            break;
        case EWaveCoordinator_HordeOpEvent.EW_JoinInProgress:
            if (!ShouldStartNewWaves)
            {
                ClientHandleJoinInProgress();
            }
            break;
        default:
            break;
    }
}
public function ReplicateWaveEventInfo(EWaveCoordinator_HordeOpEvent NewEvent)
{
    if (Role != ENetRole.ROLE_Authority)
    {
        return;
    }
    ReplicatedWaveEventInfo.Trigger++;
    ReplicatedWaveEventInfo.WaveEvent = NewEvent;
    if (ActiveWaves.Length > 0)
    {
        ReplicatedWaveEventInfo.WaveNumber = CurrentWaveNumber;
    }
    else
    {
        ReplicatedWaveEventInfo.WaveNumber = -1;
    }
    ReplicatedWaveEventInfo.OperationWaveIndex = OperationWaveIndex;
    ReplicatedWaveEventInfo.HordeWaveIndex = HordeWaveIndex;
    ReplicatedWaveEventInfo.HordeWaveType = HordeWaveType;
    ReplicatedWaveEventInfo.WavesAreLoading = WavesAreLoading;
}
public simulated function SyncWithServer()
{
    if (SFXGRI(WorldInfo.GRI) != None && HordeManager != None && OperationManager != None)
    {
        if (SFXGRI(WorldInfo.GRI).IsJoinInProgress())
        {
            SFXPlayerControllerMP(GetALocalPlayerController()).ServerWaveCoordinatorJoinInProgress(Self);
        }
    }
    else
    {
        SetTimer(0.00999999978, FALSE, 'SyncWithServer', );
    }
}
private final simulated function UpdateCurrentWaveNumber(int NewWaveNumber)
{
    CurrentWaveNumber = NewWaveNumber;
    if (NumWaves == 0)
    {
        PercentageOfWavesComplete = 0.0;
    }
    else
    {
        PercentageOfWavesComplete = float(CurrentWaveNumber) / float(NumWaves);
    }
    // MILAN CHANGE
    // If bRandomizeWaveTypePerWave, randomly change faction
    if (bRandomizeWaveTypePerWave && Role == ENetRole.ROLE_Authority)
    {
        HordeWaveType = PickRandomFactionWaveType();
        GenerateHordeWaveList(HordeWaveType);
    }
    // END MILAN CHANGE
    HordeWaveIndex = HordeManager.GetWaveIndex(CurrentWaveNumber);
    HordeWaveType = HordeManager.PotentialWavesType;
    if (IsCurrentWaveAnOperation())
    {
        if (CurrentWaveNumber + 1 == HordeManager.MaxWaves && bExtractionWaveEnabled)
        {
            OperationWaveIndex = OperationManager.GetWaveIndex(CurrentWaveNumber, "SFXGameMPContent.SFXEngagement_Extraction");
        }
        else
        {
            OperationWaveIndex = OperationManager.GetWaveIndex(CurrentWaveNumber);
        }
        OperationWaveType = OperationManager.PotentialWavesType;
    }
}
protected function AdvanceToNextWave()
{
    UpdateCurrentWaveNumber(CurrentWaveNumber + 1);
    StartNewWave();
}
public simulated function ClientHandleJoinInProgress()
{
    RecoverFromWaveEventInfo(TRUE, ReplicatedWaveEventInfo);
    // MILAN CHANGE - 11/29/2026 - Mgamerz
    LocalJoinInProgressFriendlyWave = GetFriendlyCurrentWaveNumber();
    // END MILAN CHANGE
}
// MILAN CHANGE - 11/29/2026 - Mgamerz
public final simulated function bool DidLocalPlayerJoinDuringCurrentWave()
{
    return LocalJoinInProgressFriendlyWave != 0 && LocalJoinInProgressFriendlyWave == GetFriendlyCurrentWaveNumber();
}
// END MILAN CHANGE
public final simulated function DisplayDebugCountdown()
{
    local SFXPlayerController PC;
    local string Message;
    
    Message = "WAVE COUNTDOWN - " $ TimeUntilWaveStart;
    foreach WorldInfo.AllControllers(Class'SFXPlayerController', PC)
    {
        if (PC != None && PC.Pawn != None)
        {
            PC.Pawn.ClientMessage(Message);
        }
    }
    TimeUntilWaveStart -= 1.0;
    if (TimeUntilWaveStart < 0.0)
    {
        ClearTimer('DisplayDebugCountdown');
    }
}
public simulated function EndOfWave()
{
    local SFXPlayerController PC;
    local SFXGRI GRI;
    local bool bIsGameOver;
    
    PC = SFXPlayerController(WorldInfo.GetALocalPlayerController());
    GRI = SFXGRI(WorldInfo.GRI);
    bIsGameOver = GRI.IsGameOver();
    if (CurrentWaveNumber < NumWaves && GRI.NumLivingPlayers() > 0 && !bIsGameOver)
    {
        SFXPlayerController(WorldInfo.GetALocalPlayerController()).DisplayTextPopup(string(srWaveCompletePopup));
        Class'SFXGUIInteraction'.static.GetInstance().PlayGuiSound('MPWaveComplete');
    }
    if (PC != None)
    {
        PC.OnWaveFinished();
    }
    if (GRI.NumLivingPlayers() > 0 && !bIsGameOver)
    {
        if (bExtractionWaveEnabled && CurrentWaveNumber == NumWaves - 1)
        {
            GRI.OnMissionComplete();
        }
        GRI.GetScoreManager().WaveCompleted();
    }
}
public simulated function GenerateHordeWaveList(Class<SFXWave> NewHordeWaveType)
{
    HordeManager.GeneratePotentialWaveList(NewHordeWaveType);
}
public simulated function GenerateOperationWaveList(Class<SFXWave> NewOperationWaveType)
{
    OperationManager.GeneratePotentialWaveList(NewOperationWaveType);
}
public simulated function float GetCreditScaling()
{
    local int OpWave;
    
    OpWave = OperationWaves.Find('WaveNumber', CurrentWaveNumber);
    if (OpWave >= 0)
    {
        return OperationWaves[OpWave].CreditScale;
    }
    return 0.0;
}
public function GoToWave(int nWave)
{
    ShouldStartNewWaves = FALSE;
    FinishActiveWaves();
    ShouldStartNewWaves = TRUE;
    ClearTimer('StartNewWave');
    UpdateCurrentWaveNumber(nWave);
    StartNewWave();
}
public function HandleJoinInProgress()
{
    if (ShouldStartNewWaves)
    {
        ReplicateWaveEventInfo(4);
    }
    OperationManager.ForceMatchTimerSync();
}

// MILAN CHANGE
// NEW: Random Waves
// Weighted pick over real factions only - IsRandomOption excludes Unknown/Random Waves/
// Random Enemies (and any future meta-option) explicitly, same flag ChooseRandomEnemy()
// in SFXGameInfoMP_Lobby now filters on, instead of relying on WaveClass=="" incidentally.
private final function Class<SFXWave> PickRandomFactionWaveType()
{
    local array<MPEnemyInfo> Candidates;
    local MPEnemyInfo Info;
    local int idx;
    local float SelectionSum;
    local float RandVal;
    local float Weight;
    local Class<SFXWave> Picked;

    foreach Class'SFXOnlineGameSettings'.default.EnemyTypes(Info, )
    {
        // MILAN CHANGE - 12/19/2026 - Mgamerz - Never pick hidden factions
        if (!Info.IsRandomOption && !Info.IsHidden && Info.WaveClass != "")
        {
            idx = Class'SFXWaveManager_Horde'.default.WaveTypes.Find('WaveClassName', Info.WaveClass);
            if (idx != -1 && Class'SFXWaveManager_Horde'.default.WaveTypes[idx].SelectionWeight > 0)
            {
                Candidates.AddItem(Info);
                SelectionSum += float(Class'SFXWaveManager_Horde'.default.WaveTypes[idx].SelectionWeight);
            }
        }
    }

    if (Candidates.Length == 0 || SelectionSum <= 0.0)
    {
        return Class'SFXWave_Horde_Cerberus';
    }

    RandVal = FRand() * SelectionSum;
    foreach Candidates(Info, )
    {
        idx = Class'SFXWaveManager_Horde'.default.WaveTypes.Find('WaveClassName', Info.WaveClass);
        Weight = float(Class'SFXWaveManager_Horde'.default.WaveTypes[idx].SelectionWeight);
        if (RandVal < Weight)
        {
            Picked = Class<SFXWave>(FindObject(Info.WaveClass, Class'Class'));
            if (Picked == None)
            {
                Picked = Class<SFXWave>(Class'SFXEngine'.static.GetSeekFreeObject(Info.WaveClass, Class'Class'));
            }
            if (Picked != None)
            {
                return Picked;
            }
        }
        RandVal -= Weight;
    }
    return Class'SFXWave_Horde_Cerberus';
}

// NEW: Random Enemies
// Server-only: Publish the current wave's composition so it replicates to clients
public function PublishEnemyComposition(SFXWave_Horde Wave)
{
    local array<EnemyWaveInfo> LocalComposition;
    local EnemyWaveInfo Info;
    local EnemySpawnInfo SpawnInfo;
    local ReplicatedArchetypeEntry Entry;

    if (Role != ENetRole.ROLE_Authority)
    {
    	// Never run on client
        return;
    }
    ReplicatedComposition.Types.Length = 0;
    ReplicatedComposition.Archetypes.Length = 0;
    ReplicatedComposition.WaveNumber = CurrentWaveNumber;

    Wave.GetLocalEnemyArray(LocalComposition);
    foreach LocalComposition(Info, )
    {
        ReplicatedComposition.Types.AddItem(Info.EnemyType);
        SpawnInfo = Wave.GetEnemySpawnInfoForEnemyType(Info.EnemyType);
        Entry.EnemyType = Info.EnemyType;
        Entry.EnemyArchetypeName = SpawnInfo.EnemyArchetypeName;
        Entry.MinCount = Info.MinCount;
        Entry.MaxCount = Info.MaxCount;
        Entry.MaxPerWave = Info.MaxPerWave;
        ReplicatedComposition.Archetypes.AddItem(Entry);
        // TEMP WAVEDBG
        LogInternal("[WAVEDBG] PublishEnemyComposition: wave=" $ CurrentWaveNumber $ " waveObj=" $ Wave.Name $ " type=" $ Entry.EnemyType $ " archetype='" $ Entry.EnemyArchetypeName $ "'");
    }
    // MILAN CHANGE - 11/24/2026 - Mgamerz
    PickBonusEnemies(Wave, GetScalingTier(ScalingPlayers));
    HostEnemyScoreBudget = Round(GetEnemyScoreBudget());
    LogInternal("[SCALING] Wave" @ CurrentWaveNumber @ "enemy score budget" @ HostEnemyScoreBudget, );
    QueueScalingMessage(CurrentWaveNumber, ScalingPlayers);
    // END MILAN CHANGE
    ReplicatedCompositionString = EncodeComposition();
    // TEMP WAVEDBG
    //LogInternal("[WAVEDBG] PublishEnemyComposition: wave=" $ CurrentWaveNumber $ " encoded " $ Len(ReplicatedCompositionString) $ " chars: " $ ReplicatedCompositionString);
    bForceNetUpdate = TRUE;
}

// Server-only: Serializes ReplicatedComposition for ReplicatedCompositionString.
// Types is not encoded; it holds the same EnemyTypes, in the same order, as Archetypes.
private final function string EncodeComposition()
{
    local ReplicatedArchetypeEntry Entry;
    local string Encoded;
    local string EntryText;

    // MILAN CHANGE - 11/24/2026 - Mgamerz
    Encoded = ReplicatedComposition.WaveNumber $ "|" $ ScalingPlayers $ "|" $ HostEnemyScoreBudget $ "|";
    // END MILAN CHANGE
    foreach ReplicatedComposition.Archetypes(Entry, )
    {
        EntryText = string(Entry.EnemyType) $ "," $ Entry.EnemyArchetypeName $ "," $ Entry.MinCount $ "," $ Entry.MaxCount $ "," $ Entry.MaxPerWave;
        if (InStr(EntryText, ";") != -1 || InStr(EntryText, "|") != -1 || Len(EntryText) - Len(Repl(EntryText, ",", "")) != 4)
        {
            // A separator inside a name or path would shift every field after it on the client.
            LogInternal("[WAVEDBG] EncodeComposition: skipping entry with a separator in it: " $ EntryText);
            continue;
        }
        Encoded $= EntryText $ ";";
    }
    return Encoded;
}

// Client: Rebuilds ReplicatedComposition from the host's ReplicatedCompositionString.
// On a malformed string the WaveNumber stays -1, so BeginWaveLoading() keeps waiting
// instead of loading a partial wave.
private final simulated function DecodeComposition(string Encoded)
{
    local array<string> Halves;
    local array<string> Entries;
    local array<string> Fields;
    local string EntryText;
    local ReplicatedArchetypeEntry Entry;

    ReplicatedComposition.WaveNumber = -1;
    ReplicatedComposition.Types.Length = 0;
    ReplicatedComposition.Archetypes.Length = 0;

    ParseStringIntoArray(Encoded, Halves, "|", FALSE);
    // MILAN CHANGE - 11/24/2026 - Mgamerz
    // WaveNumber|ScalingPlayers|EnemyScoreBudget|Entries
    if (Halves.Length != 4)
    {
        LogInternal("[WAVEDBG] DecodeComposition: malformed composition '" $ Encoded $ "'");
        return;
    }
    ScalingPlayers = int(Halves[1]);
    HostEnemyScoreBudget = int(Halves[2]);
    // END MILAN CHANGE

    ParseStringIntoArray(Halves[3], Entries, ";", TRUE);
    foreach Entries(EntryText, )
    {
        ParseStringIntoArray(EntryText, Fields, ",", FALSE);
        if (Fields.Length != 5)
        {
            LogInternal("[WAVEDBG] DecodeComposition: malformed entry '" $ EntryText $ "'");
            ReplicatedComposition.Types.Length = 0;
            ReplicatedComposition.Archetypes.Length = 0;
            return;
        }
        Entry.EnemyType = Name(Fields[0]);
        Entry.EnemyArchetypeName = Fields[1];
        Entry.MinCount = int(Fields[2]);
        Entry.MaxCount = int(Fields[3]);
        Entry.MaxPerWave = int(Fields[4]);
        ReplicatedComposition.Types.AddItem(Entry.EnemyType);
        ReplicatedComposition.Archetypes.AddItem(Entry);
    }

    // Set last: BeginWaveLoading() treats a matching WaveNumber as "composition is ready".
    ReplicatedComposition.WaveNumber = int(Halves[0]);
    // TEMP WAVEDBG
    LogInternal("[WAVEDBG] DecodeComposition: wave=" $ ReplicatedComposition.WaveNumber $ " entries=" $ ReplicatedComposition.Archetypes.Length);
    // MILAN CHANGE - 11/24/2026 - Mgamerz
    // Re-read server wave budget
    if (ReplicatedComposition.WaveNumber == CurrentWaveNumber && GetWaveOfType('SFXWave_Horde') != None && SFXGRI(WorldInfo.GRI) != None && SFXGRI(WorldInfo.GRI).GetScoreManager() != None)
    {
        SFXGRI(WorldInfo.GRI).GetScoreManager().NewWaveStarted();
    }
    QueueScalingMessage(ReplicatedComposition.WaveNumber, ScalingPlayers);
    // END MILAN CHANGE
}
// END MILAN CHANGE
// MILAN CHANGE - 11/24/2026 - Mgamerz
// Player count difficulty tiering, applied at wave start
public final simulated function bool IsNonPublicMatch()
{
    return SFXGRIMP(WorldInfo.GRI) != None && SFXGRIMP(WorldInfo.GRI).PrivacySetting != 0;
}
public final function int CountScalingPlayers()
{
    local PlayerReplicationInfo PRI;
    local int Count;
    
    if (DebugScalingPlayers > 0 && IsNonPublicMatch())
    {
        return DebugScalingPlayers;
    }
    foreach WorldInfo.GRI.PRIArray(PRI, )
    {
        if (SFXPRIMP(PRI) != None && !PRI.bBot && !PRI.bOnlySpectator && !PRI.bIsInactive)
        {
            Count++;
        }
    }
    return Count;
}
public final simulated function int GetScalingTier(int Players)
{
    return (Max(0, Players - 4) + 1) / 2;
}
public final simulated function float GetScalingBudgetMultiplier(int Players)
{
    if (Players > 4)
    {
        return float(Players) / 4.0 + 0.100000001;
    }
    return 1.0;
}
public final function ApplyPlayerScaling(SFXWave_Horde Wave)
{
    local int OldWavePoints;
    local int OldMaxEnemies;
    
    if (Wave == None)
    {
        return;
    }
    ScalingPlayers = CountScalingPlayers();
    OldWavePoints = Wave.WavePoints;
    OldMaxEnemies = Wave.MaxEnemies;
    Wave.WavePoints = Round(float(Wave.WavePoints) * GetScalingBudgetMultiplier(ScalingPlayers));
    Wave.MaxEnemies += GetScalingTier(ScalingPlayers);
    LogInternal("[SCALING] Wave" @ CurrentWaveNumber @ "players" @ ScalingPlayers @ "tier" @ GetScalingTier(ScalingPlayers) @ "multiplier" @ GetScalingBudgetMultiplier(ScalingPlayers) @ "points" @ OldWavePoints @ "->" @ Wave.WavePoints @ "cap" @ OldMaxEnemies @ "->" @ Wave.MaxEnemies, );
}
private final function PickBonusEnemies(SFXWave_Horde Wave, int Count)
{
    local int i;
    local int EnemyIndex;
    local int Cost;
    local int BestEntry;
    local int BestCost;
    local int SecondEntry;
    local int SecondCost;
    local int PickEntry;
    
    Wave.PendingBonusEnemyIndices.Length = 0;
    if (Count <= 0)
    {
        return;
    }
    BestEntry = -1;
    BestCost = -1;
    SecondEntry = -1;
    SecondCost = -1;
    for (i = 0; i < ReplicatedComposition.Archetypes.Length; i++)
    {
        EnemyIndex = Wave.EnemyList.Find('EnemyType', ReplicatedComposition.Archetypes[i].EnemyType);
        if (EnemyIndex == -1)
        {
            continue;
        }
        // Find most expensive and second most expensive enemies
        Cost = Wave.EnemyList[EnemyIndex].WaveCost;
        if (Cost > BestCost)
        {
            SecondEntry = BestEntry;
            SecondCost = BestCost;
            BestEntry = i;
            BestCost = Cost;
            continue;
        }
        if (Cost > SecondCost)
        {
            SecondEntry = i;
            SecondCost = Cost;
        }
    }
    if (BestEntry == -1)
    {
        LogInternal("[SCALING] No roster entry for bonus enemies", );
        return;
    }
    for (i = 0; i < Count; i++)
    {
        PickEntry = BestEntry;
        // Sometimes pick second entry for variance
        if (SecondEntry != -1 && Rand(3) == 1)
        {
            PickEntry = SecondEntry;
        }
        Wave.PendingBonusEnemyIndices.AddItem(Wave.EnemyList.Find('EnemyType', ReplicatedComposition.Archetypes[PickEntry].EnemyType));
        if (ReplicatedComposition.Archetypes[PickEntry].MaxPerWave > 0)
        {
            ReplicatedComposition.Archetypes[PickEntry].MaxPerWave++;
        }
        LogInternal("[SCALING] Bonus enemy" @ ReplicatedComposition.Archetypes[PickEntry].EnemyType @ "max per wave" @ ReplicatedComposition.Archetypes[PickEntry].MaxPerWave, );
    }
}
// Ticker message halfway between waves when the tier changes
public final simulated function QueueScalingMessage(int WaveNumber, int Players)
{
    local int Tier;
    
    Tier = GetScalingTier(Players);
    PendingScalingMessage = 0;
    if (WaveNumber == 0)
    {
        if (Tier > 0)
        {
            PendingScalingMessage = 1;
        }
    }
    else if (bSeenScalingTier)
    {
        if (Tier > LastScalingTier)
        {
            PendingScalingMessage = 2;
        }
        else if (Tier < LastScalingTier)
        {
            PendingScalingMessage = 3;
        }
    }
    LastScalingTier = Tier;
    bSeenScalingTier = TRUE;
    if (PendingScalingMessage != 0 && WorldInfo.GRI != None)
    {
        // We post message most of the way through wave delay to make sure ticker system has calmed down from wave end madness
        WorldInfo.GRI.SetTimer(BetweenWaveDelay * 0.75, FALSE, 'ShowScalingMessage', Self);
    }
}
public final simulated function ShowScalingMessage()
{
    local SFXMPEventTicker EventTicker;
    
    if (SFXGRI(WorldInfo.GRI) == None)
    {
        return;
    }
    EventTicker = SFXGRI(WorldInfo.GRI).GetEventTicker();
    if (EventTicker == None)
    {
        return;
    }
    switch (PendingScalingMessage)
    {
        case 1:
            // Match start - enemy has reinforcements
            EventTicker.AddTickerEntry(Class'SFXGame'.static.GetSimpleString(srEnemyReinforcements, TRUE));
            break;
        case 2:
            // Between waves - enemy count has scaled up
            EventTicker.AddTickerEntry(Class'SFXGame'.static.GetSimpleString(srEnemyStronger, TRUE));
            break;
        case 3:
            // Between waves - enemy count has scaled down
            EventTicker.AddTickerEntry(Class'SFXGame'.static.GetSimpleString(srEnemyWeaker, TRUE));
            break;
        default:
            break;
    }
    PendingScalingMessage = 0;
}
// END MILAN CHANGE
// MILAN CHANGE - 12/17/2026 - Mgamerz
// Kill enemies that are stuck
public function CheckStuckEnemies()
{
    local SFXWave_Horde Wave;
    local SFXAI_Core AI;
    local BioPawn Enemy;
    local Vector PreviousLocation;
    local BioCustomAction CustomAction;
    local SFXCustomReachSpec CustomReachSpec;
    local int i;
    local int Index;
    
    if (WorldInfo.bPlayersOnly || WorldInfo.bPlayersOnlyPending || WorldInfo.Pauser != None)
    {
        return;
    }
    Wave = SFXWave_Horde(GetWaveOfType('SFXWave_Horde'));
    if (Wave == None)
    {
        StuckEnemies.Length = 0;
        return;
    }
    for (i = StuckEnemies.Length - 1; i >= 0; i--)
    {
        if (StuckEnemies[i].Enemy == None || StuckEnemies[i].Enemy.bDeleteMe || StuckEnemies[i].Enemy.IsDead())
        {
            StuckEnemies.Remove(i, 1);
        }
    }
    for (i = 0; i < Wave.EnemiesSpawned.Length; i++)
    {
        Enemy = BioPawn(Wave.EnemiesSpawned[i].Enemy);
        if (Enemy == None || Enemy.bDeleteMe || Enemy.IsDead())
        {
            continue;
        }
        Index = StuckEnemies.Find('Enemy', Enemy);
        if (Index == -1)
        {
            Index = StuckEnemies.Length;
            StuckEnemies.Add(1);
            StuckEnemies[Index].Enemy = Enemy;
            ResetStuckEnemy(Index);
            continue;
        }
        AI = SFXAI_Core(Enemy.Controller);
        if (!CanEnemyGetStuck(Enemy, AI) || VSizeSq(Enemy.location - StuckEnemies[Index].StuckLocation) > StuckEnemyRadius * StuckEnemyRadius)
        {
            // Enemy can't be stuck
            ResetStuckEnemy(Index);
            continue;
        }
        PreviousLocation = StuckEnemies[Index].LastLocation;
        StuckEnemies[Index].LastLocation = Enemy.location;
        if (Enemy.Physics == EPhysics.PHYS_RigidBody)
        {
            StuckEnemies[Index].CustomAction = 0;
            StuckEnemies[Index].CustomActionTime = 0.0;
            continue;
        }
        CustomAction = None;
        if (Enemy.CurrentCustomAction != 0)
        {
            Enemy.GetCurrentCustomAction(CustomAction);
        }
        // Pawn is busy - don't track right now...
        if (Enemy.CurrentCustomAction != 0 && SFXCustomAction_ReachSpecMove(CustomAction) == None)
        {
            // ... unless the same action never ends
            if (Enemy.CurrentCustomAction == StuckEnemies[Index].CustomAction)
            {
                StuckEnemies[Index].CustomActionTime += 1.0;
                if (StuckEnemies[Index].CustomActionTime >= StuckEnemyTimeout)
                {
                    KillStuckEnemy(Index, AI);
                    return;
                }
            }
            else
            {
                StuckEnemies[Index].CustomAction = Enemy.CurrentCustomAction;
                StuckEnemies[Index].CustomActionTime = 0.0;
            }
            continue;
        }
        StuckEnemies[Index].CustomAction = 0;
        StuckEnemies[Index].CustomActionTime = 0.0;
        StuckEnemies[Index].StuckTime += 1.0;
        CustomReachSpec = SFXCustomReachSpec(AI.CurrentPath);
        if (CustomAction != None)
        {
            StuckEnemies[Index].FailedMoves++;
        }
        else if (CustomReachSpec != None && CustomReachSpec.BlockingPawn != None && CustomReachSpec.BlockingPawn != Enemy)
        {
            // Waiting on a move spec another pawn is currently occupying
            StuckEnemies[Index].FailedMoves++;
        }
        else if (Enemy.FindAnchorFailedTime != StuckEnemies[Index].LastAnchorFailedTime)
        {
            // Not on the nav network
            StuckEnemies[Index].LastAnchorFailedTime = Enemy.FindAnchorFailedTime;
            StuckEnemies[Index].FailedMoves++;
        }
        else if (AI.MoveTarget != None && VSizeSq(Enemy.location - PreviousLocation) < 400.0)
        {
            // Has a path but isn't moving along it for some reason
            StuckEnemies[Index].FailedMoves++;
        }
        if (StuckEnemies[Index].StuckTime >= StuckEnemyTimeout)
        {
            if (StuckEnemies[Index].FailedMoves >= StuckEnemyMinFailedMoves)
            {
                KillStuckEnemy(Index, AI);
                return;
            }
            // Staying put on purpose, start over
            ResetStuckEnemy(Index);
        }
    }
}
// Filters out the following:
// EnableAllAI, ToggleAI, SetActive
// Add more if needed
private final function bool CanEnemyGetStuck(BioPawn Enemy, SFXAI_Core AI)
{
    if (AI == None || int(Enemy.GetTeamNum()) != 1)
    {
        return FALSE;
    }
    if (!AI.IsEnabled() || SFXAICmd_Disabled(AI.CommandList) != None)
    {
        return FALSE;
    }
    if (AI.bNoTick || AI.bTickIsDisabled || Enemy.bNoTick || Enemy.bTickIsDisabled)
    {
        return FALSE;
    }
    return TRUE;
}
// Resets stuck enemy info for the given index
private final function ResetStuckEnemy(int Index)
{
    StuckEnemies[Index].StuckLocation = StuckEnemies[Index].Enemy.location;
    StuckEnemies[Index].LastLocation = StuckEnemies[Index].Enemy.location;
    StuckEnemies[Index].StuckTime = 0.0;
    StuckEnemies[Index].LastAnchorFailedTime = StuckEnemies[Index].Enemy.FindAnchorFailedTime;
    StuckEnemies[Index].FailedMoves = 0;
    StuckEnemies[Index].CustomAction = 0;
    StuckEnemies[Index].CustomActionTime = 0.0;
}

private final function KillStuckEnemy(int Index, SFXAI_Core AI)
{
    local BioPawn Enemy;
    local SFXModule_Damage DamageMod;
    
    Enemy = StuckEnemies[Index].Enemy;
    LogInternal("[STUCK] Killing" @ Enemy @ "map" @ WorldInfo.GetMapName() @ "location" @ Enemy.location @ "physics" @ Enemy.Physics @ "anchor" @ Enemy.Anchor @ "last anchor" @ Enemy.LastAnchor @ "move target" @ AI.MoveTarget @ "custom action" @ Enemy.CurrentCustomAction @ "failed moves" @ StuckEnemies[Index].FailedMoves, );
    StuckEnemies.Remove(Index, 1);
    DamageMod = Enemy.GetModule(Class'SFXModule_Damage');
    if (DamageMod == None || !DamageMod.KillForStasis(FALSE, Enemy.LastHitBy, Class'SFXDamageType_Suicide'))
    {
        // Force kill
        PawnDied(Enemy);
        Enemy.Destroy();
        AI.Destroy();
    }
}
// END MILAN CHANGE

replication
{
    if (!bNetInitial && bNetDirty && Role == ENetRole.ROLE_Authority)
        ReplicatedWaveEventInfo;
    if (bNetDirty && Role == ENetRole.ROLE_Authority)
        HordeManager, OperationManager;
    // MILAN CHANGE - Host-pushed wave composition, encoded (see ReplicatedComposition)
    if (bNetDirty && Role == ENetRole.ROLE_Authority)
        ReplicatedCompositionString;
    // END MILAN CHANGE
}

//class default properties can be edited in the Properties tab for the class's Default__ object.
defaultproperties
{
    OperationWaves = ({WaveNumber = 2, CreditScale = 0.150000006}, 
                      {WaveNumber = 5, CreditScale = 0.25}, 
                      {WaveNumber = 9, CreditScale = 0.600000024}, 
                      {WaveNumber = 10, CreditScale = 0.0}
                     )
    BioSimpleDialogClassName = "SFXGameMPContent.BioSimpleDlgContainer_Horde"
    ForcedClasses = (Class'SFXWave_Horde_Cerberus', 
                     Class'SFXWave_Horde_Geth', 
                     Class'SFXWave_Horde_Reaper', 
                     Class'SFXEngagement_Annex', 
                     Class'SFXEngagement_Assassination', 
                     Class'SFXEngagement_Disarm', 
                     Class'SFXEngagement_Extraction', 
                     Class'SFXEngagement_Retrieve'
                    )
    OperationWaveType = Class'SFXWave_Operation'
    NumWaves = 11
    InitialStartDelay = 10.0
    InitialInstructionDelay = 3.0
    BetweenWaveDelay = 10.0
    srWaveNumberPopup = $572616
    srWaveCompletePopup = $708507
    ManDownVOCooldown = 4.0
    OperationEnemyBudgetMultiplier = 3.0
    bExtractionWaveEnabled = TRUE
    srEnemyReinforcements = $49876003
    srEnemyStronger = $49876004
    srEnemyWeaker = $49876005
    StuckEnemyTimeout = 30.0
    StuckEnemyRadius = 100.0
    StuckEnemyMinFailedMoves = 5
}
