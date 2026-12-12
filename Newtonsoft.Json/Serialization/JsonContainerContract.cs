using System;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	/// <summary>
	/// Contract details for a <see cref="T:System.Type" /> used by the <see cref="T:Newtonsoft.Json.JsonSerializer" />.
	/// </summary>
	// Token: 0x0200007A RID: 122
	public class JsonContainerContract : JsonContract
	{
		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000662 RID: 1634 RVA: 0x0001BD75 File Offset: 0x00019F75
		// (set) Token: 0x06000663 RID: 1635 RVA: 0x0001BD7D File Offset: 0x00019F7D
		internal JsonContract ItemContract
		{
			get
			{
				return this._itemContract;
			}
			set
			{
				this._itemContract = value;
				if (this._itemContract != null)
				{
					this._finalItemContract = (this._itemContract.UnderlyingType.IsSealed() ? this._itemContract : null);
					return;
				}
				this._finalItemContract = null;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x0001BDB7 File Offset: 0x00019FB7
		internal JsonContract FinalItemContract
		{
			get
			{
				return this._finalItemContract;
			}
		}

		/// <summary>
		/// Gets or sets the default collection items <see cref="T:Newtonsoft.Json.JsonConverter" />.
		/// </summary>
		/// <value>The converter.</value>
		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000665 RID: 1637 RVA: 0x0001BDBF File Offset: 0x00019FBF
		// (set) Token: 0x06000666 RID: 1638 RVA: 0x0001BDC7 File Offset: 0x00019FC7
		public JsonConverter ItemConverter { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether the collection items preserve object references.
		/// </summary>
		/// <value><c>true</c> if collection items preserve object references; otherwise, <c>false</c>.</value>
		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x0001BDD0 File Offset: 0x00019FD0
		// (set) Token: 0x06000668 RID: 1640 RVA: 0x0001BDD8 File Offset: 0x00019FD8
		public bool? ItemIsReference { get; set; }

		/// <summary>
		/// Gets or sets the collection item reference loop handling.
		/// </summary>
		/// <value>The reference loop handling.</value>
		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000669 RID: 1641 RVA: 0x0001BDE1 File Offset: 0x00019FE1
		// (set) Token: 0x0600066A RID: 1642 RVA: 0x0001BDE9 File Offset: 0x00019FE9
		public ReferenceLoopHandling? ItemReferenceLoopHandling { get; set; }

		/// <summary>
		/// Gets or sets the collection item type name handling.
		/// </summary>
		/// <value>The type name handling.</value>
		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x0001BDF2 File Offset: 0x00019FF2
		// (set) Token: 0x0600066C RID: 1644 RVA: 0x0001BDFA File Offset: 0x00019FFA
		public TypeNameHandling? ItemTypeNameHandling { get; set; }

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.Serialization.JsonContainerContract" /> class.
		/// </summary>
		/// <param name="underlyingType">The underlying type for the contract.</param>
		// Token: 0x0600066D RID: 1645 RVA: 0x0001BE04 File Offset: 0x0001A004
		internal JsonContainerContract(Type underlyingType)
			: base(underlyingType)
		{
			JsonContainerAttribute cachedAttribute = JsonTypeReflector.GetCachedAttribute<JsonContainerAttribute>(underlyingType);
			if (cachedAttribute != null)
			{
				if (cachedAttribute.ItemConverterType != null)
				{
					this.ItemConverter = JsonTypeReflector.CreateJsonConverterInstance(cachedAttribute.ItemConverterType, cachedAttribute.ItemConverterParameters);
				}
				this.ItemIsReference = cachedAttribute._itemIsReference;
				this.ItemReferenceLoopHandling = cachedAttribute._itemReferenceLoopHandling;
				this.ItemTypeNameHandling = cachedAttribute._itemTypeNameHandling;
			}
		}

		// Token: 0x0400022F RID: 559
		private JsonContract _itemContract;

		// Token: 0x04000230 RID: 560
		private JsonContract _finalItemContract;
	}
}
