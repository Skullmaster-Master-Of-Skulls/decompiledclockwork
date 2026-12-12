using System;

namespace System.Web.Services.Configuration
{
	/// <summary>Specifies the XML namespace and XML namespace prefix to use for a service description format extension within a service description. This class cannot be inherited.</summary>
	// Token: 0x02000028 RID: 40
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
	public sealed class XmlFormatExtensionPrefixAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Configuration.XmlFormatExtensionPrefixAttribute" /> class.</summary>
		// Token: 0x06000118 RID: 280 RVA: 0x000028E7 File Offset: 0x00000AE7
		public XmlFormatExtensionPrefixAttribute()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Configuration.XmlFormatExtensionPrefixAttribute" /> class, setting the XML namespace and XML namespace prefix for a service description format extension.</summary>
		/// <param name="prefix">The XML namespace prefix associated with a service description format extension.</param>
		/// <param name="ns">The XML namespace associated with a service description format extension.</param>
		// Token: 0x06000119 RID: 281 RVA: 0x00004EB8 File Offset: 0x000030B8
		public XmlFormatExtensionPrefixAttribute(string prefix, string ns)
		{
			this.prefix = prefix;
			this.ns = ns;
		}

		/// <summary>Gets or sets the XML namespace prefix associated with a service description format extension.</summary>
		/// <returns>The XML namespace prefix associated with a service description format extension.</returns>
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600011A RID: 282 RVA: 0x00004ECE File Offset: 0x000030CE
		// (set) Token: 0x0600011B RID: 283 RVA: 0x00004EE4 File Offset: 0x000030E4
		public string Prefix
		{
			get
			{
				if (this.prefix != null)
				{
					return this.prefix;
				}
				return string.Empty;
			}
			set
			{
				this.prefix = value;
			}
		}

		/// <summary>Gets or sets the XML namespace associated with a service description format extension.</summary>
		/// <returns>The XML namespace associated with a service description format extension.</returns>
		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600011C RID: 284 RVA: 0x00004EED File Offset: 0x000030ED
		// (set) Token: 0x0600011D RID: 285 RVA: 0x00004F03 File Offset: 0x00003103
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

		// Token: 0x0400023E RID: 574
		private string prefix;

		// Token: 0x0400023F RID: 575
		private string ns;
	}
}
