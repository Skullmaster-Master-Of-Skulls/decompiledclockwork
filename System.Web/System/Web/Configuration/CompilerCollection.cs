using System;
using System.Configuration;
using System.Web.Util;

namespace System.Web.Configuration
{
	/// <summary>Represents a collection of <see cref="T:System.Web.Configuration.Compiler" /> objects. This class cannot be inherited.</summary>
	// Token: 0x020006C4 RID: 1732
	[ConfigurationCollection(typeof(Compiler), AddItemName = "compiler", CollectionType = ConfigurationElementCollectionType.BasicMap)]
	public sealed class CompilerCollection : ConfigurationElementCollection
	{
		// Token: 0x170017DE RID: 6110
		// (get) Token: 0x060053AC RID: 21420 RVA: 0x00126164 File Offset: 0x00124364
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return CompilerCollection._properties;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.CompilerCollection" /> class.</summary>
		// Token: 0x060053AD RID: 21421 RVA: 0x00123C8D File Offset: 0x00121E8D
		public CompilerCollection()
			: base(StringComparer.OrdinalIgnoreCase)
		{
		}

		/// <summary>Gets all the keys of the <see cref="T:System.Web.Configuration.CompilerCollection" />.</summary>
		/// <returns>The <see langword="string" /> array containing the collection keys.</returns>
		// Token: 0x170017DF RID: 6111
		// (get) Token: 0x060053AE RID: 21422 RVA: 0x001246A9 File Offset: 0x001228A9
		public string[] AllKeys
		{
			get
			{
				return StringUtil.ObjectArrayToStringArray(base.BaseGetAllKeys());
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.Compiler" /> collection element for the specified language.</summary>
		/// <param name="language">The language for the <see cref="T:System.Web.Configuration.Compiler" /> object within the collection.</param>
		/// <returns>A <see cref="T:System.Web.Configuration.Compiler" /> object.</returns>
		// Token: 0x170017E0 RID: 6112
		public Compiler this[string language]
		{
			get
			{
				return (Compiler)base.BaseGet(language);
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.Compiler" /> at the specified index of the collection.</summary>
		/// <param name="index">An integer value specifying a <see cref="T:System.Web.Configuration.Compiler" /> within the <see cref="T:System.Web.Configuration.CompilerCollection" />.</param>
		/// <returns>A <see cref="T:System.Web.Configuration.Compiler" /> object.</returns>
		// Token: 0x170017E1 RID: 6113
		public Compiler this[int index]
		{
			get
			{
				return (Compiler)base.BaseGet(index);
			}
		}

		// Token: 0x060053B1 RID: 21425 RVA: 0x00126187 File Offset: 0x00124387
		protected override ConfigurationElement CreateNewElement()
		{
			return new Compiler();
		}

		// Token: 0x060053B2 RID: 21426 RVA: 0x0012618E File Offset: 0x0012438E
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((Compiler)element).Language;
		}

		// Token: 0x170017E2 RID: 6114
		// (get) Token: 0x060053B3 RID: 21427 RVA: 0x0012619B File Offset: 0x0012439B
		protected override string ElementName
		{
			get
			{
				return "compiler";
			}
		}

		/// <summary>Gets the type of the configuration collection.</summary>
		/// <returns>The <see cref="T:System.Configuration.ConfigurationElementCollectionType" /> object of the collection.</returns>
		// Token: 0x170017E3 RID: 6115
		// (get) Token: 0x060053B4 RID: 21428 RVA: 0x00007722 File Offset: 0x00005922
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.BasicMap;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.Compiler" /> collection element at the specified index.</summary>
		/// <param name="index">An integer value specifying a <see cref="T:System.Web.Configuration.Compiler" /> within the <see cref="T:System.Web.Configuration.CompilerCollection" />.</param>
		/// <returns>A <see cref="T:System.Web.Configuration.Compiler" /> object.</returns>
		// Token: 0x060053B5 RID: 21429 RVA: 0x00126179 File Offset: 0x00124379
		public Compiler Get(int index)
		{
			return (Compiler)base.BaseGet(index);
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.Compiler" /> collection element for the specified language.</summary>
		/// <param name="language">The language for the <see cref="T:System.Web.Configuration.Compiler" /> object within the collection.</param>
		/// <returns>A <see cref="T:System.Web.Configuration.Compiler" /> object.</returns>
		// Token: 0x060053B6 RID: 21430 RVA: 0x0012616B File Offset: 0x0012436B
		public Compiler Get(string language)
		{
			return (Compiler)base.BaseGet(language);
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.CompilerCollection" /> key name at the specified index.</summary>
		/// <param name="index">An integer value specifying a <see cref="T:System.Web.Configuration.Compiler" /> within the <see cref="T:System.Web.Configuration.CompilerCollection" />.</param>
		/// <returns>The key name at the specified index of the <see cref="T:System.Web.Configuration.CompilerCollection" />.</returns>
		// Token: 0x060053B7 RID: 21431 RVA: 0x001246B6 File Offset: 0x001228B6
		public string GetKey(int index)
		{
			return (string)base.BaseGetKey(index);
		}

		// Token: 0x04002C10 RID: 11280
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
