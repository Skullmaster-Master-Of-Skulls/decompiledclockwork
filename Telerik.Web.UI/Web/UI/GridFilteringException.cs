using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Exception thrown when <see cref="T:Telerik.Web.UI.RadGrid" /> encounters an error associated with the filtering.
	/// </summary>
	// Token: 0x020010F9 RID: 4345
	[Serializable]
	public class GridFilteringException : GridException
	{
		// Token: 0x0600B1F3 RID: 45555 RVA: 0x0026AAA7 File Offset: 0x00268CA7
		public GridFilteringException(string Message)
			: base(Message)
		{
		}
	}
}
