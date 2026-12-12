using System;

namespace System.Web.Services.Discovery
{
	/// <summary>Obtains the file locations of Web services discovery documents for use in populating another Web services discovery document. This class cannot be inherited.</summary>
	// Token: 0x020000B0 RID: 176
	public sealed class DiscoveryDocumentSearchPattern : DiscoverySearchPattern
	{
		/// <summary>Gets the file name pattern to use as a search target.</summary>
		/// <returns>The literal string "*.vsdisco".</returns>
		// Token: 0x170001AB RID: 427
		// (get) Token: 0x0600063F RID: 1599 RVA: 0x00033D74 File Offset: 0x00031F74
		public override string Pattern
		{
			get
			{
				return "*.vsdisco";
			}
		}

		/// <summary>Returns the <see cref="T:System.Web.Services.Discovery.DiscoveryDocumentReference" /> object for a given discovery document.</summary>
		/// <param name="filename">The file system path of the discovery document.</param>
		/// <returns>A <see cref="T:System.Web.Services.Discovery.DiscoveryDocumentReference" /> object that specifies the location of a .vsdisco file.</returns>
		// Token: 0x06000640 RID: 1600 RVA: 0x00033721 File Offset: 0x00031921
		public override DiscoveryReference GetDiscoveryReference(string filename)
		{
			return new DiscoveryDocumentReference(filename);
		}
	}
}
