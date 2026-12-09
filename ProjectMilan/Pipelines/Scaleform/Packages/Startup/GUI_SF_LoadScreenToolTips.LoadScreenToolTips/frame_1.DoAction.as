function SetShadowed(txt)
{
   txt.shadowStyle = "s{1,1}{1,-1}{-1,1}{-1,-1}";
   txt.shadowColor = 1847410;
}
function setTipData(i_strBody, i_strLoading, bShowScreenTip)
{
   txtData.htmlText = i_strBody;
   txtData._visible = bShowScreenTip;
}
function setTipScaling(nScreenWidth, nScreenHeight)
{
   var _loc7_ = com.SFXScreen.GetOriginalRect();
   var _loc13_ = com.SFXScreen.GetSafeRect();
   var _loc2_ = 0;
   var _loc5_ = nScreenWidth / nScreenHeight;
   var _loc9_ = 1.7777777777777777;
   var _loc6_ = _loc7_.width;
   var _loc4_ = _loc6_ / _loc9_;
   var _loc12_ = _loc6_ / _loc5_;
   _loc2_ = _loc12_ - _loc4_;
   var _loc1_;
   var _loc3_;
   var _loc10_ = 1;
   if(_loc4_ <= nScreenHeight)
   {
      _loc10_ = -1;
   }
   if(_loc5_ > _loc9_)
   {
      _loc1_ = _loc6_ / nScreenWidth * 100;
      _loc3_ = _loc4_ / nScreenHeight * 100;
      if(_loc6_ > nScreenWidth)
      {
         _loc2_ *= 1 - _loc1_ / 100;
         if(_loc1_ > 100)
         {
            _loc1_ = 100;
         }
         txtData._xscale = txtData._yscale = _loc1_;
      }
      else if(_loc4_ >= nScreenHeight)
      {
         _loc2_ *= 1 - _loc3_ / 100;
         _loc2_ *= 1 - _loc1_ / 100;
         if(_loc3_ > 100)
         {
         }
         if(_loc1_ > 100)
         {
            _loc1_ = 100;
         }
         txtData._xscale = txtData._yscale = (1 - 100 / _loc3_) * 100;
      }
      else
      {
         _loc2_ *= 1 - _loc1_ / 100;
         _loc2_ *= _loc3_ / 100;
         _loc2_ -= 5;
         if(_loc3_ > 100)
         {
            _loc3_ = 100;
         }
         if(_loc1_ > 100)
         {
            _loc1_ = 100;
         }
         txtData._xscale = txtData._yscale = _loc1_ * (100 / _loc3_);
      }
   }
   else
   {
      _loc1_ = nScreenWidth / _loc7_.width * 100;
      _loc3_ = nScreenHeight / _loc7_.height * 100;
      txtData._xscale = txtData._yscale = 100;
      _loc2_ *= 0;
   }
   if(_loc5_ > 1.7677777777777777 && _loc5_ < 1.7877777777777777)
   {
      _loc2_ = 0;
      txtData._xscale = txtData._yscale = 100;
   }
   txtData._y = nOriginalY + _loc2_ * _loc10_;
}
Stage.scaleMode = "noBorder";
_global.gfxExtensions = true;
_global.noInvisibleAdvance = true;
var TopRightGroup;
var nOriginalY = 247;
txtData.textAutoSize = "shrink";
SetShadowed(txtData);
stop();
stop();
