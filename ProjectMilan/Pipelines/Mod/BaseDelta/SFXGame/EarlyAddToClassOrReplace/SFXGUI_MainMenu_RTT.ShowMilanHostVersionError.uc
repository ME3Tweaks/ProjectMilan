// MILAN CHANGE - 11/30/2026 - Mgamerz
// Show error message when MilanHost has the wrong version installed
public final function ShowMilanHostVersionError(string sMessage)
{
    local SFXGUIInteraction oGuiMgr;
    local BioSFHandler_MessageBox oMsgBox;
    local BioMessageBoxOptionalParams stParams;

    oGuiMgr = GetSFXUIController();
    oMsgBox = oGuiMgr.CreateMessageBox(GetPC());
    oMsgBox.SetInputDelegate(OnMilanHostVersionErrorClosed);
    stParams.srAText = srOK;
    stParams.bModal = TRUE;
    oMsgBox.DisplayMessageBoxEx(sMessage, stParams);
    oGuiMgr.ShowBlackScreen(GetPC(), TRUE);
}
