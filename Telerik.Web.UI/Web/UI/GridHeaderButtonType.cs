using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// 	<para>An enumeration, used to get/set the button type of the headers of the
	///     columns. The default value is LinkButton. The possible values are:</para>
	/// 	<list type="bullet">
	/// 		<item>LinkButton</item>
	/// 		<item>PushButton</item>
	/// 		<item>TextButton</item>
	/// 	</list>
	/// 	<para>If set to a value other than LinkButton, the property is only honored when
	///     sorting is enabled.</para>
	/// </summary>
	// Token: 0x020010BC RID: 4284
	public enum GridHeaderButtonType
	{
		// Token: 0x04002E1F RID: 11807
		LinkButton,
		// Token: 0x04002E20 RID: 11808
		PushButton,
		// Token: 0x04002E21 RID: 11809
		TextButton,
		// Token: 0x04002E22 RID: 11810
		None
	}
}
