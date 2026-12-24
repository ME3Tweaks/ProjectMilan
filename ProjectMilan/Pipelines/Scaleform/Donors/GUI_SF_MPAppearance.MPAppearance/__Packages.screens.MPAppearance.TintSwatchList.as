class screens.MPAppearance.TintSwatchList extends com.bioware.masseffect.controls.VList
{
    var MakeDelegate;
    var SetNumVisibleElements;
    var addListEntry;
    var getListItem;
    var getNextHighestDepth;
    var killMenu;
    var length;
    var m_LastHoveredSwatch;
    var m_LastSelectedSwatch;
    var m_SwatchIDs;
    var m_SwatchPanels;
    var selectedIndex;
    static var NUM_VISIBLE_ELEMENTS = 8;
    var m_SelectedCallback = null;
    var m_HoveredCallback = null;
    var m_HoveredEndCallback = null;
    static var NUM_COLUMNS = 3;
    function TintSwatchList()
    {
        super();
        this.m_SwatchPanels = new Array();
        this.m_SwatchIDs = new Array();
    }
    function get listItemExportID()
    {
        return "TintSwatchListItem";
    }
    function SetSelectedCallback(callback)
    {
        this.m_SelectedCallback = callback;
    }
    function SetHoveredCallback(callback)
    {
        this.m_HoveredCallback = callback;
    }
    function SetHoveredEndCallback(callback)
    {
        this.m_HoveredEndCallback = callback;
    }
    function SelectLastHoveredSwatch()
    {
        if(this.m_LastHoveredSwatch != null)
        {
            this.m_LastSelectedSwatch.gotoAndPlay(screens.MPAppearance.TintSwatchListItem.NormalFrame);
            this.m_LastSelectedSwatch = this.m_LastHoveredSwatch;
            this.m_LastSelectedSwatch.gotoAndPlay(screens.MPAppearance.TintSwatchListItem.SelectedFrame);
            this.selectedIndex = this.GetSwatchRow(this.m_LastSelectedSwatch);
            if(this.m_SelectedCallback != null)
            {
                this.m_SelectedCallback(this.FindSwatchID(this.m_LastSelectedSwatch));
            }
        }
    }
    function InitializeSwatches(SwatchData)
    {
        this.killMenu();
        this.SetNumVisibleElements(screens.MPAppearance.TintSwatchList.NUM_VISIBLE_ELEMENTS);
        this.m_SwatchPanels.length = 0;
        this.m_SwatchIDs.length = 0;
        this.m_LastSelectedSwatch = null;
        this.m_LastHoveredSwatch = null;
        var _loc5_;
        var _loc2_;
        var _loc4_;
        if(SwatchData.length > 0)
        {
            _loc5_ = false;
            _loc2_ = 0;
            while(!_loc5_)
            {
                _loc4_ = this.GetNewSwatchListItem();
                if(_loc2_ < SwatchData.length)
                {
                    _loc4_.SetSwatch1Visible(true);
                    _loc4_.SetSwatch1ID(SwatchData[_loc2_].SwatchID);
                    _loc4_.SetSwatch1Color(SwatchData[_loc2_].SwatchColor.R,SwatchData[_loc2_].SwatchColor.G,SwatchData[_loc2_].SwatchColor.B);
                    _loc4_.gotoAndPlay(screens.MPAppearance.TintSwatchListItem.NormalFrame);
                    this.m_SwatchPanels.push(_loc4_.Swatch1);
                    this.m_SwatchIDs.push(SwatchData[_loc2_].SwatchID);
                    _loc2_ = _loc2_ + 1;
                }
                else
                {
                    _loc4_.SetSwatch1Visible(false);
                }
                if(_loc2_ < SwatchData.length)
                {
                    _loc4_.SetSwatch2Visible(true);
                    _loc4_.SetSwatch2ID(SwatchData[_loc2_].SwatchID);
                    _loc4_.SetSwatch2Color(SwatchData[_loc2_].SwatchColor.R,SwatchData[_loc2_].SwatchColor.G,SwatchData[_loc2_].SwatchColor.B);
                    this.m_SwatchPanels.push(_loc4_.Swatch2);
                    this.m_SwatchIDs.push(SwatchData[_loc2_].SwatchID);
                    _loc2_ = _loc2_ + 1;
                }
                else
                {
                    _loc4_.SetSwatch2Visible(false);
                }
                if(_loc2_ < SwatchData.length)
                {
                    _loc4_.SetSwatch3Visible(true);
                    _loc4_.SetSwatch3ID(SwatchData[_loc2_].SwatchID);
                    _loc4_.SetSwatch3Color(SwatchData[_loc2_].SwatchColor.R,SwatchData[_loc2_].SwatchColor.G,SwatchData[_loc2_].SwatchColor.B);
                    this.m_SwatchPanels.push(_loc4_.Swatch3);
                    this.m_SwatchIDs.push(SwatchData[_loc2_].SwatchID);
                    _loc2_ = _loc2_ + 1;
                }
                else
                {
                    _loc4_.SetSwatch3Visible(false);
                }
                if(_loc2_ >= SwatchData.length)
                {
                    _loc5_ = true;
                }
            }
        }
    }
    function SelectInitialSwatch(nID)
    {
        var _loc2_ = this.FindSwatchIndexFromID(nID);
        if(_loc2_ != -1)
        {
            this.m_LastSelectedSwatch = this.m_SwatchPanels[_loc2_];
            this.m_LastHoveredSwatch = this.m_LastSelectedSwatch;
            this.m_LastSelectedSwatch.gotoAndPlay(screens.MPAppearance.TintSwatchListItem.SelectedFrame);
            this.selectedIndex = this.GetSwatchRow(this.m_SwatchPanels[_loc2_]);
        }
    }
    function GetNewSwatchListItem()
    {
        var _loc2_ = screens.MPAppearance.TintSwatchListItem(this.addListEntry(this.length,{index:this.length}));
        _loc2_.SetSelectedCallback(this.MakeDelegate(this.OnSwatchSelected));
        _loc2_.SetHoveredCallback(this.MakeDelegate(this.OnSwatchHovered));
        _loc2_.SetHoveredEndCallback(this.MakeDelegate(this.OnSwatchHoveredEnd));
        return _loc2_;
    }
    function OnSwatchSelected(p_event)
    {
        this.m_LastSelectedSwatch.gotoAndPlay(screens.MPAppearance.TintSwatchListItem.NormalFrame);
        this.m_LastSelectedSwatch = this.m_LastHoveredSwatch;
        this.m_LastSelectedSwatch.gotoAndPlay(screens.MPAppearance.TintSwatchListItem.SelectedFrame);
        if(this.m_SelectedCallback != null)
        {
            this.m_SelectedCallback(p_event.ID);
        }
    }
    function OnSwatchHovered(p_event)
    {
        this.m_LastHoveredSwatch = p_event.Swatch;
        this.m_LastHoveredSwatch.swapDepths(this.getNextHighestDepth());
        this.getListItem(this.GetSwatchRow(this.m_LastHoveredSwatch)).swapDepths(1000);
        this.SetHoveredSwatchIndex(this.FindSwatchIndex(p_event.Swatch));
    }
    function OnSwatchHoveredEnd(p_event)
    {
        this.ClearHoveredSwatch();
        if(this.m_HoveredEndCallback != null)
        {
            this.m_HoveredEndCallback(p_event.ID);
        }
    }
    function SetHoveredSwatchIndex(nIndex)
    {
        this.ClearHoveredSwatch();
        this.m_LastHoveredSwatch = this.m_SwatchPanels[nIndex];
        if(this.m_LastSelectedSwatch != this.m_LastHoveredSwatch)
        {
            this.m_LastHoveredSwatch.gotoAndPlay(screens.MPAppearance.TintSwatchListItem.HoverFrame);
        }
        else
        {
            this.m_LastHoveredSwatch.gotoAndStop(screens.MPAppearance.TintSwatchListItem.FullSelectFrame);
        }
        var _loc2_ = this.GetSwatchRow(this.m_LastHoveredSwatch);
        this.selectedIndex = _loc2_;
        if(this.m_HoveredCallback != null)
        {
            this.m_HoveredCallback(this.m_SwatchIDs[nIndex]);
        }
    }
    function ClearHoveredSwatch()
    {
        if(this.m_LastHoveredSwatch != null)
        {
            if(this.m_LastSelectedSwatch != this.m_LastHoveredSwatch)
            {
                this.m_LastHoveredSwatch.gotoAndPlay(screens.MPAppearance.TintSwatchListItem.NormalFrame);
            }
            else
            {
                this.m_LastHoveredSwatch.gotoAndStop(screens.MPAppearance.TintSwatchListItem.FullSelectFrame);
            }
            this.m_LastHoveredSwatch = null;
        }
    }
    function MoveHoveredSelectionUp(bResetIfFailed)
    {
        var _loc3_;
        if(this.m_LastHoveredSwatch == null)
        {
            this.SetHoveredSwatchIndex(0);
        }
        else
        {
            _loc3_ = this.FindSwatchIndex(this.m_LastHoveredSwatch);
            if(_loc3_ < screens.MPAppearance.TintSwatchList.NUM_COLUMNS)
            {
                if(bResetIfFailed)
                {
                    this.ClearHoveredSwatch();
                }
                return false;
            }
            this.ClearHoveredSwatch();
            _loc3_ -= screens.MPAppearance.TintSwatchList.NUM_COLUMNS;
            _loc3_ = Math.max(_loc3_,0);
            this.SetHoveredSwatchIndex(_loc3_);
            this.SelectLastHoveredSwatch();
            _global.SFX.PlayGUISound("MPAppearanceSwatchConfirm");
        }
        return true;
    }
    function MoveHoveredSelectionDown(bResetIfFailed)
    {
        var _loc3_;
        if(this.m_LastHoveredSwatch == null)
        {
            this.SetHoveredSwatchIndex(0);
        }
        else
        {
            _loc3_ = this.FindSwatchIndex(this.m_LastHoveredSwatch);
            if(_loc3_ >= this.m_SwatchPanels.length - screens.MPAppearance.TintSwatchList.NUM_COLUMNS)
            {
                if(bResetIfFailed)
                {
                    this.ClearHoveredSwatch();
                }
                return false;
            }
            this.ClearHoveredSwatch();
            _loc3_ += screens.MPAppearance.TintSwatchList.NUM_COLUMNS;
            _loc3_ = Math.min(_loc3_,this.m_SwatchPanels.length - 1);
            this.SetHoveredSwatchIndex(_loc3_);
            this.SelectLastHoveredSwatch();
            _global.SFX.PlayGUISound("MPAppearanceSwatchConfirm");
        }
        return true;
    }
    function MoveHoveredSelectionLeft(bResetIfFailed)
    {
        var _loc3_;
        if(this.m_LastHoveredSwatch == null)
        {
            this.SetHoveredSwatchIndex(0);
        }
        else
        {
            _loc3_ = this.FindSwatchIndex(this.m_LastHoveredSwatch);
            if(_loc3_ % screens.MPAppearance.TintSwatchList.NUM_COLUMNS <= 0)
            {
                if(bResetIfFailed)
                {
                    this.ClearHoveredSwatch();
                }
                return false;
            }
            this.ClearHoveredSwatch();
            _loc3_ -= 1;
            this.SetHoveredSwatchIndex(_loc3_);
            this.SelectLastHoveredSwatch();
            _global.SFX.PlayGUISound("MPAppearanceSwatchConfirm");
        }
        return true;
    }
    function MoveHoveredSelectionRight(bResetIfFailed)
    {
        var _loc3_;
        if(this.m_LastHoveredSwatch == null)
        {
            this.SetHoveredSwatchIndex(0);
        }
        else
        {
            _loc3_ = this.FindSwatchIndex(this.m_LastHoveredSwatch);
            // MILAN CHANGE - 11/27/2026 - Mgamerz
            // Check that there is another swatch item when moving to the right so you don't pass None to whatever is using it
            if(_loc3_ % screens.MPAppearance.TintSwatchList.NUM_COLUMNS >= screens.MPAppearance.TintSwatchList.NUM_COLUMNS - 1 || _loc3_ + 1 >= this.m_SwatchPanels.length)
            // END MILAN CHANGE
            {
                if(bResetIfFailed)
                {
                    this.ClearHoveredSwatch();
                }
                return false;
            }
            this.ClearHoveredSwatch();
            _loc3_ += 1;
            this.SetHoveredSwatchIndex(_loc3_);
            this.SelectLastHoveredSwatch();
            _global.SFX.PlayGUISound("MPAppearanceSwatchConfirm");
        }
        return true;
    }
    function FindSwatchIndex(Swatch)
    {
        var _loc2_ = 0;
        while(_loc2_ < this.m_SwatchPanels.length)
        {
            if(this.m_SwatchPanels[_loc2_] == Swatch)
            {
                return _loc2_;
            }
            _loc2_ = _loc2_ + 1;
        }
        return -1;
    }
    function FindSwatchID(Swatch)
    {
        var _loc2_ = 0;
        while(_loc2_ < this.m_SwatchPanels.length)
        {
            if(this.m_SwatchPanels[_loc2_] == Swatch)
            {
                return this.m_SwatchIDs[_loc2_];
            }
            _loc2_ = _loc2_ + 1;
        }
        return -1;
    }
    function FindSwatchIndexFromID(nID)
    {
        var _loc2_ = 0;
        while(_loc2_ < this.m_SwatchIDs.length)
        {
            if(this.m_SwatchIDs[_loc2_] == nID)
            {
                return _loc2_;
            }
            _loc2_ = _loc2_ + 1;
        }
        return -1;
    }
    function GetSwatchRow(Swatch)
    {
        var _loc2_ = 0;
        while(_loc2_ < this.m_SwatchPanels.length)
        {
            if(this.m_SwatchPanels[_loc2_] == Swatch)
            {
                return Math.floor(_loc2_ / screens.MPAppearance.TintSwatchList.NUM_COLUMNS);
            }
            _loc2_ = _loc2_ + 1;
        }
        return -1;
    }
}
