using System;

namespace Telerik.Web.UI.Grid.Export
{
	/// <summary>
	/// PDF export exception
	/// </summary>
	// Token: 0x020011B2 RID: 4530
	public class GridPdfExportException : ApplicationException
	{
		/// <summary>
		/// PDF export exception constructor
		/// </summary>
		/// <param name="message">Exception message</param>
		// Token: 0x0600B9EE RID: 47598 RVA: 0x002942FC File Offset: 0x002924FC
		public GridPdfExportException(string message)
			: base(message)
		{
		}
	}
}
