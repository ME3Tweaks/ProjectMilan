// MILAN CHANGE - 12/04/2026 - Mgamerz
// Dumps active client effects to debug log
public exec function DumpClientEffects(optional bool bIncludeInactive)
{
    local RvrClientEffectManager Manager;
    local RvrClientEffectActor EffectActor;
    local RvrClientEffectComponent Comp;
    local Actor Target;
    local BioPawn TargetPawn;
    local SFXGRI GRI;
    local array<string> TemplateNames;
    local array<int> TemplateCounts;
    local string TemplateName;
    local string TargetDesc;
    local int Listed;
    local int Active;
    local int NoTarget;
    local int DeadTarget;
    local int idx;
    
    Manager = Class'RvrClientEffectManager'.static.GetClientEffectManager();
    GRI = SFXGRI(Outer.WorldInfo.GRI);
    LogInternal("ClientEffects: starting dump---------------", );
    foreach Outer.WorldInfo.AllActors(Class'RvrClientEffectActor', EffectActor)
    {
        Comp = EffectActor.m_pCEffectComponent;
        if (Comp == None)
        {
            continue;
        }
        if (!Comp.m_bActive && !bIncludeInactive)
        {
            continue;
        }
        Listed++;
        if (Comp.m_bActive)
        {
            Active++;
        }
        TemplateName = PathName(Comp.m_pClientEffect);
        Target = Comp.m_oTarget.Instigator;
        TargetPawn = BioPawn(Target);
        if (Target == None || Target.bDeleteMe)
        {
            TargetDesc = "None";
            NoTarget++;
        }
        else if (TargetPawn != None && TargetPawn.IsDead())
        {
            TargetDesc = Target.Name $ "(dead)";
            DeadTarget++;
        }
        else
        {
            TargetDesc = string(Target.Name);
        }
        LogInternal("ClientEffects:" @ TemplateName @ "target=" $ TargetDesc @ "time=" $ Comp.m_fTime @ "active=" $ Comp.m_bActive @ "stopRequested=" $ Comp.m_bStopRequested @ "hidden=" $ Comp.m_bHidden @ "stoppable=" $ (Manager != None && Manager.m_aLocalStoppableEffects.Find(RvrClientEffectSpawnable(EffectActor)) != -1) @ "actor=" $ EffectActor.Name @ "loc=" $ EffectActor.Location, );
        idx = TemplateNames.Find(TemplateName);
        if (idx == -1)
        {
            TemplateNames.AddItem(TemplateName);
            TemplateCounts.AddItem(1);
        }
        else
        {
            TemplateCounts[idx]++;
        }
    }
    LogInternal("ClientEffects: by template", );
    for (idx = 0; idx < TemplateNames.Length; idx++)
    {
        LogInternal("ClientEffects:" @ TemplateCounts[idx] $ "x" @ TemplateNames[idx], );
    }
    if (GRI != None && GRI.m_pClientEffectPool != None)
    {
        LogInternal("ClientEffects: pool" @ GRI.m_pClientEffectPool.m_nTotalEffectCount @ "/" @ GRI.m_pClientEffectPool.m_nMaxTotalEffects, );
    }
    LogInternal("ClientEffects: dump end -" @ Listed @ "listed," @ Active @ "active," @ NoTarget @ "no target," @ DeadTarget @ "dead target", );
    Outer.ClientMessage("Client effects:" @ Active @ "active," @ NoTarget @ "no target," @ DeadTarget @ "dead target");
}