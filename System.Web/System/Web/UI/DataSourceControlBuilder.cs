using System;

namespace System.Web.UI
{
	/// <summary>Supports the page parser in building controls that are connected to a data provider. This class cannot be inherited.</summary>
	// Token: 0x0200027A RID: 634
	public sealed class DataSourceControlBuilder : ControlBuilder
	{
		/// <summary>Determines whether white-space literals are permitted in the content between a control's opening and closing tags.</summary>
		/// <returns>Always <see langword="false" />.</returns>
		// Token: 0x06001E16 RID: 7702 RVA: 0x00007722 File Offset: 0x00005922
		public override bool AllowWhitespaceLiterals()
		{
			return false;
		}
	}
}
