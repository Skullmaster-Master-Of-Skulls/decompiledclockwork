using System;
using System.ComponentModel;
using System.Configuration;

namespace System.Web.Services.Configuration
{
	/// <summary>Represents the <see langword="type" /> element in the Web services configuration file.</summary>
	// Token: 0x0200001B RID: 27
	public sealed class TypeElement : ConfigurationElement
	{
		/// <summary>Initializes an instance of the <see cref="T:System.Web.Services.Configuration.TypeElement" /> class.</summary>
		// Token: 0x0600008A RID: 138 RVA: 0x00003260 File Offset: 0x00001460
		public TypeElement()
		{
			this.properties.Add(this.type);
		}

		/// <summary>Initializes an instance of the <see cref="T:System.Web.Services.Configuration.TypeElement" /> class.</summary>
		/// <param name="type">The type of the configuration attribute.</param>
		// Token: 0x0600008B RID: 139 RVA: 0x000032B1 File Offset: 0x000014B1
		public TypeElement(string type)
			: this()
		{
			base[this.type] = new TypeAndName(type);
		}

		/// <summary>Initializes an instance of the <see cref="T:System.Web.Services.Configuration.TypeElement" /> class.</summary>
		/// <param name="type">The type of the configuration attribute.</param>
		// Token: 0x0600008C RID: 140 RVA: 0x000032CB File Offset: 0x000014CB
		public TypeElement(Type type)
			: this(type.AssemblyQualifiedName)
		{
		}

		/// <summary>Gets or sets the type of the configuration attribute.</summary>
		/// <returns>The type of the configuration attribute.</returns>
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600008D RID: 141 RVA: 0x000032D9 File Offset: 0x000014D9
		// (set) Token: 0x0600008E RID: 142 RVA: 0x000032F1 File Offset: 0x000014F1
		[ConfigurationProperty("type", IsKey = true)]
		[TypeConverter(typeof(TypeAndNameConverter))]
		public Type Type
		{
			get
			{
				return ((TypeAndName)base[this.type]).type;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				base[this.type] = new TypeAndName(value);
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00003319 File Offset: 0x00001519
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x04000209 RID: 521
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x0400020A RID: 522
		private readonly ConfigurationProperty type = new ConfigurationProperty("type", typeof(TypeAndName), null, new TypeAndNameConverter(), null, ConfigurationPropertyOptions.IsKey);
	}
}
