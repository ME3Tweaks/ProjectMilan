// NEW to Milan - 11/28/2026 - Mgamerz
// Generic actor that is used to replicate matinees to clients
Class MilanMatineeMirror extends Actor;

struct MirrorChannelConfig
{
    // Interps to mirror
    var array<SeqAct_Interp> Interps;
};
// Replicated data about the matinee state. Only changes when a play starts or stops
struct MirrorState
{
    var SeqAct_Interp Interp;
    var int PlayId;
    var float PlayRate;
    var float Length;
    var bool bPlaying;
};

// Matinees in one channel drive the same actors and never play together
var array<MilanMatineeMirror.MirrorChannelConfig> Channels;
var repnotify MilanMatineeMirror.MirrorState States[4];
// Split from struct to reduce network traffic
var repnotify float Positions[4];
var transient float HostLastPosition[4];
var transient float HostSentTime[4];
//CLIENT ONLY: Last state receive time, applied play and local position per channel
var transient float StateReceiveTime[4];
var transient int ReceivedPlayId[4];
var transient float ReceivedPosition[4];
var transient int AppliedPlayId[4];
var transient float AppliedPosition[4];
var transient bool bAppliedFinal[4];
var transient float ClientStepTime;
// Seconds between client scrubs
var float ClientStepInterval;
// When desynced more than this the client will force snap the matinee
var float ClientSnapError;
// Fraction of the host position error removed per scrub
var float ClientCatchUpRate;
// Seconds between position resyncs while a matinee plays
var float HostResyncInterval;
// Resync early when the host position is this far from what clients predict
var float HostDriftTolerance;

public event simulated function Tick(float DeltaTime)
{
    local int Index;

    Super.Tick(DeltaTime);
    if (Role == ENetRole.ROLE_Authority)
    {
        for (Index = 0; Index < Channels.Length && Index < 4; Index++)
        {
            UpdateHostChannel(Index);
        }
        return;
    }
    ClientStepTime += DeltaTime;
    if (ClientStepTime < ClientStepInterval)
    {
        return;
    }
    for (Index = 0; Index < 4; Index++)
    {
        ApplyClientChannel(Index, ClientStepTime);
    }
    ClientStepTime = 0.0;
}
public function UpdateHostChannel(int Index)
{
    local SeqAct_Interp Candidate;
    local SeqAct_Interp Playing;
    local int InterpIndex;
    local float Predicted;
    local bool bSend;

    for (InterpIndex = 0; InterpIndex < Channels[Index].Interps.Length; InterpIndex++)
    {
        Candidate = Channels[Index].Interps[InterpIndex];
        if (Candidate == None || !Candidate.bIsPlaying)
        {
            continue;
        }
        // Prefer a matinee that just started over the one being mirrored
        if (Playing == None || Candidate != States[Index].Interp)
        {
            Playing = Candidate;
        }
    }
    if (Playing != None)
    {
        // A new matinee, or a replay of the same one (position went backwards)
        if (Playing != States[Index].Interp || !States[Index].bPlaying || Playing.Position < HostLastPosition[Index])
        {
            States[Index].PlayId++;
            States[Index].Interp = Playing;
            States[Index].bPlaying = TRUE;
            bSend = TRUE;
        }
        if (Playing.PlayRate != States[Index].PlayRate)
        {
            States[Index].PlayRate = Playing.PlayRate;
            bSend = TRUE;
        }
        if (Playing.InterpData != None)
        {
            States[Index].Length = Playing.InterpData.InterpLength;
        }
        HostLastPosition[Index] = Playing.Position;
        if (!bSend)
        {
            Predicted = Positions[Index] + States[Index].PlayRate * (WorldInfo.TimeSeconds - HostSentTime[Index]);
            bSend = Abs(Playing.Position - Predicted) > HostDriftTolerance || WorldInfo.TimeSeconds - HostSentTime[Index] >= HostResyncInterval;
        }
        if (bSend)
        {
            SendPosition(Index, Playing.Position);
        }
        return;
    }
    if (States[Index].bPlaying)
    {
        States[Index].bPlaying = FALSE;
        if (States[Index].Interp != None)
        {
            HostLastPosition[Index] = States[Index].Interp.Position;
        }
        SendPosition(Index, HostLastPosition[Index]);
    }
}
public function SendPosition(int Index, float Position)
{
    Positions[Index] = Position;
    HostSentTime[Index] = WorldInfo.TimeSeconds;
    bForceNetUpdate = TRUE;
}
// Attempts to bring client into sync with host on this channel
public simulated function ApplyClientChannel(int Index, float StepDelta)
{
    local float Target;
    local float NextPosition;

    if (States[Index].Interp == None || States[Index].PlayId == 0)
    {
        return;
    }
    Target = Positions[Index];
    if (States[Index].bPlaying)
    {
        Target += States[Index].PlayRate * (WorldInfo.TimeSeconds - StateReceiveTime[Index]);
    }
    if (States[Index].Length > 0.0)
    {
        Target = FClamp(Target, 0.0, States[Index].Length);
    }
    if (States[Index].PlayId != AppliedPlayId[Index])
    {
        // New play, start it from the top without firing events
        AppliedPlayId[Index] = States[Index].PlayId;
        AppliedPosition[Index] = 0.0;
        bAppliedFinal[Index] = FALSE;
        States[Index].Interp.SetPosition(0.0, TRUE);
    }
    if (bAppliedFinal[Index])
    {
        return;
    }
    if (!States[Index].bPlaying)
    {
        AppliedPosition[Index] = Target;
        bAppliedFinal[Index] = TRUE;
        States[Index].Interp.SetPosition(Target, FALSE);
        return;
    }
    // Local clock eases toward the host, but never backwards!
    NextPosition = AppliedPosition[Index] + States[Index].PlayRate * StepDelta;
    if (Abs(Target - NextPosition) > ClientSnapError)
    {
        NextPosition = Target;
    }
    else
    {
        NextPosition += (Target - NextPosition) * ClientCatchUpRate;
    }
    NextPosition = FMax(NextPosition, AppliedPosition[Index]);
    if (States[Index].Length > 0.0)
    {
        NextPosition = FMin(NextPosition, States[Index].Length);
    }
    if (NextPosition == AppliedPosition[Index])
    {
        return;
    }
    AppliedPosition[Index] = NextPosition;
    States[Index].Interp.SetPosition(NextPosition, FALSE);
}
public event simulated function ReplicatedEvent(Name VarName)
{
    local int Index;

    if (VarName == 'States' || VarName == 'Positions')
    {
        for (Index = 0; Index < 4; Index++)
        {
            if (Positions[Index] != ReceivedPosition[Index] || States[Index].PlayId != ReceivedPlayId[Index])
            {
                ReceivedPosition[Index] = Positions[Index];
                ReceivedPlayId[Index] = States[Index].PlayId;
                StateReceiveTime[Index] = WorldInfo.TimeSeconds;
            }
        }
        return;
    }
    Super.ReplicatedEvent(VarName);
}

replication
{
    if (Role == ENetRole.ROLE_Authority && bNetDirty)
        States, Positions;
}

//class default properties can be edited in the Properties tab for the class's Default__ object.
defaultproperties
{
    ClientStepInterval = 0.0500000007
    ClientSnapError = 1.0
    ClientCatchUpRate = 0.200000003
    HostResyncInterval = 1.0
    HostDriftTolerance = 0.100000001
    NetUpdateFrequency = 2.0
    NetPriority = 2.70000005
    bAlwaysRelevant = TRUE
    bReplicateMovement = FALSE
    bSkipActorPropertyReplication = TRUE
    bHidden = TRUE
    RemoteRole = ENetRole.ROLE_SimulatedProxy
}
