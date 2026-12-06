// MILAN CHANGE - 12/04/2026 - Mgamerz
// Stay on the splash while the MilanHost version error is up
public event function AdvanceScreen()
{
    local BioPlayerController PC;
    local OnlineSubsystem OnlineSub;
    local SFXOnlineComponentUnrealPlayer PlayerInt;
    local SFXEngine Engine;
    local SFXOnlineComponentOrigin oOrigin;
    local BioSFHandler_MessageBox messageBox;
    local BioDefine.BioMessageBoxOptionalParams messageParams;
    local bool bAllowAdvance;
    local bool bIsConsole;

    // MILAN CHANGE - 12/04/2026 - Mgamerz
    if (!Class'MilanHostVersion'.static.IsSupported())
    {
        return;
    }
    // END MILAN CHANGE
    bIsConsole = Class'WorldInfo'.static.IsConsoleBuild();
    bAllowAdvance = TRUE;
    if (!bIsConsole)
    {
        oOrigin = Class'SFXOnlineSubsystem'.static.GetOnlineSubsystem().GetComponentOrigin();
        if (oOrigin != None)
        {
            if (bWaitingForOrigin)
            {
                return;
            }
            if (!oOrigin.mIsOriginDisabled)
            {
                if (oOrigin.CheckSignedIn() && oOrigin.CheckEntitlementCache() && !oOrigin.mIsPendingConnection)
                {
                    oOrigin.SetPresenceState(2);
                }
                else
                {
                    bAllowAdvance = FALSE;
                }
            }
        }
    }
    if (bAllowAdvance)
    {
        PC = BioPlayerController(GetPC());
        OnlineSub = Class'GameEngine'.static.GetOnlineSubsystem();
        if (PC != None && PC.Player != None && OnlineSub != None)
        {
            PlayerInt = SFXOnlineComponentUnrealPlayer(OnlineSub.PlayerInterface);
            Engine = SFXEngine(PC.Player.Outer);
            if (PlayerInt != None)
            {
                if (!bIsConsole)
                {
                    PlayerInt.ClearProfileCaches();
                    PC.RegisterPlayerDataStores();
                }
                if (Engine != None)
                {
                    PlayerInt.GetOfflinePlayerId(byte(LocalPlayer(PC.Player).ControllerId), Engine.m_oInitialPlayerID);
                }
            }
        }
        bPressedStart = TRUE;
        SetMovieFocus(FALSE);
        GetPC().CauseEvent('startpressed');
        TransitionOut();
        PlayGuiSound('SplashStart');
    }
    else
    {
        messageBox = Class'SFXGUIInteraction'.static.GetInstance().CreateMessageBox(GetPC());
        messageParams.srAText = Class'SFXGUI_MainMenu_RTT'.default.srOK;
        messageParams.srBText = srNotificationOptionQuitGame;
        messageBox.SetInputDelegate(OnHandleOriginErrorUserResponse);
        messageBox.DisplayMessageBox(srNotificationAdvanceOrigin, messageParams);
    }
}
