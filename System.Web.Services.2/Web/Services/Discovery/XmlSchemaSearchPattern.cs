using System;

namespace System.Web.Services.Discovery
{
	/// <summary>Obtains the file locations of XML Schema documents for use in populating a Web services discovery document. This class cannot be inherited.</summary>
	// Token: 0x020000C2 RID: 194
	public sealed class XmlSchemaSearchPattern : DiscoverySearchPattern
	{
		/// <summary>Gets the file name pattern to use as a search target.</summary>
		/// <returns>The literal string "*.xsd".</returns>
		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x060006BD RID: 1725 RVA: 0x00036514 File Offset: 0x00034714
		public override string Pattern
		{
			get
			{
				return "*.xsd";
			}
		}

		/// <summary>Returns the <see cref="T:System.Web.Services.Discovery.SchemaReference" /> object for a given discovery document.</summary>
		/// <param name="filename">The file system path of the XML Schema document.</param>
		/// <returns>A <see cref="T:System.Web.Services.Discovery.SchemaReference" /> object that specifies the file name for an XML Schema document.</returns>
		// Token: 0x060006BE RID: 1726 RVA: 0x0003651B File Offset: 0x0003471B
		public override DiscoveryReference GetDiscoveryReference(string filename)
		{
			return new SchemaReference(filename);
		}
	}
}
