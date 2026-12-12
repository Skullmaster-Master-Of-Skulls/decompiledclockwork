using System;
using System.Web.Services.Configuration;
using System.Xml;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Defines an individual endpoint contained in the XML Web service. This class cannot be inherited.</summary>
	// Token: 0x02000055 RID: 85
	[XmlFormatExtensionPoint("Extensions")]
	public sealed class Port : NamedItem
	{
		// Token: 0x06000292 RID: 658 RVA: 0x0000AA27 File Offset: 0x00008C27
		internal void SetParent(Service parent)
		{
			this.parent = parent;
		}

		/// <summary>Gets the <see cref="T:System.Web.Services.Description.Service" /> of which the <see cref="T:System.Web.Services.Description.Port" /> is a member.</summary>
		/// <returns>The <see cref="T:System.Web.Services.Description.Service" /> of which the <see cref="T:System.Web.Services.Description.Port" /> is a member.</returns>
		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000293 RID: 659 RVA: 0x0000AA30 File Offset: 0x00008C30
		public Service Service
		{
			get
			{
				return this.parent;
			}
		}

		/// <summary>Gets the collection of extensibility elements associated with the <see cref="T:System.Web.Services.Description.Port" />.</summary>
		/// <returns>The collection of extensibility elements associated with the port.</returns>
		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000294 RID: 660 RVA: 0x0000AA38 File Offset: 0x00008C38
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

		/// <summary>Gets or sets the value of the XML <see langword="&lt;binding&gt;" /> attribute of the <see cref="T:System.Web.Services.Description.Port" />.</summary>
		/// <returns>The value of the XML binding.</returns>
		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000295 RID: 661 RVA: 0x0000AA54 File Offset: 0x00008C54
		// (set) Token: 0x06000296 RID: 662 RVA: 0x0000AA5C File Offset: 0x00008C5C
		[XmlAttribute("binding")]
		public XmlQualifiedName Binding
		{
			get
			{
				return this.binding;
			}
			set
			{
				this.binding = value;
			}
		}

		// Token: 0x040002BC RID: 700
		private ServiceDescriptionFormatExtensionCollection extensions;

		// Token: 0x040002BD RID: 701
		private XmlQualifiedName binding = XmlQualifiedName.Empty;

		// Token: 0x040002BE RID: 702
		private Service parent;
	}
}
