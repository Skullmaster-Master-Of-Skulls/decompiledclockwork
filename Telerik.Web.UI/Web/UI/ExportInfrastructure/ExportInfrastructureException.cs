using System;

namespace Telerik.Web.UI.ExportInfrastructure
{
	/// <summary>
	/// Export Infrastructure exception
	/// </summary>
	// Token: 0x02000A1B RID: 2587
	public class ExportInfrastructureException : Exception
	{
		/// <summary>
		/// ExportInfrastructureException constructor
		/// </summary>
		/// <param name="message">Exception message</param>
		// Token: 0x060061F2 RID: 25074 RVA: 0x00171E94 File Offset: 0x00170094
		public ExportInfrastructureException(string message)
			: base(message)
		{
		}
	}
}
