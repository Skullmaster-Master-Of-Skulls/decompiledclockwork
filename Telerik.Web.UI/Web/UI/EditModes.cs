using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Provides enumerated values to be used to set edit mode in RadEditor
	/// <para>This enumeration has a <strong>FlagsAttribute</strong> attribute that allows
	/// a bitwise combination of its member values.</para>
	/// </summary>
	// Token: 0x0200029B RID: 667
	[Flags]
	public enum EditModes
	{
		/// <summary>
		/// Design mode. The default edit mode in RadEditor, where you could edit HTML in WYSIWYG fashion.
		/// </summary>
		// Token: 0x04000656 RID: 1622
		Design = 1,
		/// <summary>
		/// HTML mode. Advanced edit mode where you could directly modify the HTML.
		/// </summary>
		// Token: 0x04000657 RID: 1623
		Html = 2,
		/// <summary>
		/// Preview mode. In this mode RadEditor will display its content the same way as it should be displayed when placed outside of the control.
		/// </summary>
		// Token: 0x04000658 RID: 1624
		Preview = 4,
		// Token: 0x04000659 RID: 1625
		All = 7
	}
}
