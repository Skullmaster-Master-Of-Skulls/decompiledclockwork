using System;
using System.Web.Services.Configuration;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Represents an extensibility element added to a <see cref="T:System.Web.Services.Description.MimeMultipartRelatedBinding" />, specifying the concrete MIME type for the <see cref="T:System.Web.Services.Description.MessagePart" /> to which the <see langword="MimePart" /> applies. This class cannot be inherited.</summary>
	// Token: 0x02000039 RID: 57
	[XmlFormatExtensionPoint("Extensions")]
	public sealed class MimePart : ServiceDescriptionFormatExtension
	{
		/// <summary>Gets the collection of MIME extensibility elements for the part of the <see cref="T:System.Web.Services.Description.MimeMultipartRelatedBinding" /> of which the <see cref="T:System.Web.Services.Description.MimePart" /> is a member.</summary>
		/// <returns>A collection of service description format extension.</returns>
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600017D RID: 381 RVA: 0x00006EDB File Offset: 0x000050DB
		[XmlIgnore]
		public ServiceDescriptionFormatExtensionCollection Extensions
		{
			get
			{
				if (this.extensions == null)
				{
					this.extensions = new ServiceDescriptionFormatExtensionCollection(this);
				}
				return this.extensions;
			}
		}

		// Token: 0x0400025C RID: 604
		private ServiceDescriptionFormatExtensionCollection extensions;
	}
}
