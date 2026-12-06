// MILAN CHANGE - 12/03/2026 - Mgamerz
// Client effect pool profiler
public function DrawClientEffectPool()
{ 
    local SFXGRI GRI;
    local RvrClientEffectPool Pool;
    local BioPawn P;
    local SFXModule_GameEffectManager GEM;
    local SFXGameEffect Effect;
    local int LivePawns;
    local int DeadPawns;
    local int FreezeEffects;
    local int TimedEffects;
    
    GRI = SFXGRI(Outer.WorldInfo.GRI);
    if (GRI != None)
    {
        Pool = GRI.m_pClientEffectPool;
    }
    if (Pool == None)
    {
        DrawProfileHeaderText("No client effect pool on the GRI.");
        return;
    }
    foreach Outer.WorldInfo.AllPawns(Class'BioPawn', P)
    {
        if (P.IsDead())
        {
            DeadPawns++;
        }
        else
        {
            LivePawns++;
        }
        GEM = P.GetModule(Class'SFXModule_GameEffectManager');
        if (GEM != None)
        {
            foreach GEM.GameEffects(Effect, )
            {
                if (Effect == None || Effect.DurationType != EDurationType.DurationType_Temporary)
                {
                    continue;
                }
                TimedEffects++;
                if (Effect.Class.Name == 'SFXGameEffect_CryoFreeze' || Effect.Class.Name == 'SFXGameEffect_DelayedCryoFreeze')
                {
                    FreezeEffects++;
                }
            }
        }
    }

    DrawProfileHeaderText("Active Client Effects: ");
    DrawProfileText(Pool.m_nTotalEffectCount @ "/" @ Pool.m_nMaxTotalEffects, Pool.m_nMaxTotalEffects > 0 && Pool.m_nTotalEffectCount >= Pool.m_nMaxTotalEffects);
    if (Pool.m_nMaxTotalEffects > 0 && Pool.m_nTotalEffectCount >= Pool.m_nMaxTotalEffects)
    {
        DrawProfileText("At cap: new client effects are being dropped", TRUE);
    }
    DrawProfileText(" ");
    DrawProfileHeaderText("Pawns (live / dead): ");
    DrawProfileText(LivePawns @ "/" @ DeadPawns);
    DrawProfileHeaderText("Timed Game Effects On Pawns: ");
    DrawProfileText(TimedEffects);
    DrawProfileHeaderText("Freeze Game Effects On Pawns: ");
    DrawProfileText(FreezeEffects);
    DrawProfileText(" ");
    DrawProfileText("Between waves the active count should fall back to an amibient baseline");
    DrawProfileText("If baseline climbs between waves, a leak may be occurring");
}
// END MILAN CHANGE
