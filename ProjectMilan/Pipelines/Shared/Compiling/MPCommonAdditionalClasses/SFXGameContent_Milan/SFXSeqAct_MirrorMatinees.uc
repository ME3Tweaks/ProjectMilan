// NEW to Milan - 11/28/2026 - Mgamerz
// Generic kismet action that spawns a MilanMatineeMirror on the host
// so clients play the listed matinees from replicated state
Class SFXSeqAct_MirrorMatinees extends SequenceAction;

// Set by the level pipeline. One channel per set of matinees that drive the same actors
var array<MilanMatineeMirror.MirrorChannelConfig> Channels;
var transient MilanMatineeMirror Mirror;

public event function Activated()
{
    local WorldInfo WI;
    
    WI = GetWorldInfo();
    if (WI != None && WI.NetMode != ENetMode.NM_Client && Mirror == None)
    {
        Mirror = WI.Spawn(Class'MilanMatineeMirror');
        if (Mirror != None)
        {
            Mirror.Channels = Channels;
        }
    }
    ActivateOutputLink(0);
}

//class default properties can be edited in the Properties tab for the class's Default__ object.
defaultproperties
{
    bCallHandler = FALSE
    bAutoActivateOutputLinks = FALSE
    OutputLinks = ({LinkDesc = "Out"})
    VariableLinks = ()
}
