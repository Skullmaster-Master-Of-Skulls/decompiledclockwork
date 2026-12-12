using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Exception thrown when <see cref="T:Telerik.Web.UI.RadGrid" /> does not support certain operation.
	/// </summary>
	// Token: 0x02001167 RID: 4455
	[Serializable]
	public class GridNotSupportedException : GridException
	{
		// Token: 0x0600B59F RID: 46495 RVA: 0x0028016F File Offset: 0x0027E36F
		public GridNotSupportedException(string s)
			: base(s)
		{
		}
	}
}
