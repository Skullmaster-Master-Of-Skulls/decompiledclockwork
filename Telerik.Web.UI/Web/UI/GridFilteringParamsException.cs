using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Exception thrown when <see cref="T:Telerik.Web.UI.RadGrid" /> encounters an error associated with the filtering parameters.
	/// </summary>
	// Token: 0x020010FA RID: 4346
	[Serializable]
	public class GridFilteringParamsException : GridFilteringException
	{
		// Token: 0x0600B1F4 RID: 45556 RVA: 0x0026AAB0 File Offset: 0x00268CB0
		public GridFilteringParamsException(string Message)
			: base(Message)
		{
		}
	}
}
