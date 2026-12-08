public simulated function DistributeScore()
{
    local int idx;
    local SFXScoreManager ScoreManager;
    local SFXMPEventTicker EventTicker;
    local float fDamageScore;
    local float fTotalDamageDone;
    local float fTotalAssistScore;
    local float fEnvironmentDamage;
    local float fTotalDefenses;
    local SFXGRI GRI;
    local string KillSource;
    local SFXSelectionModule SelectionMod;
    local SFXPRI PRI;
    local float fAssistBudget;
    local SFXAccomplishmentManager AccManager;
    local SFXPawn.PlayerChallengeScoreData ChallengeScoreData;

    GRI = SFXGRI(WorldInfo.GRI);
    if (GRI == None || GRI.gameconfig == None || !GRI.gameconfig.ScoreEnabled)
    {
        return;
    }
    if (int(GetTeamNum()) == 0)
    {
        return;
    }
    ScoreManager = GRI.GetScoreManager();
    if (ScoreManager == None)
    {
        return;
    }
    if (bScoreDistributed)
    {
        return;
    }
    bScoreDistributed = TRUE;
    for (idx = 0; idx < ScoreRecords.Length; ++idx)
    {
        if (ScoreRecords[idx].Player != None)
        {
            fTotalAssistScore += ScoreRecords[idx].TotalPowerAssistValue;
            fTotalDamageDone += ScoreRecords[idx].TotalDamage;
        }
    }
    if (fTotalAssistScore < 1.0)
    {
        fAssistBudget = fTotalAssistScore * PowerControlAssistBudget;
    }
    else
    {
        fAssistBudget = PowerControlAssistBudget;
    }
    fTotalDefenses = GetMaxHealth() + GetMaxShields();
    if (fTotalDamageDone < fTotalDefenses)
    {
        fEnvironmentDamage = fTotalDefenses - fTotalDamageDone;
        fTotalDamageDone = fTotalDefenses;
    }
    ChallengeScoreData.AssistBudget = fAssistBudget;
    ChallengeScoreData.DamageScoreBudget = DamageScoreBudget;
    ChallengeScoreData.TotalDamage = fTotalDamageDone;
    ChallengeScoreData.TotalAssist = fTotalAssistScore;
    ChallengeScoreData.EnvironmentalDamage = fEnvironmentDamage;
    for (idx = 0; idx < ScoreRecords.Length; ++idx)
    {
        if (ScoreRecords[idx].Player == None)
        {
            continue;
        }
        fDamageScore = 0.0;
        if (ScoreRecords[idx].Player == ReplicatedDeathInfo.KillerPawn)
        {
            fDamageScore += KillBonusScore;
            ScoreRecords[idx].TotalDamage += fEnvironmentDamage;
            fEnvironmentDamage = 0.0;
        }
        fDamageScore += FClamp(ScoreRecords[idx].TotalDamage / fTotalDamageDone, 0.0, 1.0) * DamageScoreBudget;
        if (ScoreRecords[idx].TotalPowerAssistValue > float(0))
        {
            fDamageScore += fAssistBudget * (ScoreRecords[idx].TotalPowerAssistValue / fTotalAssistScore);
        }
        if (fDamageScore > float(0))
        {
            fDamageScore = ScoreManager.AddScore(ScoreRecords[idx].Player, fDamageScore, 0);
        }
        if (fDamageScore > float(0))
        {
            if (ScoreRecords[idx].Player == ReplicatedDeathInfo.KillerPawn)
            {
                ScoreManager.DisplayScoreTag(ScoreRecords[idx].Player, fDamageScore, 0);
                continue;
            }
            if (ScoreRecords[idx].Player.IsLocallyControlled())
            {
                AccManager = SFXEngine(Class'Engine'.static.GetEngine()).AccomplishmentManager;
                if (AccManager != None)
                {
                    AccManager.UpdateMiscChallenges(8, BioPlayerController(ScoreRecords[idx].Player.Controller));
                }
            }
            ScoreManager.DisplayScoreTag(ScoreRecords[idx].Player, fDamageScore, 1);
            ScoreManager.IncrementMedalStanding(ScoreRecords[idx].Player, 14);
        }
    }
    EventTicker = GRI.GetEventTicker();
    if (EventTicker != None)
    {
        if (ReplicatedDeathInfo.KillerPawn != None && ReplicatedDeathInfo.LastDamageSource != 0)
        {
            PRI = SFXPRI(ReplicatedDeathInfo.KillerPawn.PlayerReplicationInfo);
            if (PRI != None)
            {
                SetCustomToken(0, "");
                KillSource = Class'SFXGame'.static.GetSimpleString(ReplicatedDeathInfo.LastDamageSource, TRUE);
                // MILAN CHANGE - Mgamerz - 12/07/2026
                // Trim the right side of the killing weapon
                while (Right(KillSource, 1) == " ")
                {
                    KillSource = Left(KillSource, Len(KillSource) - 1);
                }
                // END MILAN CHANGE
                ClearCustomTokens();
                SetCustomToken(0, PRI.PlayerName);
                SetCustomToken(1, KillSource);
                SelectionMod = GetModule(Class'SFXSelectionModule');
                if (SelectionMod != None)
                {
                    SetCustomToken(2, string(SelectionMod.m_srGameName));
                }
                EventTicker.AddTickerEntry(Class'SFXGame'.static.GetSimpleString(srScoreTickerEntry, TRUE));
                ClearCustomTokens();
                if (PRI.IsLocalPlayerPRI())
                {
                    AccManager = SFXEngine(Class'Engine'.static.GetEngine()).AccomplishmentManager;
                    if (AccManager != None)
                    {
                        AccManager.UpdateKillChallenges(@Class, Class<SFXDamageType>(ReplicatedDeathInfo.DamageType), ReplicatedDeathInfo.LastDamageSource, ReplicatedDeathInfo.bHeadShot, ReplicatedDeathInfo.bHeadGib, BioPlayerController(PRI.Owner));
                    }
                }
            }
        }
    }
    if (Role == ENetRole.ROLE_Authority)
    {
        for (idx = 0; idx < ChallengeScores.Length; idx++)
        {
            if (ChallengeScores[idx].Player == ReplicatedDeathInfo.KillerPawn)
            {
                ChallengeScoreData.LastDamageSource = ReplicatedDeathInfo.LastDamageSource;
            }
            else
            {
                ChallengeScoreData.LastDamageSource = $0;
            }
            SFXPlayerController(ChallengeScores[idx].Player.Controller).ClientUpdateKillChallenges(@Class, ChallengeScoreData, ChallengeScores[idx].ScoreEvents);
        }
    }
}
