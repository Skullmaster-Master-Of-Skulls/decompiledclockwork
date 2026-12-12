using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Represents the Image settings needed to export SVG files with RadClientExportManager
	/// </summary>
	// Token: 0x02000124 RID: 292
	public class ClientExportManagerImageSettings
	{
		/// <summary>
		/// Gets or sets the name of the exported image file
		/// </summary>
		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06000C27 RID: 3111 RVA: 0x0002D061 File Offset: 0x0002B261
		// (set) Token: 0x06000C28 RID: 3112 RVA: 0x0002D069 File Offset: 0x0002B269
		public string FileName { get; set; }

		/// <summary>
		/// Gets or sets the proxy URL use to export files under Internet Explorer 9
		/// </summary>
		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06000C29 RID: 3113 RVA: 0x0002D072 File Offset: 0x0002B272
		// (set) Token: 0x06000C2A RID: 3114 RVA: 0x0002D07A File Offset: 0x0002B27A
		public string ProxyURL { get; set; }

		/// <summary>
		/// Gets or set the width of the exported image
		/// </summary>
		/// <remarks>
		/// By default it takes the width of the exported scene
		/// </remarks>
		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06000C2B RID: 3115 RVA: 0x0002D083 File Offset: 0x0002B283
		// (set) Token: 0x06000C2C RID: 3116 RVA: 0x0002D08B File Offset: 0x0002B28B
		public string Width { get; set; }

		/// <summary>
		/// Gets or set the height of the exported image
		/// </summary>
		/// <remarks>
		/// By default it takes the height of the exported scene
		/// </remarks>
		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06000C2D RID: 3117 RVA: 0x0002D094 File Offset: 0x0002B294
		// (set) Token: 0x06000C2E RID: 3118 RVA: 0x0002D09C File Offset: 0x0002B29C
		public string Height { get; set; }
	}
}
