using System;
using System.ComponentModel;
using System.Configuration;
using System.Globalization;

namespace System.Xml.Serialization.Configuration
{
	/// <summary>Handles the configuration for the <see cref="T:System.Xml.Serialization.XmlSchemaImporter" /> class. This class cannot be inherited.</summary>
	// Token: 0x020001CE RID: 462
	public sealed class SchemaImporterExtensionElement : ConfigurationElement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.Configuration.SchemaImporterExtensionElement" /> class.</summary>
		// Token: 0x06001F51 RID: 8017 RVA: 0x000AA2FC File Offset: 0x000A84FC
		public SchemaImporterExtensionElement()
		{
			this.properties.Add(this.name);
			this.properties.Add(this.type);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.Configuration.SchemaImporterExtensionElement" /> class and specifies the name and type of the extension.</summary>
		/// <param name="name">The name of the new extension. The name must be unique.</param>
		/// <param name="type">The type of the new extension, specified as a string.</param>
		// Token: 0x06001F52 RID: 8018 RVA: 0x000AA37A File Offset: 0x000A857A
		public SchemaImporterExtensionElement(string name, string type)
			: this()
		{
			this.Name = name;
			base[this.type] = new SchemaImporterExtensionElement.TypeAndName(type);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.Configuration.SchemaImporterExtensionElement" /> class using the specified name and type.</summary>
		/// <param name="name">The name of the new extension. The name must be unique.</param>
		/// <param name="type">The <see cref="T:System.Type" /> of the new extension.</param>
		// Token: 0x06001F53 RID: 8019 RVA: 0x000AA39B File Offset: 0x000A859B
		public SchemaImporterExtensionElement(string name, Type type)
			: this()
		{
			this.Name = name;
			this.Type = type;
		}

		/// <summary>Gets or sets the name of the extension.</summary>
		/// <returns>The name of the extension.</returns>
		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x06001F54 RID: 8020 RVA: 0x000AA3B1 File Offset: 0x000A85B1
		// (set) Token: 0x06001F55 RID: 8021 RVA: 0x000AA3C4 File Offset: 0x000A85C4
		[ConfigurationProperty("name", IsRequired = true, IsKey = true)]
		public string Name
		{
			get
			{
				return (string)base[this.name];
			}
			set
			{
				base[this.name] = value;
			}
		}

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x06001F56 RID: 8022 RVA: 0x000AA3D3 File Offset: 0x000A85D3
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		/// <summary>Gets or sets the type of the extension.</summary>
		/// <returns>A type of the extension.</returns>
		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x06001F57 RID: 8023 RVA: 0x000AA3DB File Offset: 0x000A85DB
		// (set) Token: 0x06001F58 RID: 8024 RVA: 0x000AA3F3 File Offset: 0x000A85F3
		[ConfigurationProperty("type", IsRequired = true, IsKey = false)]
		[TypeConverter(typeof(SchemaImporterExtensionElement.TypeTypeConverter))]
		public Type Type
		{
			get
			{
				return ((SchemaImporterExtensionElement.TypeAndName)base[this.type]).type;
			}
			set
			{
				base[this.type] = new SchemaImporterExtensionElement.TypeAndName(value);
			}
		}

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x06001F59 RID: 8025 RVA: 0x000AA407 File Offset: 0x000A8607
		internal string Key
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x04000D3C RID: 3388
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04000D3D RID: 3389
		private readonly ConfigurationProperty name = new ConfigurationProperty("name", typeof(string), null, ConfigurationPropertyOptions.IsKey);

		// Token: 0x04000D3E RID: 3390
		private readonly ConfigurationProperty type = new ConfigurationProperty("type", typeof(Type), null, new SchemaImporterExtensionElement.TypeTypeConverter(), null, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x02000489 RID: 1161
		private class TypeAndName
		{
			// Token: 0x06003112 RID: 12562 RVA: 0x0011DFA8 File Offset: 0x0011C1A8
			public TypeAndName(string name)
			{
				this.type = Type.GetType(name, true, true);
				this.name = name;
			}

			// Token: 0x06003113 RID: 12563 RVA: 0x0011DFC5 File Offset: 0x0011C1C5
			public TypeAndName(Type type)
			{
				this.type = type;
			}

			// Token: 0x06003114 RID: 12564 RVA: 0x0011DFD4 File Offset: 0x0011C1D4
			public override int GetHashCode()
			{
				return this.type.GetHashCode();
			}

			// Token: 0x06003115 RID: 12565 RVA: 0x0011DFE1 File Offset: 0x0011C1E1
			public override bool Equals(object comparand)
			{
				return this.type.Equals(((SchemaImporterExtensionElement.TypeAndName)comparand).type);
			}

			// Token: 0x04001E0B RID: 7691
			public readonly Type type;

			// Token: 0x04001E0C RID: 7692
			public readonly string name;
		}

		// Token: 0x0200048A RID: 1162
		private class TypeTypeConverter : TypeConverter
		{
			// Token: 0x06003116 RID: 12566 RVA: 0x0011DFF9 File Offset: 0x0011C1F9
			public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
			{
				return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
			}

			// Token: 0x06003117 RID: 12567 RVA: 0x0011E017 File Offset: 0x0011C217
			public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
			{
				if (value is string)
				{
					return new SchemaImporterExtensionElement.TypeAndName((string)value);
				}
				return base.ConvertFrom(context, culture, value);
			}

			// Token: 0x06003118 RID: 12568 RVA: 0x0011E038 File Offset: 0x0011C238
			public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
			{
				if (!(destinationType == typeof(string)))
				{
					return base.ConvertTo(context, culture, value, destinationType);
				}
				SchemaImporterExtensionElement.TypeAndName typeAndName = (SchemaImporterExtensionElement.TypeAndName)value;
				if (typeAndName.name != null)
				{
					return typeAndName.name;
				}
				return typeAndName.type.AssemblyQualifiedName;
			}
		}
	}
}
