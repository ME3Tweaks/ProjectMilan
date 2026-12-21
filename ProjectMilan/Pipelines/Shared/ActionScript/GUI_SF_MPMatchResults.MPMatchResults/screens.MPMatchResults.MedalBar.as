class screens.MPMatchResults.MedalBar extends com.SFXMovieClip
{
    var MedalClipArray;
    var MedalDataArray;
    var MedalDescription;
    var localToGlobal;
    var CurrentHoveredMedal = null;
    var m_nHoveredMedalIndex = 0;
    function MedalBar()
    {
        super();
    }
    function InitializeMedalClips()
    {
        var _loc2_ = 0;
        while(_loc2_ < this.MedalClipArray.length)
        {
            if(_loc2_ < this.MedalDataArray.length)
            {
                this.MedalClipArray[_loc2_]._visible = true;
                this.MedalClipArray[_loc2_].addEventListener("MedalRollOver",this.MakeDelegate(this.OnMedalRollOver));
                this.MedalClipArray[_loc2_].addEventListener("MedalRollOut",this.MakeDelegate(this.OnMedalRollOut));
                this.MedalClipArray[_loc2_].SetMedalData(this.MedalDataArray[_loc2_].MedalIconRef,this.MedalDataArray[_loc2_].MedalDescription);
            }
            else
            {
                this.MedalClipArray[_loc2_]._visible = false;
            }
            _loc2_ = _loc2_ + 1;
        }
        this.MedalDescription._visible = false;
        this.MedalDescription.Description.autoSize = "left";
        // MILAN CHANGE - 12/18/2026 - Mgamerz
        // Fix for hover on edge infinite flipping on/off
        this.MedalDescription.hitTestDisable = true;
        this.MedalDescription.Description.selectable = false;
        // END MILAN CHANGE
    }
    function GetNumMedals()
    {
        return this.MedalDataArray.length;
    }
    function ClearHoveredMedal()
    {
        this.CurrentHoveredMedal.SetHovered(false);
        this.CurrentHoveredMedal = null;
    }
    function SetHoveredMedalIndex(nIndex)
    {
        if(this.MedalDataArray.length > 0)
        {
            this.m_nHoveredMedalIndex = com.Utilities.Clamp(nIndex,0,this.MedalDataArray.length - 1);
            this.RefreshHoveredClip();
        }
    }
    function GetHoveredMedalIndex()
    {
        return this.m_nHoveredMedalIndex;
    }
    function RefreshHoveredClip()
    {
        if(this.MedalDataArray.length > 0)
        {
            if(this.CurrentHoveredMedal != null && this.CurrentHoveredMedal != this.MedalClipArray[this.m_nHoveredMedalIndex])
            {
                this.CurrentHoveredMedal.SetHovered(false);
            }
            this.CurrentHoveredMedal = this.MedalClipArray[this.m_nHoveredMedalIndex];
            this.CurrentHoveredMedal.SetHovered(true);
        }
    }
    function SetMedalData(MedalData)
    {
        this.MedalDataArray = MedalData;
        this.InitializeMedalClips();
    }
    function MoveHoverLeft()
    {
        if(this.m_nHoveredMedalIndex > 0)
        {
            this.m_nHoveredMedalIndex = this.m_nHoveredMedalIndex - 1;
            this.RefreshHoveredClip();
            _global.SFX.PlayGUISound("MPMatchResultsMedalSelect");
        }
        else
        {
            _global.SFX.PlayGUIError();
        }
    }
    function MoveHoverRight()
    {
        if(this.m_nHoveredMedalIndex < this.MedalDataArray.length - 1)
        {
            this.m_nHoveredMedalIndex = this.m_nHoveredMedalIndex + 1;
            this.RefreshHoveredClip();
            _global.SFX.PlayGUISound("MPMatchResultsMedalSelect");
        }
        else
        {
            _global.SFX.PlayGUIError();
        }
    }
    function OnMedalRollOver(p_event)
    {
        this.CurrentHoveredMedal = screens.MPMatchResults.Medal(p_event.data);
        // MILAN CHANGE - 12/18/2026 - Mgamerz
        // Keep the keyboard index on the medal the mouse picked
        var hoveredIdx = 0;
        while(hoveredIdx < this.MedalClipArray.length)
        {
            if(this.MedalClipArray[hoveredIdx] == this.CurrentHoveredMedal)
            {
                this.m_nHoveredMedalIndex = hoveredIdx;
                break;
            }
            hoveredIdx = hoveredIdx + 1;
        }
        // END MILAN CHANGE
        this.MedalDescription._visible = true;
        this.MedalDescription.Description.text = this.CurrentHoveredMedal.GetMedalDescription();
        this.MedalDescription._x = this.CurrentHoveredMedal.GetMedalCenter() - this.MedalDescription._width / 2;
        var _loc3_ = new Object();
        _loc3_.x = this.MedalDescription._x;
        _loc3_.y = this.MedalDescription._y;
        this.localToGlobal(_loc3_);
        var _loc4_ = com.SFXScreen.GetSafeRect();
        if(_loc3_.x + this.MedalDescription._width > _loc4_.right)
        {
            this.MedalDescription._x -= _loc3_.x + this.MedalDescription._width - _loc4_.right;
        }
        if(_loc3_.x < _loc4_.left)
        {
            this.MedalDescription._x += _loc3_.x - _loc4_.left;
        }
        _global.SFX.PlayGUISound("MPMatchResultsMedalSelect");
        this.dispatchEvent({type:"MedalRollOver"});
    }
    function OnMedalRollOut(p_event)
    {
        if(this.CurrentHoveredMedal == p_event.data)
        {
            this.MedalDescription._visible = false;
        }
        this.dispatchEvent({type:"MedalRollOut"});
    }
}
