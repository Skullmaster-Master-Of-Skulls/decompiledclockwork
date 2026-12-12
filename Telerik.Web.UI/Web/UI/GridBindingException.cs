using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Exception thrown when <see cref="T:Telerik.Web.UI.RadGrid" /> encounters an error associated with the binding.
	/// </summary>
	// Token: 0x020010F8 RID: 4344
	[Serializable]
	public class GridBindingException : GridException
	{
		// Token: 0x0600B1F2 RID: 45554 RVA: 0x0026AA9E File Offset: 0x00268C9E
		public GridBindingException(string Message)
			: base(Message)
		{
		}
	}
}
