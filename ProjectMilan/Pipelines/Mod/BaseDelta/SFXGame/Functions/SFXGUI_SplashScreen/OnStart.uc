// MILAN CHANGE - 12/04/2026 - Mgamerz
// Close the game if MilanHost is missing or too old
public event function OnStart()
{
    local BioDefine.BioMessageBoxOptionalParams messageParams;
    local BioPlayerController PC;
    local SFXOnlineComponentOrigin oOrigin;
    local SFXEngine Engine;
    local BioSFHandler_MessageBox oVersionBox;

    Super(SFXGUIMovie).OnStart();
    SetGameMode(TRUE, 9);
    oWorldInfo.WaitForStartKey = 'XboxTypeS_Start';
    PlayGuiMusic('MainMenu');
    SetMovieFocus(FALSE);
    PC = BioPlayerController(GetPC());
    PC.SetRichPresence();
    Engine = SFXEngine(PC.Player.Outer);
    Engine.bMPTransitionToEntryMenu = FALSE;
    InitSplashScreen(int(srStartText), int(srLegalText));
    // MILAN CHANGE - 12/04/2026 - Mgamerz
    if (!Class'MilanHostVersion'.static.IsSupported())
    {
        oVersionBox = Class'MilanHostVersion'.static.ShowError(GetPC());
        oVersionBox.SetInputDelegate(OnMilanHostVersionErrorClosed);
        return;
    }
    // END MILAN CHANGE
    if (Class'WorldInfo'.static.IsConsoleBuild() == FALSE)
    {
        oOrigin = Class'SFXOnlineSubsystem'.static.GetOnlineSubsystem().GetComponentOrigin();
        if (oOrigin != None)
        {
            if (!oOrigin.mIsOriginDisabled && !oOrigin.mServiceStarted)
            {
                oOrigin.OnOriginClosed();
            }
            else if (!oOrigin.mIsOriginDisabled && oOrigin.mOldClient)
            {
                messageParams.srAText = Class'SFXGUI_MainMenu_RTT'.default.srOK;
                connectingMessageBox = Class'SFXGUIInteraction'.static.GetInstance().CreateMessageBox(GetPC());
                connectingMessageBox.DisplayMessageBoxEx("[DEV WARNING] The version of the Origin client you are using is not supported as it is too old and it may break things. Please upgrade to a supported client version. If you need any help please email joe@bioware.com", messageParams);
            }
            else if (!oOrigin.mIsOriginDisabled)
            {
                connectingMessageBox = Class'SFXGUIInteraction'.static.GetInstance().CreateMessageBox(GetPC());
                connectingMessageBox.DisplayMessageBox(srConnectingToOrigin, messageParams);
                bWaitingForOrigin = TRUE;
            }
        }
    }
}
