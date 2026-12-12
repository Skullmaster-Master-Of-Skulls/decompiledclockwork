using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// An enumeration listing all the RadControls to which RadSkinManager could apply skins.
	/// </summary>
	// Token: 0x02000EFE RID: 3838
	[Flags]
	public enum ControlTypeToApplySkin : long
	{
		// Token: 0x04002999 RID: 10649
		NotSet = 0L,
		// Token: 0x0400299A RID: 10650
		RadAjaxLoadingPanel = 1L,
		// Token: 0x0400299B RID: 10651
		RadAsyncUpload = 2L,
		// Token: 0x0400299C RID: 10652
		RadButton = 4L,
		// Token: 0x0400299D RID: 10653
		RadCalendar = 8L,
		// Token: 0x0400299E RID: 10654
		RadColorPicker = 16L,
		// Token: 0x0400299F RID: 10655
		RadComboBox = 32L,
		// Token: 0x040029A0 RID: 10656
		RadContextMenu = 64L,
		// Token: 0x040029A1 RID: 10657
		RadDataForm = 128L,
		// Token: 0x040029A2 RID: 10658
		RadDataPager = 256L,
		// Token: 0x040029A3 RID: 10659
		RadDateInput = 512L,
		// Token: 0x040029A4 RID: 10660
		RadDatePicker = 1024L,
		// Token: 0x040029A5 RID: 10661
		RadDateTimePicker = 2048L,
		// Token: 0x040029A6 RID: 10662
		RadDialogOpener = 4096L,
		// Token: 0x040029A7 RID: 10663
		RadDock = 8192L,
		// Token: 0x040029A8 RID: 10664
		RadDockLayout = 16384L,
		// Token: 0x040029A9 RID: 10665
		RadDockZone = 32768L,
		// Token: 0x040029AA RID: 10666
		RadEditor = 65536L,
		// Token: 0x040029AB RID: 10667
		RadFileExplorer = 131072L,
		// Token: 0x040029AC RID: 10668
		RadFilter = 262144L,
		// Token: 0x040029AD RID: 10669
		RadFormDecorator = 524288L,
		// Token: 0x040029AE RID: 10670
		RadGrid = 1048576L,
		// Token: 0x040029AF RID: 10671
		RadImageEditor = 2097152L,
		// Token: 0x040029B0 RID: 10672
		RadInputControl = 4194304L,
		// Token: 0x040029B1 RID: 10673
		RadInputManager = 8388608L,
		// Token: 0x040029B2 RID: 10674
		RadLabel = 16777216L,
		// Token: 0x040029B3 RID: 10675
		RadLightBox = 33554432L,
		// Token: 0x040029B4 RID: 10676
		RadListBox = 67108864L,
		// Token: 0x040029B5 RID: 10677
		RadListView = 134217728L,
		// Token: 0x040029B6 RID: 10678
		RadMaskedTextBox = 268435456L,
		// Token: 0x040029B7 RID: 10679
		RadMenu = 536870912L,
		// Token: 0x040029B8 RID: 10680
		RadMonthYearPicker = 1073741824L,
		// Token: 0x040029B9 RID: 10681
		RadMultiPage = 2147483648L,
		// Token: 0x040029BA RID: 10682
		RadNotification = 4294967296L,
		// Token: 0x040029BB RID: 10683
		RadNumericTextBox = 8589934592L,
		// Token: 0x040029BC RID: 10684
		RadPane = 17179869184L,
		// Token: 0x040029BD RID: 10685
		RadPanelBar = 34359738368L,
		// Token: 0x040029BE RID: 10686
		RadProgressArea = 68719476736L,
		// Token: 0x040029BF RID: 10687
		RadRating = 137438953472L,
		// Token: 0x040029C0 RID: 10688
		RadRibbonBar = 274877906944L,
		// Token: 0x040029C1 RID: 10689
		RadRotator = 549755813888L,
		// Token: 0x040029C2 RID: 10690
		RadScheduler = 1099511627776L,
		// Token: 0x040029C3 RID: 10691
		RadSiteMap = 2199023255552L,
		// Token: 0x040029C4 RID: 10692
		RadSlider = 4398046511104L,
		// Token: 0x040029C5 RID: 10693
		RadSpell = 8796093022208L,
		// Token: 0x040029C6 RID: 10694
		RadSplitBar = 17592186044416L,
		// Token: 0x040029C7 RID: 10695
		RadSplitter = 35184372088832L,
		// Token: 0x040029C8 RID: 10696
		RadTab = 70368744177664L,
		// Token: 0x040029C9 RID: 10697
		RadTabStrip = 140737488355328L,
		// Token: 0x040029CA RID: 10698
		RadTagCloud = 281474976710656L,
		// Token: 0x040029CB RID: 10699
		RadTextBox = 562949953421312L,
		// Token: 0x040029CC RID: 10700
		RadTimePicker = 1125899906842624L,
		// Token: 0x040029CD RID: 10701
		RadTimeView = 2251799813685248L,
		// Token: 0x040029CE RID: 10702
		RadToolBar = 4503599627370496L,
		// Token: 0x040029CF RID: 10703
		RadToolTip = 9007199254740992L,
		// Token: 0x040029D0 RID: 10704
		RadTreelist = 18014398509481984L,
		// Token: 0x040029D1 RID: 10705
		RadTreeView = 36028797018963968L,
		// Token: 0x040029D2 RID: 10706
		RadUpload = 72057594037927936L,
		// Token: 0x040029D3 RID: 10707
		RadWindow = 144115188075855872L,
		// Token: 0x040029D4 RID: 10708
		RadWindowManager = 288230376151711744L
	}
}
