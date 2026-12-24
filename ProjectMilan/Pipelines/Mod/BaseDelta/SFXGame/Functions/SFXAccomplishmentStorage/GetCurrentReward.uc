// MILAN CHANGE - 11/28/2026 - Mgamerz
// Reduce error message spam
public final function GetCurrentReward(out int nRewardID, out int nRewardLevel)
{
    nRewardID = 0;
    nRewardLevel = 0;
    if (CachedOnlinePlayerStorage != None)
    {
        if (!CachedOnlinePlayerStorage.GetProfileSettingValueInt(92, nRewardID))
        {
            nRewardID = 0;
        }
        if (nRewardID != 0 && nRewardID < RewardLevelValues.Length)
        {
            nRewardLevel = RewardLevelValues[nRewardID];
        }
    }
}
