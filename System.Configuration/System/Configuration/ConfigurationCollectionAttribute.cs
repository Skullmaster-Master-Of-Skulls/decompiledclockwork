using System;

namespace System.Configuration
{
	/// <summary>Declaratively instructs the .NET Framework to create an instance of a configuration element collection. This class cannot be inherited.</summary>
	// Token: 0x02000022 RID: 34
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property)]
	public sealed class ConfigurationCollectionAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Configuration.ConfigurationCollectionAttribute" /> class.</summary>
		/// <param name="itemType">The type of the property collection to create.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="itemType" /> is <see langword="null" />.</exception>
		// Token: 0x06000140 RID: 320 RVA: 0x00009868 File Offset: 0x00007A68
		public ConfigurationCollectionAttribute(Type itemType)
		{
			if (itemType == null)
			{
				throw new ArgumentNullException("itemType");
			}
			this._itemType = itemType;
		}

		/// <summary>Gets the type of the collection element.</summary>
		/// <returns>The type of the collection element.</returns>
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000141 RID: 321 RVA: 0x00009892 File Offset: 0x00007A92
		public Type ItemType
		{
			get
			{
				return this._itemType;
			}
		}

		/// <summary>Gets or sets the name of the <see langword="&lt;add&gt;" /> configuration element.</summary>
		/// <returns>The name that substitutes the standard name "add" for the configuration item.</returns>
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000142 RID: 322 RVA: 0x0000989A File Offset: 0x00007A9A
		// (set) Token: 0x06000143 RID: 323 RVA: 0x000098B0 File Offset: 0x00007AB0
		public string AddItemName
		{
			get
			{
				if (this._addItemName == null)
				{
					return "add";
				}
				return this._addItemName;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					value = null;
				}
				this._addItemName = value;
			}
		}

		/// <summary>Gets or sets the name for the <see langword="&lt;remove&gt;" /> configuration element.</summary>
		/// <returns>The name that replaces the standard name "remove" for the configuration element.</returns>
		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000144 RID: 324 RVA: 0x000098C4 File Offset: 0x00007AC4
		// (set) Token: 0x06000145 RID: 325 RVA: 0x000098DA File Offset: 0x00007ADA
		public string RemoveItemName
		{
			get
			{
				if (this._removeItemName == null)
				{
					return "remove";
				}
				return this._removeItemName;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					value = null;
				}
				this._removeItemName = value;
			}
		}

		/// <summary>Gets or sets the name for the <see langword="&lt;clear&gt;" /> configuration element.</summary>
		/// <returns>The name that replaces the standard name "clear" for the configuration item.</returns>
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000146 RID: 326 RVA: 0x000098EE File Offset: 0x00007AEE
		// (set) Token: 0x06000147 RID: 327 RVA: 0x00009904 File Offset: 0x00007B04
		public string ClearItemsName
		{
			get
			{
				if (this._clearItemsName == null)
				{
					return "clear";
				}
				return this._clearItemsName;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					value = null;
				}
				this._clearItemsName = value;
			}
		}

		/// <summary>Gets or sets the type of the <see cref="T:System.Configuration.ConfigurationCollectionAttribute" /> attribute.</summary>
		/// <returns>The type of the <see cref="T:System.Configuration.ConfigurationCollectionAttribute" />.</returns>
		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000148 RID: 328 RVA: 0x00009918 File Offset: 0x00007B18
		// (set) Token: 0x06000149 RID: 329 RVA: 0x00009920 File Offset: 0x00007B20
		public ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return this._collectionType;
			}
			set
			{
				this._collectionType = value;
			}
		}

		// Token: 0x04000189 RID: 393
		private string _addItemName;

		// Token: 0x0400018A RID: 394
		private string _removeItemName;

		// Token: 0x0400018B RID: 395
		private string _clearItemsName;

		// Token: 0x0400018C RID: 396
		private Type _itemType;

		// Token: 0x0400018D RID: 397
		private ConfigurationElementCollectionType _collectionType = ConfigurationElementCollectionType.AddRemoveClearMap;
	}
}
