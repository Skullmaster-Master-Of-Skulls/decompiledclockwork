using System;
using System.Configuration;

namespace System.Web.Services.Configuration
{
	/// <summary>Represents a <see langword="protocol" /> element in the Web Services configuration file. The class cannot be inherited.</summary>
	// Token: 0x02000021 RID: 33
	public sealed class ProtocolElement : ConfigurationElement
	{
		/// <summary>Creates an instance of this class.</summary>
		// Token: 0x060000DB RID: 219 RVA: 0x00004960 File Offset: 0x00002B60
		public ProtocolElement()
		{
			this.properties.Add(this.name);
		}

		/// <summary>Creates an instance of this class, and initializes the <see cref="P:System.Web.Services.Configuration.ProtocolElement.Name" /> property.</summary>
		/// <param name="protocol">The value to initialize <see cref="P:System.Web.Services.Configuration.ProtocolElement.Name" />.</param>
		// Token: 0x060000DC RID: 220 RVA: 0x000049B0 File Offset: 0x00002BB0
		public ProtocolElement(WebServiceProtocols protocol)
			: this()
		{
			this.Name = protocol;
		}

		/// <summary>Gets or sets the protocol name.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Configuration.WebServiceProtocols" /> object that represents the protocol name.</returns>
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000DD RID: 221 RVA: 0x000049BF File Offset: 0x00002BBF
		// (set) Token: 0x060000DE RID: 222 RVA: 0x000049D2 File Offset: 0x00002BD2
		[ConfigurationProperty("name", IsKey = true, DefaultValue = WebServiceProtocols.Unknown)]
		public WebServiceProtocols Name
		{
			get
			{
				return (WebServiceProtocols)base[this.name];
			}
			set
			{
				if (!this.IsValidProtocolsValue(value))
				{
					value = WebServiceProtocols.Unknown;
				}
				base[this.name] = value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000DF RID: 223 RVA: 0x000049F2 File Offset: 0x00002BF2
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x000049FA File Offset: 0x00002BFA
		private bool IsValidProtocolsValue(WebServiceProtocols value)
		{
			return Enum.IsDefined(typeof(WebServiceProtocols), value);
		}

		// Token: 0x0400022C RID: 556
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x0400022D RID: 557
		private readonly ConfigurationProperty name = new ConfigurationProperty("name", typeof(WebServiceProtocols), WebServiceProtocols.Unknown, ConfigurationPropertyOptions.IsKey);
	}
}
