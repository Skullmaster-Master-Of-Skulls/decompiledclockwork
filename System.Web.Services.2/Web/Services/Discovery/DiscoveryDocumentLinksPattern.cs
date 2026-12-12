using System;

namespace System.Web.Services.Discovery
{
	/// <summary>Obtains the file locations of Web services discovery documents for use in populating another Web services discovery document.</summary>
	// Token: 0x020000AE RID: 174
	public class DiscoveryDocumentLinksPattern : DiscoverySearchPattern
	{
		/// <summary>Gets the file-name pattern to use as a search target.</summary>
		/// <returns>The literal string "*.disco".</returns>
		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x0600062E RID: 1582 RVA: 0x0003371A File Offset: 0x0003191A
		public override string Pattern
		{
			get
			{
				return "*.disco";
			}
		}

		/// <summary>Returns the <see cref="T:System.Web.Services.Discovery.DiscoveryDocumentReference" /> object for a given discovery document.</summary>
		/// <param name="filename">The file-system path of the discovery document.</param>
		/// <returns>A <see cref="T:System.Web.Services.Discovery.DiscoveryDocumentReference" /> object that specifies the location of a .vsdisco file.</returns>
		// Token: 0x0600062F RID: 1583 RVA: 0x00033721 File Offset: 0x00031921
		public override DiscoveryReference GetDiscoveryReference(string filename)
		{
			return new DiscoveryDocumentReference(filename);
		}
	}
}
