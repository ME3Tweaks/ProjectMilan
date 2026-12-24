class screens.MPMatchResults.PlayerBar extends com.SFXMovieClip
{
    var Checkbox;
    var PlayerBarHitArea;
    var PlayerClassData;
    var PlayerClassIcon;
    var PlayerDataIdx;
    var PlayerMedals;
    var PlayerName;
    var XPBar;
    var gotoAndPlay;
    var gotoAndStop;
    static var MouseOverFrame = "mouseOn";
    static var MouseOutFrame = "mouseOff";
    static var FullSelectFrame = "fullSelect";
    static var NormalFrame = "normal";
    static var NameTextExtractedFrame = "extracted";
    static var NameTextDeadFrame = "dead";
    static var PLAYERNAME_CLASSDATA_SPACING = 5;
    var m_bHovered = false;
    // MILAN CHANGE - 12/18/2026 - Mgamerz
    static var HOVER_PLATE_DEPTH = -16379;
    var LocalPlate;
    var m_bLocalPlayer = false;
    var getInstanceAtDepth;
    // END MILAN CHANGE
    function PlayerBar()
    {
        super();
    }
    function onLoad()
    {
        this.PlayerBarHitArea._alpha = 0;
        this.PlayerBarHitArea.onRollOver = this.MakeDelegate(this.OnHitAreaRollOver);
        this.PlayerBarHitArea.onRollOut = this.MakeDelegate(this.OnHitAreaRollOut);
        this.PlayerMedals.addEventListener("MedalRollOver",this.MakeDelegate(this.OnMedalBarRollOver));
        this.PlayerMedals.addEventListener("MedalRollOut",this.MakeDelegate(this.OnMedalBarRollOut));
        this.gotoAndStop(screens.MPMatchResults.PlayerBar.NormalFrame);
        this.RefreshLocalPlate();
    }
    function SetPlayerData(Idx, Name, ClassData, IconRef, Medals, TotalXP, Percentage, bExtracted)
    {
        this.PlayerDataIdx = Idx;
        this.PlayerName.Name.Text.autoSize = "left";
        this.PlayerName.Name.Text.text = Name;
        this.PlayerName.gotoAndStop(!bExtracted ? screens.MPMatchResults.PlayerBar.NameTextDeadFrame : screens.MPMatchResults.PlayerBar.NameTextExtractedFrame);
        this.PlayerClassData.Text.autoSize = "left";
        this.PlayerClassData.Text.text = ClassData;
        this.PlayerClassData._x = this.PlayerName._x + this.PlayerName._width + screens.MPMatchResults.PlayerBar.PLAYERNAME_CLASSDATA_SPACING;
        this.Checkbox._visible = bExtracted;
        this.Checkbox._x = this.PlayerClassData._x + this.PlayerClassData._width + screens.MPMatchResults.PlayerBar.PLAYERNAME_CLASSDATA_SPACING;
        this.PlayerClassIcon.ResourceString = IconRef;
        this.PlayerMedals.SetMedalData(Medals);
        this.XPBar.SetXPBarData(TotalXP,Percentage);
    }
    function StartXPBarAnimation()
    {
        this.XPBar.StartAnimation();
    }
    function SetPlayerClassData(ClassData)
    {
        this.PlayerClassData.Text.text = ClassData;
        this.Checkbox._x = this.PlayerClassData._x + this.PlayerClassData._width + screens.MPMatchResults.PlayerBar.PLAYERNAME_CLASSDATA_SPACING;
    }
    function SetHovered(bHovered)
    {
        this.m_bHovered = bHovered;
        if(bHovered)
        {
            this.gotoAndPlay(screens.MPMatchResults.PlayerBar.MouseOverFrame);
            this.RefreshLocalPlate();
            this.dispatchEvent({type:"hoverOver",data:this});
        }
        else
        {
            this.gotoAndPlay(screens.MPMatchResults.PlayerBar.MouseOutFrame);
            this.RefreshLocalPlate();
            this.dispatchEvent({type:"hoverOut",data:this});
        }
    }
    function GetHovered()
    {
        return this.m_bHovered;
    }
    function MoveHoveredMedalRight()
    {
        this.PlayerMedals.MoveHoverRight();
    }
    function MoveHoveredMedalLeft()
    {
        this.PlayerMedals.MoveHoverLeft();
    }
    function GetHoveredMedalIndex()
    {
        return this.PlayerMedals.GetHoveredMedalIndex();
    }
    function SetHoveredMedalIndex(nIndex)
    {
        this.PlayerMedals.SetHoveredMedalIndex(nIndex);
    }
    function ClearHoveredMedal()
    {
        this.PlayerMedals.ClearHoveredMedal();
    }
    function OnHitAreaRollOver()
    {
        // MILAN CHANGE - 12/18/2026 - Mgamerz
        if(_root.screen.IsMouseHoverBlocked())
        {
            return undefined;
        }
        // END MILAN CHANGE
        if(!this.m_bHovered)
        {
            this.SetHovered(true);
            this.m_bHovered = true;
            _global.SFX.PlayGUISound("MPMatchResultsBarSelect");
        }
    }
    function OnHitAreaRollOut()
    {
        // MILAN CHANGE - 12/18/2026 - Mgamerz
        if(_root.screen.IsMouseHoverBlocked())
        {
            return undefined;
        }
        // END MILAN CHANGE
        this.Unhover();
    }
    // MILAN CHANGE - 12/18/2026 - Mgamerz
    function SetLocalPlayer(bLocal)
    {
        this.m_bLocalPlayer = bLocal == true;
        this.RefreshLocalPlate();
    }
    function RefreshLocalPlate()
    {
        var hoverPlate;
        if(this.m_bLocalPlayer && this.getInstanceAtDepth(screens.MPMatchResults.PlayerBar.HOVER_PLATE_DEPTH - 1) == undefined)
        {
            hoverPlate = this.getInstanceAtDepth(screens.MPMatchResults.PlayerBar.HOVER_PLATE_DEPTH);
            this.LocalPlate = hoverPlate.duplicateMovieClip("LocalPlate",screens.MPMatchResults.PlayerBar.HOVER_PLATE_DEPTH - 1);
            this.LocalPlate.transform.colorTransform = new flash.geom.ColorTransform(0.2,1,1,0.8,0,85,155,0);
        }
        this.LocalPlate._visible = this.m_bLocalPlayer;
    }
    function Unhover()
    {
        if(this.m_bHovered)
        {
            this.SetHovered(false);
            this.m_bHovered = false;
        }
    }
    // END MILAN CHANGE
    function OnMedalBarRollOver()
    {
        this.m_bHovered = true;
        this.gotoAndStop(screens.MPMatchResults.PlayerBar.FullSelectFrame);
        this.RefreshLocalPlate();
        this.dispatchEvent({type:"hoverOver",data:this});
    }
    function OnMedalBarRollOut()
    {
        // MILAN CHANGE - 12/18/2026 - Mgamerz
        if(!_root.screen.IsMouseHoverBlocked() && this.PlayerBarHitArea.hitTest(_root._xmouse,_root._ymouse))
        // END MILAN CHANGE
        {
            this.gotoAndStop(screens.MPMatchResults.PlayerBar.FullSelectFrame);
            this.RefreshLocalPlate();
        }
        else
        {
            this.Unhover();
            this.dispatchEvent({type:"hoverOut",data:this});
        }
    }
}
