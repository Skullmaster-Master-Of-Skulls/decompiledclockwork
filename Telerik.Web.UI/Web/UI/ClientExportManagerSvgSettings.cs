using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Represents the SVG settings needed to export SVG files with RadClientExportManager
	/// </summary>
	// Token: 0x02000126 RID: 294
	public class ClientExportManagerSvgSettings
	{
		/// <summary>
		/// Gets or sets the name of the exported SVG file
		/// </summary>
		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06000C51 RID: 3153 RVA: 0x0002D1EE File Offset: 0x0002B3EE
		// (set) Token: 0x06000C52 RID: 3154 RVA: 0x0002D1F6 File Offset: 0x0002B3F6
		public string FileName { get; set; }

		/// <summary>
		/// Gets or sets the proxy URL use to export files under Internet Explorer 9
		/// </summary>
		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06000C53 RID: 3155 RVA: 0x0002D1FF File Offset: 0x0002B3FF
		// (set) Token: 0x06000C54 RID: 3156 RVA: 0x0002D207 File Offset: 0x0002B407
		public string ProxyURL { get; set; }

		/// <summary>
		/// Gets or sets whether to return raw SVG document without the Data URI prefix
		/// </summary>
		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06000C55 RID: 3157 RVA: 0x0002D210 File Offset: 0x0002B410
		// (set) Token: 0x06000C56 RID: 3158 RVA: 0x0002D218 File Offset: 0x0002B418
		public bool Raw { get; set; }
	}
}
