// NEW to MILAN - 11/30/2026 - Mgamerz
// Patch notes GUI controller
Class SFXGUI_MilanPatchNotes extends SFXGUIMovie;

// Notice fetch for when you open this from main menu and not seeing it in MP menu
const NOTICE_POLL_INTERVAL = 2.0;
const NOTICE_POLL_TIMEOUT = 30.0;

var transient bool m_bFromLobby;
var transient bool m_bScreenReady;
var transient bool m_bShowingNotice;
var transient string m_sServerNotice;
var transient float m_fNoticePollTime;
var transient float m_fNoticePollElapsed;
var int nNotesVersion;
var stringref srNotesTitle;
var stringref srNotesBody;
var string sNotesURL;
var stringref srReadFullNotes;
var stringref srViewMOTD;
var stringref srViewPatchNotes;
var stringref srMOTDTitle;
var stringref srClose;
// REFERENCE TO PREVENT GC - DO NOT REMOVE!
var GFxMovieInfo PatchNotesMovie;
var Texture2D PatchNotesImage;

// Shows patch notes if they haven't been seen
// Does not show to new players
public static function bool ShowIfUnseen(PlayerController PC)
{
    local SFXSaveManagerMP MPSaveManager;
    local SFXGUI_MilanPatchNotes Movie;

    MPSaveManager = Class'SFXEngine'.static.GetSFXEngine().MPSaveManager;
    if (MPSaveManager == None || default.nNotesVersion <= MPSaveManager.GetPlayerVariable('LastPatchNotesSeen'))
    {
        return FALSE;
    }
    MPSaveManager.SetPlayerVariable('LastPatchNotesSeen', default.nNotesVersion);
    if (MPSaveManager.GetPlayerVariable('LastPromoIDShown') == 0)
    {
        return FALSE;
    }
    MPSaveManager.SaveRecords();
    Movie = SFXGUI_MilanPatchNotes(Class'SFXGUIInteraction'.static.GetInstance().CastOpenMovie(Class'SFXGUI_MilanPatchNotes', PC, 'MilanPatchNotes', FALSE));
    if (Movie == None)
    {
        return FALSE;
    }
    Movie.m_bFromLobby = TRUE;
    Movie.Start();
    return TRUE;
}
public event function OnStart()
{
    Super.OnStart();
    if (m_bFromLobby)
    {
        SetRequiresUIWorld(TRUE);
        SetGameMode(TRUE, 9);
    }
    else
    {
        GetSFXUIController().HideMainMenu();
    }
    SetMouseVisible(!IsUsingGamepad());
    Class'MilanPatchNotesBridge'.static.RequestServerNotice();
}
public event function OnClose()
{
    Super.OnClose();
    Class'MilanPatchNotesBridge'.static.ReleaseServerNotice();
    if (m_bFromLobby)
    {
        SetGameMode(FALSE, 9);
    }
    else
    {
        GetSFXUIController().ShowMainMenu(GetPC());
    }
}
public event function HandleButtonRefresh(bool usingGamepad)
{
    Super.HandleButtonRefresh(usingGamepad);
    SetMouseVisible(!usingGamepad);
    AS_RefreshButtonHelp(usingGamepad);
}
public event function bool HandleInputEvent(BioGuiEvents Event, optional float fValue = 1.0)
{
    switch (Event)
    {
        case BioGuiEvents.BIOGUI_EVENT_BUTTON_B_RELEASE:
            CloseNotes();
            return TRUE;
        case BioGuiEvents.BIOGUI_EVENT_AXIS_RSTICK_Y:
            AS_ScrollBody(fValue);
            return TRUE;
        default:
            break;
    }
    return Super.HandleInputEvent(Event, fValue);
}
// Checks for server notice coming in
public event function Update(float fDeltaT)
{
    local string sNotice;

    Super.Update(fDeltaT);
    if (!m_bScreenReady || m_sServerNotice != "" || m_fNoticePollElapsed >= NOTICE_POLL_TIMEOUT)
    {
        return;
    }
    m_fNoticePollElapsed += fDeltaT;
    m_fNoticePollTime += fDeltaT;
    if (m_fNoticePollTime < NOTICE_POLL_INTERVAL)
    {
        return;
    }
    m_fNoticePollTime = 0.0;
    sNotice = Class'MilanPatchNotesBridge'.static.GetServerNotice();
    if (sNotice != "")
    {
        m_sServerNotice = sNotice;
        RefreshContent();
    }
}
// MOVIE DELEGATES
public function OnScreenReady()
{
    m_bScreenReady = TRUE;
    m_sServerNotice = Class'MilanPatchNotesBridge'.static.GetServerNotice();
    if (PatchNotesImage != None)
    {
        SetExternalTexture("PromoTexture", PatchNotesImage);
        AS_SetImageVisible(TRUE);
    }
    RefreshContent();
}
public function CloseNotes()
{
    Close();
}
public function OnFullNotes()
{
    if (sNotesURL == "" || !Class'MilanPatchNotesBridge'.static.OpenNotesURL(sNotesURL))
    {
        PlayGuiError();
    }
}
public function OnToggleMOTD()
{
    if (m_sServerNotice == "")
    {
        return;
    }
    m_bShowingNotice = !m_bShowingNotice;
    if (m_bShowingNotice)
    {
        Class'MilanPatchNotesBridge'.static.MarkServerNoticeRead();
    }
    RefreshContent();
}
// HELPERS
private final function RefreshContent()
{
    if (m_bShowingNotice)
    {
        AS_SetContent(GetUIString(srMOTDTitle), NoticeToHtml(m_sServerNotice));
        AS_SetLabels(GetUIString(srReadFullNotes), GetUIString(srViewPatchNotes), GetUIString(srClose));
    }
    else
    {
        AS_SetContent(GetUIString(srNotesTitle), GetUIString(srNotesBody));
        AS_SetLabels(GetUIString(srReadFullNotes), GetUIString(srViewMOTD), GetUIString(srClose));
    }
    AS_SetButtonsVisible(sNotesURL != "", m_sServerNotice != "");
}
private static final function string NoticeToHtml(string sText)
{
    return Repl(sText, Chr(10), "<br>");
}
public final function AS_SetLabels(string sFullNotes, string sMOTD, string sClose)
{
    ActionScriptVoid("screen.SetLabels");
}
public final function AS_SetContent(string sTitle, string sBody)
{
    ActionScriptVoid("screen.SetContent");
}
public final function AS_SetButtonsVisible(bool bFullNotes, bool bMOTD)
{
    ActionScriptVoid("screen.SetButtonsVisible");
}
public final function AS_SetImageVisible(bool bVisible)
{
    ActionScriptVoid("screen.SetImageVisible");
}
public final function AS_RefreshButtonHelp(bool usingGamepad)
{
    ActionScriptVoid("screen.RefreshButtonHelp");
}
public final function AS_ScrollBody(float fValue)
{
    ActionScriptVoid("screen.ScrollBody");
}

//class default properties can be edited in the Properties tab for the class's Default__ object.
defaultproperties
{
    srReadFullNotes = $49876019
    srViewMOTD = $49876020
    srViewPatchNotes = $49876021
    srMOTDTitle = $49876022
    srClose = $49876023
    PatchNotesMovie = GFxMovieInfo'GUI_SF_MilanPatchNotes.MPPromotion'
    PatchNotesImage = Texture2D'GUI_SF_MilanPatchNotes.PromoTexture'
    m_bFocusOnStart = TRUE
    m_bApplyRightThumbstickDeadzone = TRUE
}
