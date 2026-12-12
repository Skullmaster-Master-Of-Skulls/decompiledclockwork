using System;
using System.ComponentModel;
using System.Configuration;

namespace System.Web.Services.Configuration
{
	/// <summary>Represents the SoapExtensionElement in the Web Services configuration file. This element adds a SOAP extension to run with all XML Web services within the scope of the configuration file. The class cannot be inherited.</summary>
	// Token: 0x02000018 RID: 24
	public sealed class SoapExtensionTypeElement : ConfigurationElement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Configuration.SoapExtensionTypeElement" /> class.</summary>
		// Token: 0x0600006D RID: 109 RVA: 0x00002E60 File Offset: 0x00001060
		public SoapExtensionTypeElement()
		{
			this.properties.Add(this.group);
			this.properties.Add(this.priority);
			this.properties.Add(this.type);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Configuration.SoapExtensionTypeElement" /> class.</summary>
		/// <param name="type">Specifies the SOAP extension class to add.</param>
		/// <param name="priority">Indicates the relative order in which a SOAP extension runs when multiple SOAP extensions are specified. Within each group, the priority attribute distinguishes the overall relative priority of the SOAP extension. A lower priority number indicates a higher priority for the SOAP extension. The lowest possible value for the priority attribute is 1.</param>
		/// <param name="group">Along with priority, specifies the relative order in which a SOAP extension runs when multiple SOAP extensions are configured to run.</param>
		// Token: 0x0600006E RID: 110 RVA: 0x00002F31 File Offset: 0x00001131
		public SoapExtensionTypeElement(string type, int priority, PriorityGroup group)
			: this()
		{
			this.Type = Type.GetType(type, true, true);
			this.Priority = priority;
			this.Group = group;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Configuration.SoapExtensionTypeElement" /> class.</summary>
		/// <param name="type">Specifies the SOAP extension class to add.</param>
		/// <param name="priority">Indicates the relative order in which a SOAP extension runs when multiple SOAP extensions are specified.</param>
		/// <param name="group">Along with priority, specifies the relative order in which a SOAP extension runs when multiple SOAP extensions are configured to run.</param>
		// Token: 0x0600006F RID: 111 RVA: 0x00002F55 File Offset: 0x00001155
		public SoapExtensionTypeElement(Type type, int priority, PriorityGroup group)
			: this(type.AssemblyQualifiedName, priority, group)
		{
		}

		/// <summary>Gets or sets the relative order in which a SOAP extension runs when multiple SOAP extensions are configured to run.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Configuration.PriorityGroup" /> object whose value determines relative order in which a SOAP extension runs.</returns>
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000070 RID: 112 RVA: 0x00002F65 File Offset: 0x00001165
		// (set) Token: 0x06000071 RID: 113 RVA: 0x00002F78 File Offset: 0x00001178
		[ConfigurationProperty("group", IsKey = true, DefaultValue = PriorityGroup.Low)]
		public PriorityGroup Group
		{
			get
			{
				return (PriorityGroup)base[this.group];
			}
			set
			{
				if (Enum.IsDefined(typeof(PriorityGroup), value))
				{
					base[this.group] = value;
					return;
				}
				throw new ArgumentException(Res.GetString("Invalid_priority_group_value"), "value");
			}
		}

		/// <summary>Gets or sets the value that indicates the relative order in which a SOAP extension runs when multiple SOAP extensions are specified.</summary>
		/// <returns>A <see cref="T:System.Int32" /> whose value determines relative order in which a SOAP extension runs.</returns>
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000072 RID: 114 RVA: 0x00002FB8 File Offset: 0x000011B8
		// (set) Token: 0x06000073 RID: 115 RVA: 0x00002FCB File Offset: 0x000011CB
		[ConfigurationProperty("priority", IsKey = true, DefaultValue = 0)]
		[IntegerValidator(MinValue = 0)]
		public int Priority
		{
			get
			{
				return (int)base[this.priority];
			}
			set
			{
				base[this.priority] = value;
			}
		}

		/// <summary>Gets or sets the SOAP extension class to add to the SoapExtensionType element of the Web Services configuration file.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains the type name of the SoapExtensionType element.</returns>
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00002FDF File Offset: 0x000011DF
		// (set) Token: 0x06000075 RID: 117 RVA: 0x00002FF2 File Offset: 0x000011F2
		[ConfigurationProperty("type", IsKey = true)]
		[TypeConverter(typeof(TypeTypeConverter))]
		public Type Type
		{
			get
			{
				return (Type)base[this.type];
			}
			set
			{
				base[this.type] = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000076 RID: 118 RVA: 0x00003001 File Offset: 0x00001201
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x04000205 RID: 517
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04000206 RID: 518
		private readonly ConfigurationProperty group = new ConfigurationProperty("group", typeof(PriorityGroup), PriorityGroup.Low, new EnumConverter(typeof(PriorityGroup)), null, ConfigurationPropertyOptions.IsKey);

		// Token: 0x04000207 RID: 519
		private readonly ConfigurationProperty priority = new ConfigurationProperty("priority", typeof(int), 0, null, new IntegerValidator(0, int.MaxValue), ConfigurationPropertyOptions.IsKey);

		// Token: 0x04000208 RID: 520
		private readonly ConfigurationProperty type = new ConfigurationProperty("type", typeof(Type), null, new TypeTypeConverter(), null, ConfigurationPropertyOptions.IsKey);
	}
}
