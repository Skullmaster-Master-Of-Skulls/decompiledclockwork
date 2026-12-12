using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Enumeration that represents all possible modifiers that could be used in a <see cref="T:Telerik.Web.UI.KeyboardNavigationShortcut" />.
	/// When None is specified it means the shortcut will not have a modifier.
	/// </summary>
	// Token: 0x02000187 RID: 391
	[Flags]
	public enum KeyboardNavigationModifier
	{
		// Token: 0x040003E0 RID: 992
		None = 1,
		// Token: 0x040003E1 RID: 993
		Ctrl = 2,
		// Token: 0x040003E2 RID: 994
		Alt = 4,
		// Token: 0x040003E3 RID: 995
		AltCtrl = 6,
		// Token: 0x040003E4 RID: 996
		Shift = 8,
		// Token: 0x040003E5 RID: 997
		CtrlShift = 10,
		// Token: 0x040003E6 RID: 998
		AltShift = 12,
		// Token: 0x040003E7 RID: 999
		Cmd = 16
	}
}
