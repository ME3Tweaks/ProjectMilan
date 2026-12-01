// MILAN CHANGE - 11/29/2026 - Mgamerz
// Client side credit payout + scaling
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
    fCompletionTime = BioWorldInfo.WorldInfo.GameTimeSeconds - WaveStartedTimestamp;
    fBonusRatio = (FClamp(fCompletionTime, CreditBonusTime.X, CreditBonusTime.Y) - CreditBonusTime.X) / CreditBonusTime.Y;
    fBonusReward = Lerp(CreditBonusTimePct * fBaseReward, 0.0, fBonusRatio);
    // MILAN CHANGE - 11/29/2026 - Mgamerz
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
