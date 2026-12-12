using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Exception which is thrown when a <see cref="T:Telerik.Web.UI.RadGrid" /> column editor encounters an error.
	/// </summary>
	// Token: 0x0200109D RID: 4253
	[Serializable]
	public class GridColumnEditorException : GridException
	{
		// Token: 0x0600ACCC RID: 44236 RVA: 0x002521AD File Offset: 0x002503AD
		public GridColumnEditorException(string Message)
			: base(Message)
		{
		}
	}
}
