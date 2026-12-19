// Source: ME3, SFXEngagement_Extraction
// MILAN CHANGE - 12/18/2026 - Mgamerz
// Replicate the shuttle entrance so clients fire SFXSeqEvt_StartExtractionShuttle themselves
Class SFXObjective_ExtractionPoint extends SFXOperationObjective
    placeable
    config(Game);

var array<SFXPawn_Player> PlayersInZone;
var Object.Vector ExtractionZoneEmitterTranslation;
var SFXDecalActorSpawnable GroundDecal;
var SFXDecalActorSpawnable GroundDecalArchetype;
var ParticleSystem PS_ExtractionZoneTemplate;
var SFXEmitter ExtractionZoneEmitter;
var float ExtractionZoneTemplateScale;
var stringref srObjectiveMarker;
var config float ShuttleArriveStart;
var config float ShuttleMatineeDuration;
var config float LastNotificationTime;
var config float ShuttleArrivedEndOfMatchDelay;
var config float ShuttleFarAwayPct;
var config float ShuttleClosePct;
var config float UpdateMusicFrequency;
var float MusicRTPCValue;
var config float MusicRTPCMax;
var config bool GroundDecalEnabled;
var bool bShuttleDeparted;
var bool bShuttleArrived;
var repnotify bool bShuttleEntranceStarted;
var transient bool bShuttleEventFired;
var transient int ShuttleEventAttempts;

public event simulated function Destroyed()
{
    OnShuttleDepart();
    ClearTimer('UpdateMusicRTPC');
    ClearWaveTimers();
    if (GroundDecal != None)
    {
        GroundDecal.Destroy();
    }
    if (ExtractionZoneEmitter != None)
    {
        ExtractionZoneEmitter.SetLifetime(0.100000001);
        ExtractionZoneEmitter.ParticleSystemComponent.SetActive(FALSE);
        ExtractionZoneEmitter.Destroy();
        ExtractionZoneEmitter = None;
    }
    Super.Destroyed();
}
public simulated function PostBeginPlay()
{
    local SFXModule_MarkerObjective ObjectiveModule;
    local SFXPawn_Player Player;
    
    Super.PostBeginPlay();
    ObjectiveModule = GetModule(Class'SFXModule_MarkerObjective');
    ObjectiveModule.MarkerType = "ExtractionPoint";
    ObjectiveModule.MarkerLabel = srObjectiveMarker;
    GroundDecal = Spawn(Class'SFXDecalActorSpawnable', Self, 'ExtractionDecal', location, Rotator(vect(0.0, 0.0, -1.0)), GroundDecalArchetype, TRUE, FALSE);
    ExtractionZoneEmitter = Spawn(Class'SFXEmitter', Self, 'ExtractionEmitter', location + ExtractionZoneEmitterTranslation, Rotation, , TRUE, FALSE);
    if (ExtractionZoneEmitter != None)
    {
        ExtractionZoneEmitter.SetTemplate(PS_ExtractionZoneTemplate);
        ExtractionZoneEmitter.SetLifetime(0.0);
        ExtractionZoneEmitter.ParticleSystemComponent.SetScale(ExtractionZoneTemplateScale);
        ExtractionZoneEmitter.ParticleSystemComponent.SetActive(TRUE);
    }
    foreach WorldInfo.AllPawns(Class'SFXPawn_Player', Player)
    {
        if (Player.IsOverlapping(Self))
        {
            PlayersInZone.AddItem(Player);
        }
    }
    if (Role == ENetRole.ROLE_Authority)
    {
        SimpleDialogPlayer.PlayVOEventRandomLine('WaveStartedInstructions');
        PlayPlayerAcknowledgment(SimpleDialogPlayer.LastEventDuration + 0.5, TRUE);
        SetTimer(ShuttleArriveStart, FALSE, 'StartShuttleEntrance', );
        SetTimer(LastNotificationTime, FALSE, 'LastNotification', );
        SetTimer(ShuttleArriveStart * ShuttleFarAwayPct, FALSE, 'PlayShuttleFarAway', );
        SetTimer(ShuttleArriveStart * ShuttleClosePct, FALSE, 'PlayShuttleClose', );
    }
    MusicRTPCValue = 0.0;
    SetTimer(UpdateMusicFrequency, TRUE, 'UpdateMusicRTPC', );
}
public event simulated function ReplicatedEvent(Name VarName)
{
    Super.ReplicatedEvent(VarName);
    if (VarName == 'bShuttleEntranceStarted' && bShuttleEntranceStarted)
    {
        TriggerShuttleEvent();
    }
}
public event simulated function Touch(Actor Other, PrimitiveComponent OtherComp, Object.Vector HitLocation, Object.Vector HitNormal)
{
    local SFXPawn_Player Player;
    
    Player = SFXPawn_Player(Other);
    if (Player == None)
    {
        return;
    }
    if (PlayersInZone.Find(Player) == -1)
    {
        PlayersInZone.AddItem(Player);
    }
}
public event simulated function UnTouch(Actor Other)
{
    local SFXPawn_Player Player;
    
    Player = SFXPawn_Player(Other);
    if (Player == None)
    {
        return;
    }
    if (PlayersInZone.Find(Player) != -1)
    {
        PlayersInZone.RemoveItem(Player);
    }
}
public final function ClearWaveTimers()
{
    ClearTimer('StartShuttleEntrance');
    ClearTimer('LastNotification');
    ClearTimer('ShuttleArrived');
    ClearTimer('ShuttleTryToDepart');
    ClearTimer('PlayShuttleFarAway');
    ClearTimer('PlayShuttleClose');
}
public final simulated function EndMatch()
{
    SFXGRI(WorldInfo.GRI).WaveCoordinator.FinishActiveWaves();
}
public final function LastNotification()
{
    SimpleDialogPlayer.PlayVOEventRandomLine('RunningOutOfTime');
}
public final function OnShuttleArrived()
{
    bShuttleArrived = TRUE;
    SimpleDialogPlayer.PlayVOEventRandomLine('ShuttleArrived');
    SetTimer(ShuttleArrivedEndOfMatchDelay, FALSE, 'OnShuttleDepart', );
}
public final function OnShuttleDepart()
{
    local array<SFXPawn_Player> ExtractedPlayers;
    local SFXScoreManager ScoreManager;
    local SFXPawn_Player Player;
    local bool bEveryoneExtracted;
    
    if (bShuttleDeparted)
    {
        return;
    }
    bShuttleDeparted = TRUE;
    ClearWaveTimers();
    bEveryoneExtracted = TRUE;
    ScoreManager = SFXGRI(WorldInfo.GRI).GetScoreManager();
    if (ScoreManager != None)
    {
        foreach WorldInfo.AllPawns(Class'SFXPawn_Player', Player)
        {
            if (PlayersInZone.Find(Player) != -1 && !Player.IsDead())
            {
                ExtractedPlayers.AddItem(Player);
            }
            else
            {
                bEveryoneExtracted = FALSE;
            }
        }
        ScoreManager.PlayersExtracted(ExtractedPlayers);
    }
    if (bEveryoneExtracted)
    {
        SimpleDialogPlayer.PlayVOEventRandomLine('EveryoneExtracted');
    }
    else
    {
        SimpleDialogPlayer.PlayVOEventRandomLine('ShuttleDeparting');
    }
    EndMatch();
}
public final function PlayShuttleClose()
{
    SimpleDialogPlayer.PlayVOEventRandomLine('ShuttleClose');
}
public final function PlayShuttleFarAway()
{
    SimpleDialogPlayer.PlayVOEventRandomLine('ShuttleFarAway');
}
public final function StartShuttleEntrance()
{
    SetTimer(ShuttleMatineeDuration, FALSE, 'OnShuttleArrived', );
    bShuttleEntranceStarted = TRUE;
    bForceNetUpdate = TRUE;
    TriggerShuttleEvent();
}
public final simulated function TriggerShuttleEvent()
{
    local array<SequenceObject> SeqObjs;
    local SequenceObject Sequence;
    
    if (bShuttleEventFired)
    {
        return;
    }
    if (WorldInfo.GetGameSequence() != None)
    {
        WorldInfo.GetGameSequence().FindSeqObjectsByClass(Class'SFXSeqEvt_StartExtractionShuttle', TRUE, SeqObjs);
    }
    foreach SeqObjs(Sequence, )
    {
        if (SFXSeqEvt_StartExtractionShuttle(Sequence) != None && SFXSeqEvt_StartExtractionShuttle(Sequence).CheckActivate(Self, Self))
        {
            bShuttleEventFired = TRUE;
        }
    }
    if (!bShuttleEventFired && ShuttleEventAttempts++ < 10)
    {
        SetTimer(1.0, FALSE, 'TriggerShuttleEvent', );
    }
}
public final simulated function UpdateMusicRTPC()
{
    if (OwnerWave != None)
    {
        MusicRTPCValue += UpdateMusicFrequency;
        Class'WwiseAudioComponent'.static.SetGlobalRTPCFromScript("Music_MP_Extraction_Time", FClamp(MusicRTPCValue * MusicRTPCMax / OwnerWave.OperationTimeLimit, 0.0, MusicRTPCMax));
    }
}

replication
{
    if (bNetDirty && Role == ENetRole.ROLE_Authority)
        bShuttleEntranceStarted;
}

//class default properties can be edited in the Properties tab for the class's Default__ object.
defaultproperties
{
    Begin Object Class=CylinderComponent Name=CollisionCylinder0
        CollisionHeight = 80.0
        CollisionRadius = 800.0
        ReplacementPrimitive = None
        CollideActors = TRUE
        BlockZeroExtent = FALSE
        CanBlockCamera = FALSE
    End Object
    Begin Template Class=StaticMeshComponent Name=MeshComp0
        ReplacementPrimitive = None
        LightEnvironment = MyLightEnvironment
    End Template
    Begin Template Class=DynamicLightEnvironmentComponent Name=MyLightEnvironment
    End Template
    Begin Object Class=SFXModule_MarkerObjective Name=ObjectiveModule0
        MarkerOffset = {X = 0.0, Y = 0.0, Z = 100.0}
    End Object
    Begin Object Class=BioSimpleDialog Name=SimpleDialog0
        DialogLinesMale = ({srText = $657433, pCue = None}, 
                           {srText = $657434, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657434_m_Play'}, 
                           {srText = $657435, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657435_m_Play'}, 
                           {srText = $657436, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657436_m_Play'}, 
                           {srText = $657437, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657437_m_Play'}, 
                           {srText = $657438, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657438_m_Play'}, 
                           {srText = $657439, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657439_m_Play'}, 
                           {srText = $657440, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657440_m_Play'}, 
                           {srText = $657441, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657441_m_Play'}, 
                           {srText = $657442, pCue = None}, 
                           {srText = $657443, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657443_m_Play'}, 
                           {srText = $657444, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657444_m_Play'}, 
                           {srText = $657445, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657445_m_Play'}, 
                           {srText = $657446, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657446_m_Play'}, 
                           {srText = $657447, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657447_m_Play'}, 
                           {srText = $657448, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657448_m_Play'}, 
                           {srText = $657449, pCue = None}, 
                           {srText = $657450, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657450_m_Play'}, 
                           {srText = $657451, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657451_m_Play'}, 
                           {srText = $657452, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657452_m_Play'}, 
                           {srText = $657453, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657453_m_Play'}, 
                           {srText = $657454, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657454_m_Play'}, 
                           {srText = $657455, pCue = None}, 
                           {srText = $657456, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657456_m_Play'}, 
                           {srText = $657457, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657457_m_Play'}, 
                           {srText = $657458, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657458_m_Play'}, 
                           {srText = $657459, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657459_m_Play'}, 
                           {srText = $657460, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657460_m_Play'}, 
                           {srText = $657461, pCue = None}, 
                           {srText = $657462, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657462_m_Play'}, 
                           {srText = $657463, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657463_m_Play'}, 
                           {srText = $657464, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657464_m_Play'}, 
                           {srText = $657465, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657465_m_Play'}, 
                           {srText = $657466, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657466_m_Play'}, 
                           {srText = $657467, pCue = None}, 
                           {srText = $657468, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657468_m_Play'}, 
                           {srText = $657469, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657469_m_Play'}, 
                           {srText = $657470, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657470_m_Play'}, 
                           {srText = $657471, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657471_m_Play'}, 
                           {srText = $657472, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657472_m_Play'}, 
                           {srText = $658419, pCue = None}, 
                           {srText = $658420, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_658420_m_Play'}, 
                           {srText = $658421, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_658421_m_Play'}, 
                           {srText = $658422, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_658422_m_Play'}, 
                           {srText = $658423, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_658423_m_Play'}, 
                           {srText = $658424, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_658424_m_Play'}, 
                           {srText = $658425, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_658425_m_Play'}, 
                           {srText = $658426, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_658426_m_Play'}, 
                           {srText = $658427, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_658427_m_Play'}, 
                           {srText = $686863, pCue = None}, 
                           {srText = $686864, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686864_m_Play'}, 
                           {srText = $686865, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686865_m_Play'}, 
                           {srText = $686866, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686866_m_Play'}, 
                           {srText = $686867, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686867_m_Play'}, 
                           {srText = $686868, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686868_m_Play'}, 
                           {srText = $686869, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686869_m_Play'}, 
                           {srText = $686870, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686870_m_Play'}, 
                           {srText = $686871, pCue = None}, 
                           {srText = $686872, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686872_m_Play'}, 
                           {srText = $686873, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686873_m_Play'}, 
                           {srText = $686874, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686874_m_Play'}, 
                           {srText = $686875, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686875_m_Play'}, 
                           {srText = $686876, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686876_m_Play'}, 
                           {srText = $686877, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686877_m_Play'}, 
                           {srText = $686878, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686878_m_Play'}, 
                           {srText = $686879, pCue = None}, 
                           {srText = $686880, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686880_m_Play'}, 
                           {srText = $686881, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686881_m_Play'}, 
                           {srText = $686882, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686882_m_Play'}, 
                           {srText = $686883, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686883_m_Play'}, 
                           {srText = $686884, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686884_m_Play'}, 
                           {srText = $686885, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686885_m_Play'}, 
                           {srText = $686886, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686886_m_Play'}, 
                           {srText = $686887, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686887_m_Play'}, 
                           {srText = $686888, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686888_m_Play'}, 
                           {srText = $686889, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686889_m_Play'}, 
                           {srText = $686890, pCue = None}, 
                           {srText = $686891, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686891_m_Play'}, 
                           {srText = $686892, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686892_m_Play'}, 
                           {srText = $686893, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686893_m_Play'}, 
                           {srText = $686894, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686894_m_Play'}, 
                           {srText = $686895, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686895_m_Play'}, 
                           {srText = $686896, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686896_m_Play'}, 
                           {srText = $686897, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686897_m_Play'}, 
                           {srText = $686898, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686898_m_Play'}, 
                           {srText = $686899, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686899_m_Play'}, 
                           {srText = $686900, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686900_m_Play'}
                          )
        DialogLinesFemale = ({srText = $657433, pCue = None}, 
                             {srText = $657434, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657434_f_Play'}, 
                             {srText = $657435, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657435_f_Play'}, 
                             {srText = $657436, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657436_f_Play'}, 
                             {srText = $657437, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657437_f_Play'}, 
                             {srText = $657438, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657438_f_Play'}, 
                             {srText = $657439, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657439_f_Play'}, 
                             {srText = $657440, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657440_f_Play'}, 
                             {srText = $657441, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657441_f_Play'}, 
                             {srText = $657442, pCue = None}, 
                             {srText = $657443, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657443_f_Play'}, 
                             {srText = $657444, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657444_f_Play'}, 
                             {srText = $657445, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657445_f_Play'}, 
                             {srText = $657446, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657446_f_Play'}, 
                             {srText = $657447, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657447_f_Play'}, 
                             {srText = $657448, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657448_f_Play'}, 
                             {srText = $657449, pCue = None}, 
                             {srText = $657450, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657450_f_Play'}, 
                             {srText = $657451, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657451_f_Play'}, 
                             {srText = $657452, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657452_f_Play'}, 
                             {srText = $657453, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657453_f_Play'}, 
                             {srText = $657454, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657454_f_Play'}, 
                             {srText = $657455, pCue = None}, 
                             {srText = $657456, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657456_f_Play'}, 
                             {srText = $657457, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657457_f_Play'}, 
                             {srText = $657458, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657458_f_Play'}, 
                             {srText = $657459, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657459_f_Play'}, 
                             {srText = $657460, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657460_f_Play'}, 
                             {srText = $657461, pCue = None}, 
                             {srText = $657462, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657462_f_Play'}, 
                             {srText = $657463, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657463_f_Play'}, 
                             {srText = $657464, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657464_f_Play'}, 
                             {srText = $657465, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657465_f_Play'}, 
                             {srText = $657466, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657466_f_Play'}, 
                             {srText = $657467, pCue = None}, 
                             {srText = $657468, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657468_f_Play'}, 
                             {srText = $657469, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657469_f_Play'}, 
                             {srText = $657470, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657470_f_Play'}, 
                             {srText = $657471, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657471_f_Play'}, 
                             {srText = $657472, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_657472_f_Play'}, 
                             {srText = $658419, pCue = None}, 
                             {srText = $658420, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_658420_f_Play'}, 
                             {srText = $658421, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_658421_f_Play'}, 
                             {srText = $658422, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_658422_f_Play'}, 
                             {srText = $658423, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_658423_f_Play'}, 
                             {srText = $658424, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_658424_f_Play'}, 
                             {srText = $658425, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_658425_f_Play'}, 
                             {srText = $658426, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_658426_f_Play'}, 
                             {srText = $658427, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_658427_f_Play'}, 
                             {srText = $686863, pCue = None}, 
                             {srText = $686864, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686864_f_Play'}, 
                             {srText = $686865, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686865_f_Play'}, 
                             {srText = $686866, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686866_f_Play'}, 
                             {srText = $686867, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686867_f_Play'}, 
                             {srText = $686868, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686868_f_Play'}, 
                             {srText = $686869, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686869_f_Play'}, 
                             {srText = $686870, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686870_f_Play'}, 
                             {srText = $686871, pCue = None}, 
                             {srText = $686872, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686872_f_Play'}, 
                             {srText = $686873, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686873_f_Play'}, 
                             {srText = $686874, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686874_f_Play'}, 
                             {srText = $686875, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686875_f_Play'}, 
                             {srText = $686876, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686876_f_Play'}, 
                             {srText = $686877, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686877_f_Play'}, 
                             {srText = $686878, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686878_f_Play'}, 
                             {srText = $686879, pCue = None}, 
                             {srText = $686880, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686880_f_Play'}, 
                             {srText = $686881, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686881_f_Play'}, 
                             {srText = $686882, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686882_f_Play'}, 
                             {srText = $686883, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686883_f_Play'}, 
                             {srText = $686884, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686884_f_Play'}, 
                             {srText = $686885, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686885_f_Play'}, 
                             {srText = $686886, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686886_f_Play'}, 
                             {srText = $686887, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686887_f_Play'}, 
                             {srText = $686888, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686888_f_Play'}, 
                             {srText = $686889, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686889_f_Play'}, 
                             {srText = $686890, pCue = None}, 
                             {srText = $686891, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686891_f_Play'}, 
                             {srText = $686892, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686892_f_Play'}, 
                             {srText = $686893, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686893_f_Play'}, 
                             {srText = $686894, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686894_f_Play'}, 
                             {srText = $686895, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686895_f_Play'}, 
                             {srText = $686896, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686896_f_Play'}, 
                             {srText = $686897, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686897_f_Play'}, 
                             {srText = $686898, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686898_f_Play'}, 
                             {srText = $686899, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686899_f_Play'}, 
                             {srText = $686900, pCue = WwiseEvent'ss_mp_extraction_narr_v1_D.Audio.VO_686900_f_Play'}
                            )
        SimpleVOEvents = ({
                           Lines = ($657434, 
                                    $657435, 
                                    $657436, 
                                    $657437, 
                                    $657438, 
                                    $657439, 
                                    $657440, 
                                    $657441
                                   ), 
                           EventName = 'WaveStartedInstructions', 
                           ReplyLine = $657473
                          }, 
                          {
                           Lines = ($657443, $657444, $657445, $657446, $657447, $657448), 
                           EventName = 'ShuttleArrived', 
                           ReplyLine = $657474
                          }, 
                          {
                           Lines = ($657450, $657451, $657452, $657453, $657454), 
                           EventName = 'RunningOutOfTime', 
                           ReplyLine = $657475
                          }, 
                          {
                           Lines = ($657462, $657463, $657464, $657465, $657466), 
                           EventName = 'ShuttleDeparting', 
                           ReplyLine = $657477
                          }, 
                          {
                           Lines = ($657468, $657469, $657470, $657471, $657472), 
                           EventName = 'EveryoneExtracted', 
                           ReplyLine = $657478
                          }, 
                          {
                           Lines = ($686864, $686865, $686866, $686867, $686868, $686869, $686870), 
                           EventName = 'ShuttleFarAway', 
                           ReplyLine = $686901
                          }, 
                          {
                           Lines = ($686872, $686873, $686874, $686875, $686876, $686877, $686878), 
                           EventName = 'ShuttleClose', 
                           ReplyLine = $686902
                          }
                         )
    End Object
    ExtractionZoneEmitterTranslation = {X = 25.0, Y = 50.0, Z = -100.0}
    GroundDecalArchetype = SFXDecalActorSpawnable'BioVFX_MP_Annex.Archetypes.MP_Annex_Hill_Decal_Arc_02'
    PS_ExtractionZoneTemplate = ParticleSystem'BioVFX_MP_Disarm.Particles.Disarm_Hill'
    ExtractionZoneTemplateScale = 1.0
    srObjectiveMarker = $666276
    ShuttleArriveStart = 110.0
    ShuttleMatineeDuration = 5.0
    LastNotificationTime = 118.0
    ShuttleArrivedEndOfMatchDelay = 5.0
    ShuttleFarAwayPct = 0.330000013
    ShuttleClosePct = 0.660000026
    UpdateMusicFrequency = 0.100000001
    MusicRTPCMax = 120.0
    OwnerWaveClassName = 'SFXEngagement_Extraction'
    SimpleDialogPlayer = SimpleDialog0
    Mesh = MeshComp0
    LightEnvironment = MyLightEnvironment
    ActivateObjectiveOnSpawn = TRUE
    bEnableCombatZone = TRUE
    Components = (None, MyLightEnvironment, MeshComp0, CollisionCylinder0)
    Modules = (ObjectiveModule0)
    CollisionComponent = CollisionCylinder0
    bAlwaysRelevant = TRUE
    bOnlyDirtyReplication = TRUE
    bMovable = FALSE
    bCollideActors = TRUE
    RemoteRole = ENetRole.ROLE_SimulatedProxy
}