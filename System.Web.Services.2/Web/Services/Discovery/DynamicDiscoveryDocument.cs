using System;
using System.IO;
using System.Text;
using System.Xml.Serialization;

namespace System.Web.Services.Discovery
{
	/// <summary>Represents an XML document that specifies a list of file system directory paths that should not be searched for references to add to a Web services discovery document.</summary>
	// Token: 0x020000B9 RID: 185
	[XmlRoot("dynamicDiscovery", Namespace = "urn:schemas-dynamicdiscovery:disco.2000-03-17")]
	public sealed class DynamicDiscoveryDocument
	{
		/// <summary>Gets or sets the file-system directory paths that should not be searched for references to add to a discovery document.</summary>
		/// <returns>An array of <see cref="T:System.Web.Services.Discovery.ExcludePathInfo" /> objects.</returns>
		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x00035539 File Offset: 0x00033739
		// (set) Token: 0x06000689 RID: 1673 RVA: 0x00035541 File Offset: 0x00033741
		[XmlElement("exclude", typeof(ExcludePathInfo))]
		public ExcludePathInfo[] ExcludePaths
		{
			get
			{
				return this.excludePaths;
			}
			set
			{
				if (value == null)
				{
					value = new ExcludePathInfo[0];
				}
				this.excludePaths = value;
			}
		}

		/// <summary>Serializes a <see cref="T:System.Web.Services.Discovery.DynamicDiscoveryDocument" /> instance into an XML document specified as an output stream.</summary>
		/// <param name="stream">A <see cref="T:System.IO.Stream" /> object to which the XML dynamic discovery document is serialized.</param>
		// Token: 0x0600068A RID: 1674 RVA: 0x00035558 File Offset: 0x00033758
		public void Write(Stream stream)
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(DynamicDiscoveryDocument));
			xmlSerializer.Serialize(new StreamWriter(stream, new UTF8Encoding(false)), this);
		}

		/// <summary>Deserializes an XML document into a <see cref="T:System.Web.Services.Discovery.DynamicDiscoveryDocument" /> instance.</summary>
		/// <param name="stream">A <see cref="T:System.IO.Stream" /> object from which the XML dynamic discovery document is deserialized.</param>
		/// <returns>The <see cref="T:System.Web.Services.Discovery.DynamicDiscoveryDocument" /> that was loaded.</returns>
		// Token: 0x0600068B RID: 1675 RVA: 0x00035588 File Offset: 0x00033788
		public static DynamicDiscoveryDocument Load(Stream stream)
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(DynamicDiscoveryDocument));
			return (DynamicDiscoveryDocument)xmlSerializer.Deserialize(stream);
		}

		// Token: 0x04000495 RID: 1173
		private ExcludePathInfo[] excludePaths = new ExcludePathInfo[0];

		/// <summary>Contains the dynamic discovery document namespace "urn:schemas-dynamicdiscovery:disco.2000-03-17". This field is constant.</summary>
		// Token: 0x04000496 RID: 1174
		public const string Namespace = "urn:schemas-dynamicdiscovery:disco.2000-03-17";
	}
}
