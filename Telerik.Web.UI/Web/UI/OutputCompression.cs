using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Defines the output compression mode of the Telerik.Web.UI.WebResource.axd handler.
	/// </summary>
	// Token: 0x02001AAE RID: 6830
	public enum OutputCompression
	{
		/// <summary>
		/// The compression is disabled (raw content is output to the browser).
		/// </summary>
		// Token: 0x040049EA RID: 18922
		Disabled,
		/// <summary>
		/// Compression is identified by the browser and its version.
		/// </summary>
		// Token: 0x040049EB RID: 18923
		AutoDetect,
		/// <summary>
		/// Output is always compressed.
		/// </summary>
		// Token: 0x040049EC RID: 18924
		Forced
	}
}
