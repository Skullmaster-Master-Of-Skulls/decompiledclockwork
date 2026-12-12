using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Represents a collection of <see cref="T:System.Web.Configuration.CodeSubDirectory" /> objects. This class cannot be inherited.</summary>
	// Token: 0x020006C0 RID: 1728
	[ConfigurationCollection(typeof(CodeSubDirectory), CollectionType = ConfigurationElementCollectionType.BasicMap)]
	public sealed class CodeSubDirectoriesCollection : ConfigurationElementCollection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.CodeSubDirectoriesCollection" /> class.</summary>
		// Token: 0x06005349 RID: 21321 RVA: 0x00123C8D File Offset: 0x00121E8D
		public CodeSubDirectoriesCollection()
			: base(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x170017B3 RID: 6067
		// (get) Token: 0x0600534A RID: 21322 RVA: 0x00124944 File Offset: 0x00122B44
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return CodeSubDirectoriesCollection._properties;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.Configuration.CodeSubDirectory" /> at the specified index in the <see cref="T:System.Web.Configuration.CodeSubDirectoriesCollection" /> collection.</summary>
		/// <param name="index">An integer value specifying a specific <see cref="T:System.Web.Configuration.CodeSubDirectory" /> object within the <see cref="T:System.Web.Configuration.CodeSubDirectoriesCollection" /> collection.</param>
		/// <returns>A <see cref="T:System.Web.Configuration.CodeSubDirectory" /> object.</returns>
		// Token: 0x170017B4 RID: 6068
		public CodeSubDirectory this[int index]
		{
			get
			{
				return (CodeSubDirectory)base.BaseGet(index);
			}
			set
			{
				if (base.BaseGet(index) != null)
				{
					base.BaseRemoveAt(index);
				}
				this.BaseAdd(index, value);
			}
		}

		/// <summary>Adds a <see cref="T:System.Web.Configuration.CodeSubDirectory" /> object to the <see cref="T:System.Web.Configuration.CodeSubDirectoriesCollection" />.</summary>
		/// <param name="codeSubDirectory">A string value specifying the <see cref="T:System.Web.Configuration.CodeSubDirectory" /> reference.</param>
		// Token: 0x0600534D RID: 21325 RVA: 0x001179CC File Offset: 0x00115BCC
		public void Add(CodeSubDirectory codeSubDirectory)
		{
			this.BaseAdd(codeSubDirectory);
		}

		/// <summary>Removes all items from the collection</summary>
		// Token: 0x0600534E RID: 21326 RVA: 0x001179FB File Offset: 0x00115BFB
		public void Clear()
		{
			base.BaseClear();
		}

		/// <summary>Removes the specified item from the collection.</summary>
		/// <param name="directoryName">The name of the directory to remove.</param>
		// Token: 0x0600534F RID: 21327 RVA: 0x001179D5 File Offset: 0x00115BD5
		public void Remove(string directoryName)
		{
			base.BaseRemove(directoryName);
		}

		/// <summary>Removes the item at the specified index in the collection.</summary>
		/// <param name="index">The index position of the item to be removed.</param>
		// Token: 0x06005350 RID: 21328 RVA: 0x001179DE File Offset: 0x00115BDE
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		/// <summary>Gets the type of the configuration collection.</summary>
		/// <returns>The <see cref="T:System.Configuration.ConfigurationElementCollectionType" /> object of the collection.</returns>
		// Token: 0x170017B5 RID: 6069
		// (get) Token: 0x06005351 RID: 21329 RVA: 0x00007722 File Offset: 0x00005922
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.BasicMap;
			}
		}

		// Token: 0x06005352 RID: 21330 RVA: 0x00124959 File Offset: 0x00122B59
		protected override ConfigurationElement CreateNewElement()
		{
			return new CodeSubDirectory();
		}

		// Token: 0x170017B6 RID: 6070
		// (get) Token: 0x06005353 RID: 21331 RVA: 0x00124960 File Offset: 0x00122B60
		protected override string ElementName
		{
			get
			{
				return "add";
			}
		}

		// Token: 0x06005354 RID: 21332 RVA: 0x00124967 File Offset: 0x00122B67
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((CodeSubDirectory)element).DirectoryName;
		}

		// Token: 0x06005355 RID: 21333 RVA: 0x00124974 File Offset: 0x00122B74
		internal void EnsureRuntimeValidation()
		{
			if (this._didRuntimeValidation)
			{
				return;
			}
			foreach (object obj in this)
			{
				CodeSubDirectory codeSubDirectory = (CodeSubDirectory)obj;
				codeSubDirectory.DoRuntimeValidation();
			}
			this._didRuntimeValidation = true;
		}

		// Token: 0x04002BDD RID: 11229
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002BDE RID: 11230
		private bool _didRuntimeValidation;
	}
}
