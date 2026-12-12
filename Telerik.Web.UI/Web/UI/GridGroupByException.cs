using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Exception thrown when <see cref="T:Telerik.Web.UI.RadGrid" /> encounters an error associated with the grouping.
	/// </summary>
	// Token: 0x020010F7 RID: 4343
	[Serializable]
	public class GridGroupByException : GridException
	{
		// Token: 0x0600B1F1 RID: 45553 RVA: 0x0026AA95 File Offset: 0x00268C95
		public GridGroupByException(string Message)
			: base(Message)
		{
		}
	}
}
