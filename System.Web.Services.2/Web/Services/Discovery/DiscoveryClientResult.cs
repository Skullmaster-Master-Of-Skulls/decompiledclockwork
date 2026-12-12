using System;
using System.Xml.Serialization;

namespace System.Web.Services.Discovery
{
	/// <summary>Represents the details of a discovery reference without the contents of the referenced document. This class cannot be inherited.</summary>
	// Token: 0x020000AA RID: 170
	public sealed class DiscoveryClientResult
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Discovery.DiscoveryClientResult" /> class.</summary>
		// Token: 0x0600060E RID: 1550 RVA: 0x000020FD File Offset: 0x000002FD
		public DiscoveryClientResult()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Discovery.DiscoveryClientResult" /> class and sets the <see cref="P:System.Web.Services.Discovery.DiscoveryClientResult.ReferenceTypeName" /> property to <paramref name="referenceType" />, the <see cref="P:System.Web.Services.Discovery.DiscoveryClientResult.Url" /> property to <paramref name="url" /> and the <see cref="P:System.Web.Services.Discovery.DiscoveryClientResult.Filename" /> property to <paramref name="filename" />.</summary>
		/// <param name="referenceType">Name of the class representing the type of reference in the discovery document. Sets the <see cref="P:System.Web.Services.Discovery.DiscoveryClientResult.ReferenceTypeName" /> property. </param>
		/// <param name="url">URL for the reference. Sets the <see cref="P:System.Web.Services.Discovery.DiscoveryClientResult.Url" /> property. </param>
		/// <param name="filename">Name of the file in which the reference was saved. Sets the <see cref="P:System.Web.Services.Discovery.DiscoveryClientResult.Filename" /> property. </param>
		// Token: 0x0600060F RID: 1551 RVA: 0x0003353B File Offset: 0x0003173B
		public DiscoveryClientResult(Type referenceType, string url, string filename)
		{
			this.referenceTypeName = ((referenceType == null) ? string.Empty : referenceType.FullName);
			this.url = url;
			this.filename = filename;
		}

		/// <summary>Name of the class representing the type of reference in the discovery document.</summary>
		/// <returns>Name of the class representing the type of a reference. Default value is <see langword="null" />.</returns>
		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x0003356D File Offset: 0x0003176D
		// (set) Token: 0x06000611 RID: 1553 RVA: 0x00033575 File Offset: 0x00031775
		[XmlAttribute("referenceType")]
		public string ReferenceTypeName
		{
			get
			{
				return this.referenceTypeName;
			}
			set
			{
				this.referenceTypeName = value;
			}
		}

		/// <summary>Gets or sets the URL for the reference.</summary>
		/// <returns>The URL of the reference.</returns>
		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000612 RID: 1554 RVA: 0x0003357E File Offset: 0x0003177E
		// (set) Token: 0x06000613 RID: 1555 RVA: 0x00033586 File Offset: 0x00031786
		[XmlAttribute("url")]
		public string Url
		{
			get
			{
				return this.url;
			}
			set
			{
				this.url = value;
			}
		}

		/// <summary>Gets or sets the name of the file in which the reference is saved.</summary>
		/// <returns>Name of the file in which the reference is saved.</returns>
		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000614 RID: 1556 RVA: 0x0003358F File Offset: 0x0003178F
		// (set) Token: 0x06000615 RID: 1557 RVA: 0x00033597 File Offset: 0x00031797
		[XmlAttribute("filename")]
		public string Filename
		{
			get
			{
				return this.filename;
			}
			set
			{
				this.filename = value;
			}
		}

		// Token: 0x04000471 RID: 1137
		private string referenceTypeName;

		// Token: 0x04000472 RID: 1138
		private string url;

		// Token: 0x04000473 RID: 1139
		private string filename;
	}
}
