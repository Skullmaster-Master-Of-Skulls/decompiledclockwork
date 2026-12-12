using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Defines the ASP.NET event mapping settings for event providers. This class cannot be inherited.</summary>
	// Token: 0x020006D4 RID: 1748
	public sealed class EventMappingSettings : ConfigurationElement
	{
		// Token: 0x170017F8 RID: 6136
		// (get) Token: 0x0600540F RID: 21519 RVA: 0x00126C73 File Offset: 0x00124E73
		// (set) Token: 0x06005410 RID: 21520 RVA: 0x00126C7B File Offset: 0x00124E7B
		internal Type RealType
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x06005411 RID: 21521 RVA: 0x00126C84 File Offset: 0x00124E84
		static EventMappingSettings()
		{
			EventMappingSettings._properties.Add(EventMappingSettings._propName);
			EventMappingSettings._properties.Add(EventMappingSettings._propType);
			EventMappingSettings._properties.Add(EventMappingSettings._propStartEventCode);
			EventMappingSettings._properties.Add(EventMappingSettings._propEndEventCode);
		}

		// Token: 0x06005412 RID: 21522 RVA: 0x00117A5A File Offset: 0x00115C5A
		internal EventMappingSettings()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.BufferModeSettings" /> class using the specified values.</summary>
		/// <param name="name">The name of the <see cref="T:System.Web.Configuration.EventMappingSettings" /> object being created.</param>
		/// <param name="type">The fully qualified type of the event class to use.</param>
		/// <param name="startEventCode">The starting event code range.</param>
		/// <param name="endEventCode">The ending event code range.</param>
		// Token: 0x06005413 RID: 21523 RVA: 0x00126D68 File Offset: 0x00124F68
		public EventMappingSettings(string name, string type, int startEventCode, int endEventCode)
			: this()
		{
			this.Name = name;
			this.Type = type;
			this.StartEventCode = startEventCode;
			this.EndEventCode = endEventCode;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.EventMappingSettings" /> class using the specified name and type.</summary>
		/// <param name="name">The name of the <see cref="T:System.Web.Configuration.EventMappingSettings" /> object being created.</param>
		/// <param name="type">The fully qualified type of the event class to use.</param>
		// Token: 0x06005414 RID: 21524 RVA: 0x00126D8D File Offset: 0x00124F8D
		public EventMappingSettings(string name, string type)
			: this()
		{
			this.Name = name;
			this.Type = type;
		}

		// Token: 0x170017F9 RID: 6137
		// (get) Token: 0x06005415 RID: 21525 RVA: 0x00126DA3 File Offset: 0x00124FA3
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return EventMappingSettings._properties;
			}
		}

		/// <summary>Gets or sets the name of the <see cref="T:System.Web.Configuration.EventMappingSettings" /> object.</summary>
		/// <returns>The name of the <see cref="T:System.Web.Configuration.EventMappingSettings" /> object. The default is an empty string ("").</returns>
		// Token: 0x170017FA RID: 6138
		// (get) Token: 0x06005416 RID: 21526 RVA: 0x00126DAA File Offset: 0x00124FAA
		// (set) Token: 0x06005417 RID: 21527 RVA: 0x00126DBC File Offset: 0x00124FBC
		[ConfigurationProperty("name", IsRequired = true, IsKey = true, DefaultValue = "")]
		public string Name
		{
			get
			{
				return (string)base[EventMappingSettings._propName];
			}
			set
			{
				base[EventMappingSettings._propName] = value;
			}
		}

		/// <summary>Gets or sets a custom event type.</summary>
		/// <returns>A valid type reference or an empty string (""). The default is an empty string.</returns>
		// Token: 0x170017FB RID: 6139
		// (get) Token: 0x06005418 RID: 21528 RVA: 0x00126DCA File Offset: 0x00124FCA
		// (set) Token: 0x06005419 RID: 21529 RVA: 0x00126DDC File Offset: 0x00124FDC
		[ConfigurationProperty("type", IsRequired = true, DefaultValue = "")]
		public string Type
		{
			get
			{
				return (string)base[EventMappingSettings._propType];
			}
			set
			{
				base[EventMappingSettings._propType] = value;
			}
		}

		/// <summary>Gets or sets the starting event code of the range.</summary>
		/// <returns>The starting event code of the range. The default is 0.</returns>
		// Token: 0x170017FC RID: 6140
		// (get) Token: 0x0600541A RID: 21530 RVA: 0x00126DEA File Offset: 0x00124FEA
		// (set) Token: 0x0600541B RID: 21531 RVA: 0x00126DFC File Offset: 0x00124FFC
		[ConfigurationProperty("startEventCode", DefaultValue = 0)]
		[IntegerValidator(MinValue = 0)]
		public int StartEventCode
		{
			get
			{
				return (int)base[EventMappingSettings._propStartEventCode];
			}
			set
			{
				base[EventMappingSettings._propStartEventCode] = value;
			}
		}

		/// <summary>Gets or sets the ending event code of the range.</summary>
		/// <returns>The ending event code of the range. The default is <see cref="F:System.Int32.MaxValue" />.</returns>
		// Token: 0x170017FD RID: 6141
		// (get) Token: 0x0600541C RID: 21532 RVA: 0x00126E0F File Offset: 0x0012500F
		// (set) Token: 0x0600541D RID: 21533 RVA: 0x00126E21 File Offset: 0x00125021
		[ConfigurationProperty("endEventCode", DefaultValue = 2147483647)]
		[IntegerValidator(MinValue = 0)]
		public int EndEventCode
		{
			get
			{
				return (int)base[EventMappingSettings._propEndEventCode];
			}
			set
			{
				base[EventMappingSettings._propEndEventCode] = value;
			}
		}

		// Token: 0x04002C39 RID: 11321
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002C3A RID: 11322
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002C3B RID: 11323
		private static readonly ConfigurationProperty _propType = new ConfigurationProperty("type", typeof(string), string.Empty, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsTypeStringTransformationRequired);

		// Token: 0x04002C3C RID: 11324
		private static readonly ConfigurationProperty _propStartEventCode = new ConfigurationProperty("startEventCode", typeof(int), 0, null, StdValidatorsAndConverters.PositiveIntegerValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002C3D RID: 11325
		private static readonly ConfigurationProperty _propEndEventCode = new ConfigurationProperty("endEventCode", typeof(int), int.MaxValue, null, StdValidatorsAndConverters.PositiveIntegerValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002C3E RID: 11326
		private Type _type;
	}
}
