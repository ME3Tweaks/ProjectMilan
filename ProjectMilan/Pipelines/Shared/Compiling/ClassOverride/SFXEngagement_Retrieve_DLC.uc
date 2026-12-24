// Source: ME3, Patch_SFXEngagement_Retrieve_DLC
// Decompiled 11/16/2026 10:56:03 PM
// MILAN CHANGE - 11/29/2026 - Mgamerz
// Tuning for pizza run:
// - Prefer longer distance objectives

Class SFXEngagement_Retrieve_DLC extends SFXEngagement_Retrieve_DLC_Base
    perobjectconfig
    config(Game);

// MILAN CHANGE - 11/29/2026 - Mgamerz
struct PickupMeshChoice 
{
    var SFXOperation_ObjectiveData Data;
    var SFXOperation_ObjectiveSpawnPoint.EObjectiveLocation SpawnLocation;
    var string UniqueString;
};
// END MILAN CHANGE

var array<SFXPawn_Player> PlayersCarryingObjects;
var array<SFXOperationObjective> DroppedOffPickups;
var transient array<SFXOperation_ObjectiveSpawnPoint> AvailableSpawnPoints2;
var transient array<SFXWave_Operation.SFXOperation_ObjectiveGroupToSpawn> ObjectiveGroupsToSpawn2;
var config string DropOffZoneSpawnTag;
var config string DropOffZoneObjectiveType;
var config array<int> ObjectReturnedVOLines;
var config int NumDropOffsRequired;
var config stringref srPickupDroppedOff;
var config float ActivateObjectiveDelay;
var transient float WaveStartedTimestamp2;
var config float MinDistanceToDropOffZone;
// MILAN CHANGE - 11/29/2026 - Mgamerz
// Distance pickup weighting
var config float PickupDistanceBias;
var config float PickupDistanceBiasPerTier;
var config float PickupSpreadBias;
var transient array<SFXEngagement_Retrieve_DLC.PickupMeshChoice> PickupMeshChoices;
// END MILAN CHANGE

public function bool BeginWave()
{
    local Actor NewActor;
    local int i;
    local int J;
    local int K;
    local int L;
    local int NumObjectivesSelected;
    local array<SFXOperation_ObjectiveSpawnPoint> LocalAvailableSpawnPoints;
    local array<SFXOperation_ObjectiveData> ObjectivesToSpawn;
    local array<SFXOperation_ObjectiveSpawnPoint> ObjectiveSpawnPoints;
    local array<SFXOperation_ObjectiveSpawnPoint> RandomizedSpawnPoints;
    local bool FoundEnoughSpawnsForObjective;
    local Object ObjectTemplate;
    local int AllocateSpawnPointPass;
    local SFXWave_Operation.SFXOperation_ObjectiveSpawnPointData ObjectiveSpawnData;
    local array<SFXOperation_ObjectiveSpawnPoint> DropOffSpawnPoints;
    local bool bTooCloseToDropOff;
    local SFXOperation_ObjectiveSpawnPoint ChosenDropOffPoint;
    local array<SFXOperation_ObjectiveSpawnPoint> PickedPickupPoints;
    local array<string> SpawnMeshStrings;
    local int MeshChoiceIndex;
    
    if (!Super(SFXWave).BeginWave())
    {
        return FALSE;
    }
    WaveStartedTimestamp2 = BioWorldInfo.GameTimeSeconds;
    bScoreDistributed = FALSE;
    if (int(SFXGRI(BioWorldInfo.GRI).Role) == 3)
    {
        LocalAvailableSpawnPoints = AvailableSpawnPoints2;
        for (i = 0; i < LocalAvailableSpawnPoints.Length; i++)
        {
            LocalAvailableSpawnPoints[i].DynamicWeight = LocalAvailableSpawnPoints[i].Weight * (float(101) + float(1000) * FRand());
        }
        RandomizedSpawnPoints = LocalAvailableSpawnPoints;
        RandomizedSpawnPoints.Sort(ObjectiveSpawnSort);
        FoundEnoughSpawnsForObjective = TRUE;
        for (i = 0; i < ObjectiveGroupsToSpawn2.Length; i++)
        {
            for (J = 0; J < ObjectiveGroupsToSpawn2[i].ObjectivesToSpawn.Length; J++)
            {
                ObjectiveGroupsToSpawn2[i].ObjectivesToSpawn[J].IsObjectiveAllocatedForSpawn = FALSE;
            }
        }
        for (i = 0; i < RandomizedSpawnPoints.Length; i++)
        {
            if (RandomizedSpawnPoints[i].SupportedSpawnTags.Find(DropOffZoneSpawnTag) != -1)
            {
                DropOffSpawnPoints.AddItem(RandomizedSpawnPoints[i]);
            }
        }
        for (AllocateSpawnPointPass = 0; AllocateSpawnPointPass < 2; AllocateSpawnPointPass++)
        {
            for (i = 0; i < ObjectiveGroupsToSpawn2.Length; i++)
            {
                NumObjectivesSelected = 0;
                for (J = 0; J < ObjectiveGroupsToSpawn2[i].ObjectivesToSpawn.Length; J++)
                {
                    if (ObjectiveGroupsToSpawn2[i].ObjectivesToSpawn[J].IsObjectiveAllocatedForSpawn)
                    {
                        continue;
                    }
                    // MILAN CHANGE - 11/29/2026 - Mgamerz
                    if (ChosenDropOffPoint != None && Caps(ObjectiveGroupsToSpawn2[i].ObjectivesToSpawn[J].ObjectiveData.ObjectiveType) != Caps(DropOffZoneObjectiveType))
                    {
                        WeightPickupSpawnPoints(ChosenDropOffPoint, PickedPickupPoints, RandomizedSpawnPoints);
                    }
                    // END MILAN CHANGE
                    for (K = 0; K < RandomizedSpawnPoints.Length; K++)
                    {
                        if (Caps(ObjectiveGroupsToSpawn2[i].ObjectivesToSpawn[J].ObjectiveData.ObjectiveType) != Caps(DropOffZoneObjectiveType))
                        {
                            bTooCloseToDropOff = FALSE;
                            for (L = 0; L < DropOffSpawnPoints.Length; L++)
                            {
                                if (VSize(DropOffSpawnPoints[L].location - RandomizedSpawnPoints[K].location) < MinDistanceToDropOffZone)
                                {
                                    bTooCloseToDropOff = TRUE;
                                    break;
                                }
                            }
                            if (bTooCloseToDropOff)
                            {
                                continue;
                            }
                        }
                        // MILAN CHANGE - 11/29/2026 - Mgamerz
                        // Use table mashes for more variance
                        if (CanPickupSpawnAtPoint(ObjectiveGroupsToSpawn2[i].ObjectivesToSpawn[J].ObjectiveData, RandomizedSpawnPoints[K]) && RandomizedSpawnPoints[K].IsObjectiveValidForSpawn(ObjectiveGroupsToSpawn2[i].ObjectivesToSpawn[J].ObjectiveData))
                        {
                            NumObjectivesSelected++;
                            ObjectivesToSpawn.AddItem(ObjectiveGroupsToSpawn2[i].ObjectivesToSpawn[J].ObjectiveData);
                            ObjectiveSpawnPoints.AddItem(RandomizedSpawnPoints[K]);
                            if (Caps(ObjectiveGroupsToSpawn2[i].ObjectivesToSpawn[J].ObjectiveData.ObjectiveType) == Caps(DropOffZoneObjectiveType))
                            {
                                ChosenDropOffPoint = RandomizedSpawnPoints[K];
                            }
                            else
                            {
                                PickedPickupPoints.AddItem(RandomizedSpawnPoints[K]);
                            }
                            MeshChoiceIndex = FindPickupMeshChoice(ObjectiveGroupsToSpawn2[i].ObjectivesToSpawn[J].ObjectiveData, RandomizedSpawnPoints[K].SpawnLocation);
                            if (MeshChoiceIndex != -1)
                            {
                                SpawnMeshStrings.AddItem(PickupMeshChoices[MeshChoiceIndex].UniqueString);
                            }
                            else
                            {
                                SpawnMeshStrings.AddItem(ObjectiveGroupsToSpawn2[i].ObjectivesToSpawn[J].ObjectiveData.ChosenMeshUniqueString);
                            }
                            ObjectiveGroupsToSpawn2[i].ObjectivesToSpawn[J].IsObjectiveAllocatedForSpawn = TRUE;
                            RandomizedSpawnPoints.Remove(K, 1);
                            K--;
                            break;
                        }
                        // END MILAN CHANGE
                    }
                    if (AllocateSpawnPointPass == 0 && NumObjectivesSelected >= ObjectiveGroupsToSpawn2[i].MinimumObjectivesToSpawn || AllocateSpawnPointPass == 1 && NumObjectivesSelected >= ObjectiveGroupsToSpawn2[i].MaximumObjectivesToSpawn)
                    {
                        break;
                    }
                }
                if (AllocateSpawnPointPass == 0 && NumObjectivesSelected < ObjectiveGroupsToSpawn2[i].MinimumObjectivesToSpawn)
                {
                    FoundEnoughSpawnsForObjective = FALSE;
                    goto label_0x7C3;
                }
            }
        }
label_0x7C3:
        if (!FoundEnoughSpawnsForObjective)
        {
            WaveCoordinator.SetTimer(0.100000001, FALSE, 'FinishWave', Self);
            SuccessfullySpawnedObjectives = FALSE;
            return FALSE;
        }
        for (i = 0; i < ObjectivesToSpawn.Length; i++)
        {
            ObjectTemplate = FindObject(ObjectivesToSpawn[i].AssetPath, Class'Object');
            if (Actor(ObjectTemplate) != None)
            {
                NewActor = BioWorldInfo.Spawn(Class<Actor>(ObjectTemplate.@Class), BioWorldInfo, , ObjectiveSpawnPoints[i].location, ObjectiveSpawnPoints[i].Rotation, Actor(ObjectTemplate));
            }
            else if (Class<Object>(ObjectTemplate) != None && ClassIsChildOf(Class<Object>(ObjectTemplate), Class'Actor'))
            {
                NewActor = BioWorldInfo.Spawn(Class<Actor>(ObjectTemplate), BioWorldInfo, , ObjectiveSpawnPoints[i].location, ObjectiveSpawnPoints[i].Rotation, , TRUE);
            }
            if (NewActor != None)
            {
                ObjectiveActors.AddItem(NewActor);
                SFXOperationObjective(NewActor).SetOwningWave(Self);
                // MILAN CHANGE - 11/29/2026 - Mgamerz
                if (ObjectivesToSpawn[i].MeshAssets.Length > 0)
                {
                    ObjectivesToSpawn[i].ChosenMeshUniqueString = SpawnMeshStrings[i];
                }
                // END MILAN CHANGE
                SFXOperationObjective(NewActor).SetObjectiveData(ObjectivesToSpawn[i]);
                ObjectiveSpawnData.ObjectiveActor = NewActor;
                ObjectiveSpawnData.CombatZone = ObjectiveSpawnPoints[i].CombatZone;
                ObjectiveSpawnData.AnnexZoneLocation = ObjectiveSpawnPoints[i].AnnexZoneLocation;
                ObjectiveSpawnPointData.AddItem(ObjectiveSpawnData);
            }
        }
        SuccessfullySpawnedObjectives = TRUE;
    }
    if (bUseObjectiveHud)
    {
        LocalPlayerController.SetScoreHudObjectiveText(srScoreHudObjectiveTitle);
    }
    WaveCoordinator.SetTimer(1.5, FALSE, 'ShowBeginWaveMessage', Self);
    if (int(WaveManager_Operation.Role) == 3)
    {
        if (OperationTimeLimit != float(0))
        {
            WaveManager_Operation.MatchTimer = int(OperationTimeLimit);
        }
        WaveManager_Operation.SetTimer(60.0, FALSE, 'MatchTimerSync', WaveManager_Operation);
        BeginWaveTimeLimit();
    }
    if (MusicEventName != 'None')
    {
        Class'SFXGUIInteraction'.static.GetInstance().PlayGuiSound(MusicEventName);
    }
    LocalPlayerController.SetScoreHudObjectiveProgress(float(DroppedOffPickups.Length) / float(NumDropOffsRequired));
    if (int(WaveCoordinator.Role) == 3)
    {
        ActivateRandomPickup();
    }
    return TRUE;
}
public function PickupDroppedOff(SFXPawn_Player Player, SFXOperationObjective Pickup)
{
    local SFXModule_MarkerObjective Module;
    local Actor ObjectiveActor;
    
    if (Player == None || !IsCarryingPickup(Player) && int(WaveCoordinator.Role) == 3)
    {
        return;
    }
    PlayersCarryingObjects.RemoveItem(Player);
    DroppedOffPickups.AddItem(Pickup);
    UpdateObjectiveStatus();
    SetCustomToken(0, Player.GetHumanReadableName());
    LocalPlayerController.DisplayTextPopup(string(srPickupDroppedOff));
    ClearCustomTokens();
    WaveCoordinator.SetTimer(1.0, FALSE, 'PlayDroppedOffVO', Self);
    if (DroppedOffPickups.Length < NumDropOffsRequired)
    {
        WaveCoordinator.SetTimer(ActivateObjectiveDelay, FALSE, 'ActivateRandomPickup', Self);
    }
    else
    {
        foreach ObjectiveActors(ObjectiveActor, )
        {
            Module = ObjectiveActor.GetModule(Class'SFXModule_MarkerObjective');
            if (Module != None)
            {
                Module.Deactivate();
            }
        }
        DelayedFinishWave();
    }
}
public function PlayerDroppedObject(SFXPawn_Player Player)
{
    if (Player != None)
    {
        PlayersCarryingObjects.RemoveItem(Player);
    }
}
public function PlayerPickedUpObject(SFXPawn_Player Player)
{
    if (Player != None && !IsCarryingPickup(Player))
    {
        PlayersCarryingObjects.AddItem(Player);
    }
}
public function UpdateObjectiveStatus()
{
    LocalPlayerController.SetScoreHudObjectiveProgress(float(DroppedOffPickups.Length) / float(NumDropOffsRequired));
}
public function ActivateRandomPickup()
{
    local Actor oActor;
    local SFXOperationObjective ObjectiveActor;
    
    foreach ObjectiveActors(oActor, )
    {
        ObjectiveActor = SFXOperationObjective(oActor);
        if (ObjectiveActor != None && ObjectiveActor.IsA('SFXObjective_Retrieve_PickupObject_DLC') && DroppedOffPickups.Find(ObjectiveActor) == -1)
        {
            ObjectiveActor.ActivateObjective();
            break;
        }
    }
}
public function DetermineObjectivesToSpawn()
{
    local SFXOperation_ObjectiveData ObjectiveDataIter;
    local SFXWave_Operation.SFXOperation_ObjectiveRequirement ObjectiveRequiredIter;
    local int i;
    local bool FoundValidObjective;
    local SFXWave_Operation.SFXOperation_ObjectiveGroupToSpawn ObjectiveGroupToSpawn;
    local array<SFXOperation_ObjectiveData> CommonObjectiveData;
    local SFXWave.SFXWaveAssetLoadData NewAssetLoadData;
    local int nRandom;
    local array<SFXOperation_ObjectiveSpawnPoint.EObjectiveLocation> ValidLocations;
    local array<SFXOperation_ObjectiveData.SFXOperation_ObjectiveMeshInfo> ValidMeshes;
    
    ObjectiveGroupsToSpawn2.Length = 0;
    CommonObjectiveData.Length = 0;
    // MILAN CHANGE - 11/29/2026 - Mgamerz
    PickupMeshChoices.Length = 0;
    // END MILAN CHANGE
    foreach ObjectivesRequired(ObjectiveRequiredIter, )
    {
        ObjectiveGroupToSpawn.MinimumObjectivesToSpawn = ObjectiveRequiredIter.MinimumObjectivesRequired;
        ObjectiveGroupToSpawn.MaximumObjectivesToSpawn = ObjectiveRequiredIter.MaximumObjectivesAllowed;
        ObjectiveGroupToSpawn.ObjectivesToSpawn.Length = 0;
        while (ObjectiveGroupToSpawn.ObjectivesToSpawn.Length < ObjectiveRequiredIter.MaximumObjectivesAllowed)
        {
            foreach WaveManager_Operation.ObjectiveData(ObjectiveDataIter, )
            {
                if (ObjectiveDataIter.ObjectiveType == ObjectiveRequiredIter.ObjectiveType)
                {
                    ObjectiveGroupToSpawn.ObjectivesToSpawn.Add(1);
                    ObjectiveGroupToSpawn.ObjectivesToSpawn[ObjectiveGroupToSpawn.ObjectivesToSpawn.Length - 1].ObjectiveData = ObjectiveDataIter;
                    if (CommonObjectiveData.Find(ObjectiveDataIter) == -1)
                    {
                        CommonObjectiveData.AddItem(ObjectiveDataIter);
                    }
                    if (ObjectiveGroupToSpawn.ObjectivesToSpawn.Length >= ObjectiveRequiredIter.MaximumObjectivesAllowed)
                    {
                        break;
                    }
                }
            }
            if (ObjectiveGroupToSpawn.ObjectivesToSpawn.Length == 0)
            {
                break;
            }
        }
        ObjectiveGroupsToSpawn2.AddItem(ObjectiveGroupToSpawn);
    }
    AvailableSpawnPoints2 = WaveManager_Operation.ObjectiveSpawnPoints;
    for (i = 0; i < AvailableSpawnPoints2.Length; i++)
    {
        FoundValidObjective = FALSE;
        foreach CommonObjectiveData(ObjectiveDataIter, )
        {
            if (AvailableSpawnPoints2[i].IsObjectiveValidForSpawn(ObjectiveDataIter))
            {
                FoundValidObjective = TRUE;
            }
        }
        if (!FoundValidObjective)
        {
            AvailableSpawnPoints2.Remove(i, 1);
            i--;
        }
    }
    for (i = 0; i < AvailableSpawnPoints2.Length; i++)
    {
        if (ValidLocations.Find(AvailableSpawnPoints2[i].SpawnLocation) == -1)
        {
            ValidLocations.AddItem(AvailableSpawnPoints2[i].SpawnLocation);
        }
    }
    foreach CommonObjectiveData(ObjectiveDataIter, )
    {
        NewAssetLoadData.AssetToLoad = ObjectiveDataIter.AssetPath;
        AssetLoadData.AddItem(NewAssetLoadData);
        ValidMeshes.Length = 0;
        if (int(SFXGRI(BioWorldInfo.GRI).Role) == 3 && ObjectiveDataIter.MeshAssets.Length > 0)
        {
            for (i = 0; i < ObjectiveDataIter.MeshAssets.Length; i++)
            {
                if (ValidLocations.Find(ObjectiveDataIter.MeshAssets[i].SpawnLocation) != -1)
                {
                    ValidMeshes.AddItem(ObjectiveDataIter.MeshAssets[i]);
                }
            }
            if (ValidMeshes.Length == 0)
            {
                continue;
            }
            nRandom = Rand(ValidMeshes.Length);
            ObjectiveDataIter.ChosenMeshUniqueString = ValidMeshes[nRandom].UniqueString;
            NewAssetLoadData.AssetToLoad = ValidMeshes[nRandom].MeshPath;
            AssetLoadData.AddItem(NewAssetLoadData);
            // MILAN CHANGE - 11/29/2026 - Mgamerz
            AddPickupMeshChoices(ObjectiveDataIter, ValidMeshes, nRandom);
            // END MILAN CHANGE
        }
    }
}
public function DistributeObjectiveScore()
{
    local float fCompletionTime;
    local float fBonusRatio;
    local float fBaseReward;
    local float fBonusReward;
    local float fModifiedBaseReward;
    local float fModifiedBonusReward;
    local float fModifiedTotalReward;
    local SFXPlayerController PC;
    local SFXPawn_Player Player;
    local SFXScoreManager ScoreManager;
    local SFXMPEventTicker EventTicker;
    
    if (SFXGRI(BioWorldInfo.GRI) != None)
    {
        ScoreManager = SFXGRI(BioWorldInfo.GRI).GetScoreManager();
        if (ScoreManager == None)
        {
            return;
        }
    }
    if (bScoreDistributed)
    {
        return;
    }
    bScoreDistributed = TRUE;
    fBaseReward = GetCreditsReward();
    fCompletionTime = BioWorldInfo.WorldInfo.GameTimeSeconds - WaveStartedTimestamp2;
    fBonusRatio = (FClamp(fCompletionTime, CreditBonusTime.X, CreditBonusTime.Y) - CreditBonusTime.X) / CreditBonusTime.Y;
    fBonusReward = Lerp(CreditBonusTimePct * fBaseReward, 0.0, fBonusRatio);
    // MILAN CHANGE - 11/29/2026 - Mgamerz
    // Credits scaling - late don't get credits bonus due to complexity
    if (SFXWaveCoordinator_HordeOperation(WaveCoordinator) != None && SFXWaveCoordinator_HordeOperation(WaveCoordinator).DidLocalPlayerJoinDuringCurrentWave())
    {
        fBonusReward = 0.0;
    }
    // END MILAN CHANGE
    foreach BioWorldInfo.AllControllers(Class'SFXPlayerController', PC)
    {
        Player = SFXPawn_Player(PC.Pawn);
        if (Player != None)
        {
            fModifiedBaseReward = ScoreManager.AddCredits(Player, fBaseReward);
            fModifiedBonusReward = ScoreManager.AddCredits(Player, fBonusReward);
            if (Player.IsLocallyControlled())
            {
                ScoreManager.LastCreditsEarned = int(fModifiedBaseReward);
                ScoreManager.LastBonusCreditsEarned = int(fModifiedBonusReward);
                fModifiedTotalReward = fModifiedBaseReward + fModifiedBonusReward;
                // MILAN CHANGE - 11/29/2026 - Mgamerz
                // Credits scaling
                if (SFXPRIMP(PC.PlayerReplicationInfo) != None)
                {
                    SFXPRIMP(PC.PlayerReplicationInfo).AddLocalCredits(fModifiedTotalReward);
                }
                ScoreManager.LastCreditsEarned = int(Class'MilanGameplayAccessibility'.static.ScaleCredits(fModifiedBaseReward));
                ScoreManager.LastBonusCreditsEarned = int(Class'MilanGameplayAccessibility'.static.ScaleCredits(fModifiedBonusReward));
                fModifiedTotalReward = Class'MilanGameplayAccessibility'.static.ScaleCredits(fModifiedTotalReward);
                // END MILAN CHANGE
                SFXPlayerController(Player.Controller).HintSystem.AddNotification_CreditRecovery(int(fModifiedTotalReward));
                Player.SetTimer(2.5, FALSE, 'ShowCreditsEarnedMessage', ScoreManager);
                if (fModifiedBonusReward > float(0))
                {
                    Player.SetTimer(5.0, FALSE, 'ShowBonusCreditsEarnedMessage', ScoreManager);
                }
            }
        }
    }
    EventTicker = SFXGRI(BioWorldInfo.GRI).GetEventTicker();
    if (EventTicker != None)
    {
        ClearCustomTokens();
        SetCustomToken(0, string(int(fModifiedTotalReward)));
        EventTicker.AddTickerEntry(string(srEventTickerString));
        ClearCustomTokens();
    }
}
public function bool IsCarryingPickup(SFXPawn_Player Player)
{
    return PlayersCarryingObjects.Find(Player) != -1;
}
public function PlayDroppedOffVO()
{
    local SFXOperationObjective oObjective;
    local Actor ObjectiveActor;
    
    foreach ObjectiveActors(ObjectiveActor, )
    {
        oObjective = SFXOperationObjective(ObjectiveActor);
        if (oObjective != None && ObjectiveActor.IsA('SFXObjective_Retrieve_DropOffLocation_DLC') && oObjective.SimpleDialogPlayer != None)
        {
            oObjective.SimpleDialogPlayer.PlayVOEventLine('PickupDroppedOff', ObjectReturnedVOLines[Rand(ObjectReturnedVOLines.Length)]);
        }
    }
}
// MILAN CHANGE - 11/29/2026 - Mgamerz
// Weighted pickup point selection
public final function WeightPickupSpawnPoints(SFXOperation_ObjectiveSpawnPoint DropOffPoint, array<SFXOperation_ObjectiveSpawnPoint> PickedPoints, out array<SFXOperation_ObjectiveSpawnPoint> Points)
{
    local SFXWaveCoordinator_HordeOperation Coord;
    local int Tier;
    local float Bias;
    local float RefDistance;
    local float PointWeight;
    local float Spread;
    local int i;
    local int P;
    
    Coord = SFXWaveCoordinator_HordeOperation(WaveCoordinator);
    if (Coord != None)
    {
        Tier = Coord.GetScalingTier(Coord.ScalingPlayers);
    }
    Bias = PickupDistanceBias + PickupDistanceBiasPerTier * float(Tier);
    RefDistance = FMax(MinDistanceToDropOffZone, 1.0);
    for (i = 0; i < Points.Length; i++)
    {
        PointWeight = Points[i].Weight * (FMax(VSize(Points[i].location - DropOffPoint.location), 1.0) / RefDistance) ** Bias;
        if (PickupSpreadBias > 0.0 && PickedPoints.Length > 0)
        {
            Spread = 1.0;
            for (P = 0; P < PickedPoints.Length; P++)
            {
                Spread = FMin(Spread, VSize(Points[i].location - PickedPoints[P].location) / RefDistance);
            }
            PointWeight *= FMax(Spread, 0.00999999978) ** PickupSpreadBias;
        }
        Points[i].DynamicWeight = FRand() ** (1.0 / FMax(PointWeight, 0.00100000005));
    }
    Points.Sort(ObjectiveSpawnSort);
    // LogInternal("[RETRIEVE] Weighted" @ Points.Length @ "pickup points, tier" @ Tier @ "bias" @ Bias, );
}
public final function int FindPickupMeshChoice(SFXOperation_ObjectiveData Data, SFXOperation_ObjectiveSpawnPoint.EObjectiveLocation SpawnLocation)
{
    local int i;
    
    for (i = 0; i < PickupMeshChoices.Length; i++)
    {
        if (PickupMeshChoices[i].Data == Data && int(PickupMeshChoices[i].SpawnLocation) == int(SpawnLocation))
        {
            return i;
        }
    }
    return -1;
}
public final function bool CanPickupSpawnAtPoint(SFXOperation_ObjectiveData Data, SFXOperation_ObjectiveSpawnPoint Point)
{
    local int i;
    
    for (i = 0; i < PickupMeshChoices.Length; i++)
    {
        if (PickupMeshChoices[i].Data == Data)
        {
            return FindPickupMeshChoice(Data, Point.SpawnLocation) != -1;
        }
    }
    return Data.CanSelectedMeshSpawnAtLocation(Point);
}
public final function AddPickupMeshChoices(SFXOperation_ObjectiveData Data, array<SFXOperation_ObjectiveData.SFXOperation_ObjectiveMeshInfo> Meshes, int ChosenIndex)
{
    local SFXEngagement_Retrieve_DLC.PickupMeshChoice MeshChoice;
    local array<SFXOperation_ObjectiveData.SFXOperation_ObjectiveMeshInfo> LocationMeshes;
    local SFXWave.SFXWaveAssetLoadData NewAssetLoadData;
    local int i;
    local int M;
    
    MeshChoice.Data = Data;
    MeshChoice.SpawnLocation = Meshes[ChosenIndex].SpawnLocation;
    MeshChoice.UniqueString = Meshes[ChosenIndex].UniqueString;
    PickupMeshChoices.AddItem(MeshChoice);
    for (i = 0; i < Meshes.Length; i++)
    {
        if (FindPickupMeshChoice(Data, Meshes[i].SpawnLocation) != -1)
        {
            continue;
        }
        LocationMeshes.Length = 0;
        for (M = i; M < Meshes.Length; M++)
        {
            if (int(Meshes[M].SpawnLocation) == int(Meshes[i].SpawnLocation))
            {
                LocationMeshes.AddItem(Meshes[M]);
            }
        }
        M = Rand(LocationMeshes.Length);
        MeshChoice.SpawnLocation = LocationMeshes[M].SpawnLocation;
        MeshChoice.UniqueString = LocationMeshes[M].UniqueString;
        PickupMeshChoices.AddItem(MeshChoice);
        NewAssetLoadData.AssetToLoad = LocationMeshes[M].MeshPath;
        AssetLoadData.AddItem(NewAssetLoadData);
    }
}

//class default properties can be edited in the Properties tab for the class's Default__ object.
defaultproperties
{
}