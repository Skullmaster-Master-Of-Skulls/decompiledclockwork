using System;
using System.Web.Services.Configuration;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Represents an extensibility element added to an <see cref="T:System.Web.Services.Description.InputBinding" />, an <see cref="T:System.Web.Services.Description.OutputBinding" />, or a <see cref="T:System.Web.Services.Description.MimePart" />, specifying the text patterns for which to search the HTTP transmission. This class cannot be inherited.</summary>
	// Token: 0x0200003D RID: 61
	[XmlFormatExtension("text", "http://microsoft.com/wsdl/mime/textMatching/", typeof(InputBinding), typeof(OutputBinding), typeof(MimePart))]
	[XmlFormatExtensionPrefix("tm", "http://microsoft.com/wsdl/mime/textMatching/")]
	public sealed class MimeTextBinding : ServiceDescriptionFormatExtension
	{
		/// <summary>Gets the collection of MIME text patterns for which the HTTP transmission is searched.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Description.MimeTextMatchCollection" /> representing the MIME text patterns to search for.</returns>
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600018D RID: 397 RVA: 0x00006FA3 File Offset: 0x000051A3
		[XmlElement("match", typeof(MimeTextMatch))]
		public MimeTextMatchCollection Matches
		{
			get
			{
				return this.matches;
			}
		}

		// Token: 0x0400025F RID: 607
		private MimeTextMatchCollection matches = new MimeTextMatchCollection();

		/// <summary>Specifies the URI for the XML namespace of the <see cref="T:System.Web.Services.Description.MimeTextBinding" /> class. This field is constant.</summary>
		// Token: 0x04000260 RID: 608
		public const string Namespace = "http://microsoft.com/wsdl/mime/textMatching/";
	}
}
