using System;
using System.Web.Services.Configuration;
using System.Xml;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Represents the messages to be broken up into their logical units with specific abstract information for each part. This class cannot be inherited.</summary>
	// Token: 0x02000064 RID: 100
	[XmlFormatExtensionPoint("Extensions")]
	public sealed class MessagePart : NamedItem
	{
		// Token: 0x060002D9 RID: 729 RVA: 0x0000B06D File Offset: 0x0000926D
		internal void SetParent(Message parent)
		{
			this.parent = parent;
		}

		/// <summary>Gets the <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" /> associated with this <see cref="T:System.Web.Services.Description.MessagePart" />.</summary>
		/// <returns>The <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" /> associated with this <see cref="T:System.Web.Services.Description.MessagePart" />.</returns>
		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060002DA RID: 730 RVA: 0x0000B076 File Offset: 0x00009276
		[XmlIgnore]
		public override ServiceDescriptionFormatExtensionCollection Extensions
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

		/// <summary>Gets the <see cref="T:System.Web.Services.Description.Message" /> of which the <see cref="T:System.Web.Services.Description.MessagePart" /> is a member.</summary>
		/// <returns>The message of which the <see cref="T:System.Web.Services.Description.MessagePart" /> is a member.</returns>
		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060002DB RID: 731 RVA: 0x0000B092 File Offset: 0x00009292
		public Message Message
		{
			get
			{
				return this.parent;
			}
		}

		/// <summary>Gets or sets the name of the XML element that corresponds to the current <see cref="T:System.Web.Services.Description.MessagePart" />.</summary>
		/// <returns>The name of the XML element that corresponds to the current <see cref="T:System.Web.Services.Description.MessagePart" />.</returns>
		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060002DC RID: 732 RVA: 0x0000B09A File Offset: 0x0000929A
		// (set) Token: 0x060002DD RID: 733 RVA: 0x0000B0A2 File Offset: 0x000092A2
		[XmlAttribute("element")]
		public XmlQualifiedName Element
		{
			get
			{
				return this.element;
			}
			set
			{
				this.element = value;
			}
		}

		/// <summary>Gets or sets the XML data type of the <see cref="T:System.Web.Services.Description.MessagePart" />.</summary>
		/// <returns>An <see cref="T:System.Xml.XmlQualifiedName" />.</returns>
		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060002DE RID: 734 RVA: 0x0000B0AB File Offset: 0x000092AB
		// (set) Token: 0x060002DF RID: 735 RVA: 0x0000B0C1 File Offset: 0x000092C1
		[XmlAttribute("type")]
		public XmlQualifiedName Type
		{
			get
			{
				if (this.type == null)
				{
					return XmlQualifiedName.Empty;
				}
				return this.type;
			}
			set
			{
				this.type = value;
			}
		}

		// Token: 0x040002DF RID: 735
		private XmlQualifiedName type = XmlQualifiedName.Empty;

		// Token: 0x040002E0 RID: 736
		private XmlQualifiedName element = XmlQualifiedName.Empty;

		// Token: 0x040002E1 RID: 737
		private Message parent;

		// Token: 0x040002E2 RID: 738
		private ServiceDescriptionFormatExtensionCollection extensions;
	}
}
