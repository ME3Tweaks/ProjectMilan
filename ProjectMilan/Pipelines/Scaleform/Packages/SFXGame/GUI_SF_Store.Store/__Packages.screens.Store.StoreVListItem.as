class screens.Store.StoreVListItem extends com.bioware.masseffect.controls.VListItem
{
   var StoreVListText;
   var _data;
   var dispatchEvent;
   var gotoAndStop;
   var openIconOn;
   var m_disabled = false;
   var m_Nested = false;
   var HasAction = false;
   var _LISTSPACING = -20;
   static var DisplayTypeFrame_Normal = "normal";
   static var DisplayTypeFrame_Nested = "nested";
   static var DisplayTypeFrame_Special = "special";
   static var DisplayTypeFrame_None = "none";
   static var DISPLAY_TYPE_NORMAL = 0;
   static var DISPLAY_TYPE_NESTED = 1;
   static var DISPLAY_TYPE_SPECIAL = 2;
   static var DISPLAY_TYPE_NONE = 3;
   var m_nDisplayType = screens.Store.StoreVListItem.DISPLAY_TYPE_NONE;
   function StoreVListItem()
   {
      super();
      this.RefreshDisplayType();
      this.openIconOn._visible = false;
   }
   function updateItemFromData(p_data)
   {
      this.SetText(this._data.choiceName,this._data.choiceOptionalPanelItemValue);
      this.Disabled = this._data.Disabled;
      this.DisplayType = this._data.DisplayType;
      this.gotoAndStop(this.NormalFrame);
   }
   function set Disabled(bVal)
   {
      this.m_disabled = bVal;
   }
   function get Disabled()
   {
      return this.m_disabled;
   }
   function set Nested(bVal)
   {
      this.m_Nested = bVal;
   }
   function get Nested()
   {
      return this.m_Nested;
   }
   function set DisplayType(nDisplayType)
   {
      if(this.m_nDisplayType != nDisplayType)
      {
         this.m_nDisplayType = nDisplayType;
         this.RefreshDisplayType();
      }
   }
   function get DisplayType()
   {
      return this.m_nDisplayType;
   }
   function SetText(i_itemText, i_itemCost)
   {
      this.StoreVListText.itemTxt.text = i_itemText;
      this.StoreVListText.itemCost.Text.text = i_itemCost;
      this.StoreVListText.itemTxt.textAutoSize = "shrink";
   }
   function get NormalFrame()
   {
      return this.m_disabled ? "disabled" : "normal";
   }
   function get SelectedFrame()
   {
      return this.m_disabled ? "disabledOn" : "selectedOn";
   }
   function get UnSelectedFrame()
   {
      return this.m_disabled ? "disabled" : "normal";
   }
   function get PressFrame()
   {
      return this.m_disabled ? "disabled" : "normal";
   }
   function get MouseOverFrame()
   {
      return this.m_disabled ? "disabledOn" : "selectedOn";
   }
   function get MouseOffFrame()
   {
      return this.m_disabled ? "disabled" : "normal";
   }
   function onRollOver()
   {
      // MILAN CHANGE - 12/19/2026 - Mgamerz
      if(_root.StoreStage.IsMouseHoverFrozen())
      {
         return undefined;
      }
      // END MILAN CHANGE
      super.onRollOver();
      this.dispatchEvent({type:"listItemSelected",data:this._data});
      _global.SFX.PlayGUISound("StoreSelectItem");
   }
   function onRollOut()
   {
      super.onRollOut();
   }
   function onReleaseDblClick()
   {
      if(!this.m_disabled)
      {
         super.onReleaseDblClick();
      }
      else
      {
         _global.SFX.PlayGUIError();
      }
   }
   function RefreshDisplayType()
   {
      var _loc2_;
      switch(this.m_nDisplayType)
      {
         case screens.Store.StoreVListItem.DISPLAY_TYPE_NORMAL:
            _loc2_ = screens.Store.StoreVListItem.DisplayTypeFrame_Normal;
            break;
         case screens.Store.StoreVListItem.DISPLAY_TYPE_NESTED:
            _loc2_ = screens.Store.StoreVListItem.DisplayTypeFrame_Nested;
            break;
         case screens.Store.StoreVListItem.DISPLAY_TYPE_SPECIAL:
            _loc2_ = screens.Store.StoreVListItem.DisplayTypeFrame_Special;
            break;
         case screens.Store.StoreVListItem.DISPLAY_TYPE_NONE:
            _loc2_ = screens.Store.StoreVListItem.DisplayTypeFrame_None;
            break;
         default:
            _loc2_ = screens.Store.StoreVListItem.DisplayTypeFrame_None;
      }
      this.StoreVListText.gotoAndStop(_loc2_);
   }
   function SetActive(bActive)
   {
      if(this.DisplayType == screens.Store.StoreVListItem.DISPLAY_TYPE_NESTED)
      {
         this.openIconOn._visible = bActive;
      }
   }
}
