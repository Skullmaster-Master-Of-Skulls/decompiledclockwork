using System;
using NLog.Config;
using NLog.Layouts;

namespace NLog.Targets
{
	/// <summary>
	/// Represents a parameter to a NLogViewer target.
	/// </summary>
	// Token: 0x02000169 RID: 361
	[NLogConfigurationItem]
	public class NLogViewerParameterInfo
	{
		/// <summary>
		/// Gets or sets viewer parameter name.
		/// </summary>
		/// <docgen category="Parameter Options" order="10" />
		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000DB1 RID: 3505 RVA: 0x0002101B File Offset: 0x0001F21B
		// (set) Token: 0x06000DB2 RID: 3506 RVA: 0x00021023 File Offset: 0x0001F223
		[RequiredParameter]
		public string Name { get; set; }

		/// <summary>
		/// Gets or sets the layout that should be use to calcuate the value for the parameter.
		/// </summary>
		/// <docgen category="Parameter Options" order="10" />
		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000DB3 RID: 3507 RVA: 0x0002102C File Offset: 0x0001F22C
		// (set) Token: 0x06000DB4 RID: 3508 RVA: 0x00021034 File Offset: 0x0001F234
		[RequiredParameter]
		public Layout Layout { get; set; }
	}
}
