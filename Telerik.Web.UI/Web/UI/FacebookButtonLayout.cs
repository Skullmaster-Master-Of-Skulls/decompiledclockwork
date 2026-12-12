using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Specifies the ButtonLayout of the Facebook Standard button. ButtonCount by default.
	/// </summary>
	// Token: 0x02000F05 RID: 3845
	public enum FacebookButtonLayout
	{
		/// <summary>
		/// Displays social text to the right of the button and friends' profile photos below.
		/// </summary>
		/// <value>Numeric value is 0</value>
		// Token: 0x04002A0A RID: 10762
		Standard,
		/// <summary>
		/// Specific for the Share button - renders it as images only.
		/// </summary>
		/// <value>Numeric value is 1</value>
		// Token: 0x04002A0B RID: 10763
		Icon,
		/// <summary>
		/// Specific for the Share button - renders it as a small image and text.
		/// </summary>
		/// <value>Numeric value is 2</value>
		// Token: 0x04002A0C RID: 10764
		IconLink,
		/// <summary>
		/// Displays the total number of likes above the button.
		/// </summary>
		/// <value>Numeric value is 3</value>
		// Token: 0x04002A0D RID: 10765
		BoxCount,
		/// <summary>
		/// Displays the total number of likes to the right of the button.
		/// </summary>
		/// <value>Numeric value is 4</value>
		// Token: 0x04002A0E RID: 10766
		ButtonCount
	}
}
