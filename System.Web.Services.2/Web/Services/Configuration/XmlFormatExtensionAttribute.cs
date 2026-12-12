using System;

namespace System.Web.Services.Configuration
{
	/// <summary>Specifies that a service description format extension runs at one or more extension points. This class cannot be inherited.</summary>
	// Token: 0x02000026 RID: 38
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class XmlFormatExtensionAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Configuration.XmlFormatExtensionAttribute" /> class.</summary>
		// Token: 0x06000107 RID: 263 RVA: 0x000028E7 File Offset: 0x00000AE7
		public XmlFormatExtensionAttribute()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Configuration.XmlFormatExtensionAttribute" /> class that specifies the XML element and namespace to add when running at the specified extension point.</summary>
		/// <param name="elementName">The XML element added to the service description by the service description format extension.</param>
		/// <param name="ns">The XML namespace for the XML element added to the service description by the service description format extension.</param>
		/// <param name="extensionPoint1">The extension point at which to run the service description format extension.</param>
		// Token: 0x06000108 RID: 264 RVA: 0x00004D89 File Offset: 0x00002F89
		public XmlFormatExtensionAttribute(string elementName, string ns, Type extensionPoint1)
			: this(elementName, ns, new Type[] { extensionPoint1 })
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Configuration.XmlFormatExtensionAttribute" /> class that specifies the XML element and namespace to add when running at the specified extension points.</summary>
		/// <param name="elementName">The XML element added to the service description by the service description format extension.</param>
		/// <param name="ns">The XML namespace for the XML element added to the service description by the service description format extension.</param>
		/// <param name="extensionPoint1">An extension point at which to run the service description format extension.</param>
		/// <param name="extensionPoint2">An extension point at which to run the service description format extension.</param>
		// Token: 0x06000109 RID: 265 RVA: 0x00004D9D File Offset: 0x00002F9D
		public XmlFormatExtensionAttribute(string elementName, string ns, Type extensionPoint1, Type extensionPoint2)
			: this(elementName, ns, new Type[] { extensionPoint1, extensionPoint2 })
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Configuration.XmlFormatExtensionAttribute" /> class that specifies the XML element and namespace to add when running at the specified extension points.</summary>
		/// <param name="elementName">The XML element added to the service description by the service description format extension.</param>
		/// <param name="ns">The XML namespace for the XML element added to the service description by the service description format extension.</param>
		/// <param name="extensionPoint1">An extension point at which to run the service description format extension.</param>
		/// <param name="extensionPoint2">An extension point at which to run the service description format extension.</param>
		/// <param name="extensionPoint3">An extension point at which to run the service description format extension.</param>
		// Token: 0x0600010A RID: 266 RVA: 0x00004DB6 File Offset: 0x00002FB6
		public XmlFormatExtensionAttribute(string elementName, string ns, Type extensionPoint1, Type extensionPoint2, Type extensionPoint3)
			: this(elementName, ns, new Type[] { extensionPoint1, extensionPoint2, extensionPoint3 })
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Configuration.XmlFormatExtensionAttribute" /> class that specifies the XML element and namespace to add when running at the specified extension points.</summary>
		/// <param name="elementName">The XML element added to the service description by the service description format extension.</param>
		/// <param name="ns">The XML namespace for the XML element added to the service description by the service description format extension.</param>
		/// <param name="extensionPoint1">An extension point at which to run the service description format extension.</param>
		/// <param name="extensionPoint2">An extension point at which to run the service description format extension.</param>
		/// <param name="extensionPoint3">An extension point at which to run the service description format extension.</param>
		/// <param name="extensionPoint4">An extension point at which to run the service description format extension. </param>
		// Token: 0x0600010B RID: 267 RVA: 0x00004DD4 File Offset: 0x00002FD4
		public XmlFormatExtensionAttribute(string elementName, string ns, Type extensionPoint1, Type extensionPoint2, Type extensionPoint3, Type extensionPoint4)
			: this(elementName, ns, new Type[] { extensionPoint1, extensionPoint2, extensionPoint3, extensionPoint4 })
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Configuration.XmlFormatExtensionAttribute" /> class that specifies the XML element and namespace to add when running at the specified extension points.</summary>
		/// <param name="elementName">The XML element added to the service description by the service description format extension. </param>
		/// <param name="ns">The XML namespace for the XML element added to the service description by the service description format extension. </param>
		/// <param name="extensionPoints">An array of extension points at which to run the service description format extension. </param>
		// Token: 0x0600010C RID: 268 RVA: 0x00004DF7 File Offset: 0x00002FF7
		public XmlFormatExtensionAttribute(string elementName, string ns, Type[] extensionPoints)
		{
			this.name = elementName;
			this.ns = ns;
			this.types = extensionPoints;
		}

		/// <summary>The stages at which the service description format extension is to run.</summary>
		/// <returns>An array of <see cref="T:System.Type" /> that specifies the stage at which the service description format extension is to run.</returns>
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600010D RID: 269 RVA: 0x00004E14 File Offset: 0x00003014
		// (set) Token: 0x0600010E RID: 270 RVA: 0x00004E2B File Offset: 0x0000302B
		public Type[] ExtensionPoints
		{
			get
			{
				if (this.types != null)
				{
					return this.types;
				}
				return new Type[0];
			}
			set
			{
				this.types = value;
			}
		}

		/// <summary>Gets or sets the XML namespace for the XML element added to the service description by the service description format extension.</summary>
		/// <returns>The XML namespace for the XML element added to the service description by the service description format extension.</returns>
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600010F RID: 271 RVA: 0x00004E34 File Offset: 0x00003034
		// (set) Token: 0x06000110 RID: 272 RVA: 0x00004E4A File Offset: 0x0000304A
		public string Namespace
		{
			get
			{
				if (this.ns != null)
				{
					return this.ns;
				}
				return string.Empty;
			}
			set
			{
				this.ns = value;
			}
		}

		/// <summary>Gets or sets the XML element added to the service description by the service description format extension.</summary>
		/// <returns>The XML element added to the service description by the service description format extension.</returns>
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000111 RID: 273 RVA: 0x00004E53 File Offset: 0x00003053
		// (set) Token: 0x06000112 RID: 274 RVA: 0x00004E69 File Offset: 0x00003069
		public string ElementName
		{
			get
			{
				if (this.name != null)
				{
					return this.name;
				}
				return string.Empty;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x04000239 RID: 569
		private Type[] types;

		// Token: 0x0400023A RID: 570
		private string name;

		// Token: 0x0400023B RID: 571
		private string ns;
	}
}
