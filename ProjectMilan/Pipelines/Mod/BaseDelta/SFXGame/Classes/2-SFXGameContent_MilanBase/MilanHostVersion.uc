// NEW to Milan - 11/30/2026 - Mgamerz
// MilanHost version check
// MilanHost intercepts GetVersion and returns its ASI_VERSION
Class MilanHostVersion extends Object;

// Oldest MilanHost this build works with
const MILANHOST_MIN_VERSION = 23;

// 0 when MilanHost is missing or predates this bridge
public static function int GetVersion()
{
    return 0;
}
public static function bool IsSupported()
{
    return GetVersion() >= MILANHOST_MIN_VERSION;
}
// Message for the version error box
public static function string GetErrorMessage()
{
    local int Installed;
    local string Message;

    Installed = GetVersion();
    if (Installed <= 0)
    {
        // Not installed. Basegame TLK, as the DLC doesn't mount without MilanHost
        Message = Class'SFXGame'.static.GetSimpleString($49876024);
    }
    else
    {
        // Out of date
        Message = Class'SFXGame'.static.GetSimpleString($49876025);
        Message = Repl(Message, "{1}", string(Installed));
    }
    return Repl(Message, "{0}", string(MILANHOST_MIN_VERSION));
}
// Shows the error box over a black screen. Caller sets the input delegate that closes the game
public static function BioSFHandler_MessageBox ShowError(PlayerController PC)
{
    local SFXGUIInteraction oGuiMgr;
    local BioSFHandler_MessageBox oMsgBox;
    local BioMessageBoxOptionalParams stParams;

    oGuiMgr = Class'SFXGUIInteraction'.static.GetInstance();
    oMsgBox = oGuiMgr.CreateMessageBox(PC);
    stParams.srAText = Class'SFXGUI_MainMenu_RTT'.default.srOK;
    stParams.bModal = TRUE;
    oMsgBox.DisplayMessageBoxEx(GetErrorMessage(), stParams);
    oGuiMgr.ShowBlackScreen(PC, TRUE);
    return oMsgBox;
}

//class default properties can be edited in the Properties tab for the class's Default__ object.
defaultproperties
{
}
