using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web.Compilation;

namespace System.Web.Configuration
{
	/// <summary>Represents a collection of <see cref="T:System.Web.Configuration.FolderLevelBuildProvider" /> objects. </summary>
	// Token: 0x020006DB RID: 1755
	[ConfigurationCollection(typeof(FolderLevelBuildProvider))]
	public sealed class FolderLevelBuildProviderCollection : ConfigurationElementCollection
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.FolderLevelBuildProviderCollection" /> class.</summary>
		// Token: 0x0600546C RID: 21612 RVA: 0x00123C8D File Offset: 0x00121E8D
		public FolderLevelBuildProviderCollection()
			: base(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x1700180E RID: 6158
		// (get) Token: 0x0600546D RID: 21613 RVA: 0x00127A40 File Offset: 0x00125C40
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return FolderLevelBuildProviderCollection._properties;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.FolderLevelBuildProvider" /> object that has the specified name.</summary>
		/// <param name="name">The name of the <see cref="T:System.Web.Configuration.FolderLevelBuildProvider" /> to get.</param>
		/// <returns>The folder-level build provider object that has the specified name.</returns>
		// Token: 0x1700180F RID: 6159
		public BuildProvider this[string name]
		{
			get
			{
				return (BuildProvider)base.BaseGet(name);
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.Configuration.FolderLevelBuildProvider" /> object at the specified index in the <see cref="T:System.Web.Configuration.FolderLevelBuildProviderCollection" /> object.</summary>
		/// <param name="index">The index of the <see cref="T:System.Web.Configuration.FolderLevelBuildProvider" /> object to get.</param>
		/// <returns>The folder-level build provider object that is located at the specified index.</returns>
		// Token: 0x17001810 RID: 6160
		public FolderLevelBuildProvider this[int index]
		{
			get
			{
				return (FolderLevelBuildProvider)base.BaseGet(index);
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

		/// <summary>Adds a <see cref="T:System.Web.Configuration.FolderLevelBuildProvider" /> object to the <see cref="T:System.Web.Configuration.FolderLevelBuildProviderCollection" /> object.</summary>
		/// <param name="buildProvider">The <see cref="T:System.Web.Configuration.FolderLevelBuildProvider" /> object to add.</param>
		// Token: 0x06005471 RID: 21617 RVA: 0x001179CC File Offset: 0x00115BCC
		public void Add(FolderLevelBuildProvider buildProvider)
		{
			this.BaseAdd(buildProvider);
		}

		/// <summary>Removes a <see cref="T:System.Web.Configuration.FolderLevelBuildProvider" /> object from the <see cref="T:System.Web.Configuration.FolderLevelBuildProviderCollection" /> object.</summary>
		/// <param name="name">The <see cref="T:System.Web.Configuration.FolderLevelBuildProvider" /> object to remove.</param>
		// Token: 0x06005472 RID: 21618 RVA: 0x001179D5 File Offset: 0x00115BD5
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		/// <summary>Removes a <see cref="T:System.Web.Configuration.FolderLevelBuildProvider" /> object at the specified index in a <see cref="T:System.Web.Configuration.FolderLevelBuildProviderCollection" /> object.</summary>
		/// <param name="index">The index of the <see cref="T:System.Web.Configuration.FolderLevelBuildProvider" /> object to remove. </param>
		// Token: 0x06005473 RID: 21619 RVA: 0x001179DE File Offset: 0x00115BDE
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		/// <summary>Clears all <see cref="T:System.Web.Configuration.FolderLevelBuildProvider" /> objects from the <see cref="T:System.Web.Configuration.FolderLevelBuildProviderCollection" /> object.</summary>
		// Token: 0x06005474 RID: 21620 RVA: 0x001179FB File Offset: 0x00115BFB
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06005475 RID: 21621 RVA: 0x00127A55 File Offset: 0x00125C55
		protected override ConfigurationElement CreateNewElement()
		{
			return new FolderLevelBuildProvider();
		}

		// Token: 0x06005476 RID: 21622 RVA: 0x00127A5C File Offset: 0x00125C5C
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((FolderLevelBuildProvider)element).Name;
		}

		// Token: 0x06005477 RID: 21623 RVA: 0x00127A6C File Offset: 0x00125C6C
		private void AddMapping(FolderLevelBuildProviderAppliesTo appliesTo, Type buildProviderType)
		{
			if (this._buildProviderMappings == null)
			{
				this._buildProviderMappings = new Dictionary<FolderLevelBuildProviderAppliesTo, List<Type>>();
			}
			if (this._buildProviderTypes == null)
			{
				this._buildProviderTypes = new HashSet<Type>();
			}
			List<Type> list = null;
			if (!this._buildProviderMappings.TryGetValue(appliesTo, out list))
			{
				list = new List<Type>();
				this._buildProviderMappings.Add(appliesTo, list);
			}
			list.Add(buildProviderType);
			this._buildProviderTypes.Add(buildProviderType);
		}

		// Token: 0x06005478 RID: 21624 RVA: 0x00127AD8 File Offset: 0x00125CD8
		internal List<Type> GetBuildProviderTypes(FolderLevelBuildProviderAppliesTo appliesTo)
		{
			this.EnsureFolderLevelBuildProvidersInitialized();
			List<Type> list = new List<Type>();
			if (this._buildProviderMappings != null)
			{
				foreach (KeyValuePair<FolderLevelBuildProviderAppliesTo, List<Type>> keyValuePair in this._buildProviderMappings)
				{
					if ((keyValuePair.Key & appliesTo) != FolderLevelBuildProviderAppliesTo.None)
					{
						list.AddRange(keyValuePair.Value);
					}
				}
			}
			return list;
		}

		// Token: 0x06005479 RID: 21625 RVA: 0x00127B54 File Offset: 0x00125D54
		internal bool IsFolderLevelBuildProvider(Type t)
		{
			this.EnsureFolderLevelBuildProvidersInitialized();
			return this._buildProviderTypes != null && this._buildProviderTypes.Contains(t);
		}

		// Token: 0x0600547A RID: 21626 RVA: 0x00127B74 File Offset: 0x00125D74
		private void EnsureFolderLevelBuildProvidersInitialized()
		{
			if (!this._folderLevelBuildProviderTypesSet)
			{
				lock (this)
				{
					if (!this._folderLevelBuildProviderTypesSet)
					{
						foreach (object obj in this)
						{
							FolderLevelBuildProvider folderLevelBuildProvider = (FolderLevelBuildProvider)obj;
							this.AddMapping(folderLevelBuildProvider.AppliesToInternal, folderLevelBuildProvider.TypeInternal);
						}
						this._folderLevelBuildProviderTypesSet = true;
					}
				}
			}
		}

		// Token: 0x04002C51 RID: 11345
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002C52 RID: 11346
		private Dictionary<FolderLevelBuildProviderAppliesTo, List<Type>> _buildProviderMappings;

		// Token: 0x04002C53 RID: 11347
		private HashSet<Type> _buildProviderTypes;

		// Token: 0x04002C54 RID: 11348
		private bool _folderLevelBuildProviderTypesSet;
	}
}
