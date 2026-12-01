// MILAN CHANGE - 11/30/2026 - Mgamerz
// Native bridge for MilanHost to make calls related to patch notes / MOTD
class MilanPatchNotesBridge extends Object;

// MOTD methods
public static function RequestServerNotice()
{
}
public static function string GetServerNotice()
{
    return "";
}
public static function MarkServerNoticeRead()
{
}
public static function ReleaseServerNotice()
{
}
// Returns true if URL forwarded to system
public static function bool OpenNotesURL(string sURL)
{
    return FALSE;
}

//class default properties can be edited in the Properties tab for the class's Default__ object.
defaultproperties
{
}
