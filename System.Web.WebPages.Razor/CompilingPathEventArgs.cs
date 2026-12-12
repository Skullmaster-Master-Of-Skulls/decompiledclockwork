using System;

namespace System.Web.WebPages.Razor
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Represents the base class for the compiling path that contains event data.</summary>
	// Token: 0x02000005 RID: 5
	public class CompilingPathEventArgs : EventArgs
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Initializes a new instance of the <see cref="T:System.Web.WebPages.Razor.CompilingPathEventArgs" /> class.</summary>
		/// <param name="virtualPath">The string of virtual path.</param>
		/// <param name="host">The host for the webpage razor.</param>
		// Token: 0x06000015 RID: 21 RVA: 0x00002270 File Offset: 0x00000470
		public CompilingPathEventArgs(string virtualPath, WebPageRazorHost host)
		{
			this.VirtualPath = virtualPath;
			this.Host = host;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets the virtual path for the webpage.</summary>
		/// <returns>The virtual path for the webpage.</returns>
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002286 File Offset: 0x00000486
		// (set) Token: 0x06000017 RID: 23 RVA: 0x0000228E File Offset: 0x0000048E
		public string VirtualPath { get; private set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets or sets the host for the webpage razor.</summary>
		/// <returns>The host for the webpage razor.</returns>
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002297 File Offset: 0x00000497
		// (set) Token: 0x06000019 RID: 25 RVA: 0x0000229F File Offset: 0x0000049F
		public WebPageRazorHost Host { get; set; }
	}
}
