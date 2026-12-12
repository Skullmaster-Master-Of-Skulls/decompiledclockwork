using System;
using System.ComponentModel;
using System.Configuration;
using System.Globalization;

namespace System.Net.Configuration
{
	/// <summary>Represents a URI prefix and the associated class that handles creating Web requests for the prefix. This class cannot be inherited.</summary>
	// Token: 0x0200034A RID: 842
	public sealed class WebRequestModuleElement : ConfigurationElement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.WebRequestModuleElement" /> class.</summary>
		// Token: 0x06001E23 RID: 7715 RVA: 0x0008D710 File Offset: 0x0008B910
		public WebRequestModuleElement()
		{
			this.properties.Add(this.prefix);
			this.properties.Add(this.type);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.WebRequestModuleElement" /> class using the specified URI prefix and type information.</summary>
		/// <param name="prefix">A string containing a URI prefix.</param>
		/// <param name="type">A string containing the type and assembly information for the class that handles creating requests for resources that use the <paramref name="prefix" /> URI prefix.</param>
		// Token: 0x06001E24 RID: 7716 RVA: 0x0008D78E File Offset: 0x0008B98E
		public WebRequestModuleElement(string prefix, string type)
			: this()
		{
			this.Prefix = prefix;
			base[this.type] = new WebRequestModuleElement.TypeAndName(type);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.WebRequestModuleElement" /> class using the specified URI prefix and type identifier.</summary>
		/// <param name="prefix">A string containing a URI prefix.</param>
		/// <param name="type">A <see cref="T:System.Type" /> that identifies the class that handles creating requests for resources that use the <paramref name="prefix" /> URI prefix.</param>
		// Token: 0x06001E25 RID: 7717 RVA: 0x0008D7AF File Offset: 0x0008B9AF
		public WebRequestModuleElement(string prefix, Type type)
			: this()
		{
			this.Prefix = prefix;
			this.Type = type;
		}

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x06001E26 RID: 7718 RVA: 0x0008D7C5 File Offset: 0x0008B9C5
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		/// <summary>Gets or sets the URI prefix for the current Web request module.</summary>
		/// <returns>A string that contains a URI prefix.</returns>
		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x06001E27 RID: 7719 RVA: 0x0008D7CD File Offset: 0x0008B9CD
		// (set) Token: 0x06001E28 RID: 7720 RVA: 0x0008D7E0 File Offset: 0x0008B9E0
		[ConfigurationProperty("prefix", IsRequired = true, IsKey = true)]
		public string Prefix
		{
			get
			{
				return (string)base[this.prefix];
			}
			set
			{
				base[this.prefix] = value;
			}
		}

		/// <summary>Gets or sets a class that creates Web requests.</summary>
		/// <returns>A <see cref="T:System.Type" /> instance that identifies a Web request module.</returns>
		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x06001E29 RID: 7721 RVA: 0x0008D7F0 File Offset: 0x0008B9F0
		// (set) Token: 0x06001E2A RID: 7722 RVA: 0x0008D81A File Offset: 0x0008BA1A
		[ConfigurationProperty("type")]
		[TypeConverter(typeof(WebRequestModuleElement.TypeTypeConverter))]
		public Type Type
		{
			get
			{
				WebRequestModuleElement.TypeAndName typeAndName = (WebRequestModuleElement.TypeAndName)base[this.type];
				if (typeAndName != null)
				{
					return typeAndName.type;
				}
				return null;
			}
			set
			{
				base[this.type] = new WebRequestModuleElement.TypeAndName(value);
			}
		}

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x06001E2B RID: 7723 RVA: 0x0008D82E File Offset: 0x0008BA2E
		internal string Key
		{
			get
			{
				return this.Prefix;
			}
		}

		// Token: 0x04001CA0 RID: 7328
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001CA1 RID: 7329
		private readonly ConfigurationProperty prefix = new ConfigurationProperty("prefix", typeof(string), null, ConfigurationPropertyOptions.IsKey);

		// Token: 0x04001CA2 RID: 7330
		private readonly ConfigurationProperty type = new ConfigurationProperty("type", typeof(WebRequestModuleElement.TypeAndName), null, new WebRequestModuleElement.TypeTypeConverter(), null, ConfigurationPropertyOptions.None);

		// Token: 0x020007C6 RID: 1990
		private class TypeAndName
		{
			// Token: 0x06004368 RID: 17256 RVA: 0x0011C1D7 File Offset: 0x0011A3D7
			public TypeAndName(string name)
			{
				this.type = Type.GetType(name, true, true);
				this.name = name;
			}

			// Token: 0x06004369 RID: 17257 RVA: 0x0011C1F4 File Offset: 0x0011A3F4
			public TypeAndName(Type type)
			{
				this.type = type;
			}

			// Token: 0x0600436A RID: 17258 RVA: 0x0011C203 File Offset: 0x0011A403
			public override int GetHashCode()
			{
				return this.type.GetHashCode();
			}

			// Token: 0x0600436B RID: 17259 RVA: 0x0011C210 File Offset: 0x0011A410
			public override bool Equals(object comparand)
			{
				return this.type.Equals(((WebRequestModuleElement.TypeAndName)comparand).type);
			}

			// Token: 0x0400345A RID: 13402
			public readonly Type type;

			// Token: 0x0400345B RID: 13403
			public readonly string name;
		}

		// Token: 0x020007C7 RID: 1991
		private class TypeTypeConverter : TypeConverter
		{
			// Token: 0x0600436C RID: 17260 RVA: 0x0011C228 File Offset: 0x0011A428
			public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
			{
				return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
			}

			// Token: 0x0600436D RID: 17261 RVA: 0x0011C246 File Offset: 0x0011A446
			public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
			{
				if (value is string)
				{
					return new WebRequestModuleElement.TypeAndName((string)value);
				}
				return base.ConvertFrom(context, culture, value);
			}

			// Token: 0x0600436E RID: 17262 RVA: 0x0011C268 File Offset: 0x0011A468
			public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
			{
				if (!(destinationType == typeof(string)))
				{
					return base.ConvertTo(context, culture, value, destinationType);
				}
				WebRequestModuleElement.TypeAndName typeAndName = (WebRequestModuleElement.TypeAndName)value;
				if (typeAndName.name != null)
				{
					return typeAndName.name;
				}
				return typeAndName.type.AssemblyQualifiedName;
			}
		}
	}
}
