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
// Milan Change DropTheSquid 12/9/2026
// this function is now a no-op. We don't need to do any scaling or adjustment for different aspect ratios or resolutions
function setTipScaling(nScreenWidth, nScreenHeight)
{
}
// changed this from noBorder to showAll so that it scales correctly with the background
Stage.scaleMode = "showAll";
// END MILAN CHANGE
_global.gfxExtensions = true;
_global.noInvisibleAdvance = true;
txtData.textAutoSize = "shrink";
SetShadowed(txtData);
stop();
