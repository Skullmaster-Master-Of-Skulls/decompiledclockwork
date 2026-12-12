using System;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json
{
	/// <summary>
	/// Instructs the <see cref="T:Newtonsoft.Json.JsonSerializer" /> how to serialize the object.
	/// </summary>
	// Token: 0x0200000E RID: 14
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = false)]
	public abstract class JsonContainerAttribute : Attribute
	{
		/// <summary>
		/// Gets or sets the id.
		/// </summary>
		/// <value>The id.</value>
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002089 File Offset: 0x00000289
		// (set) Token: 0x0600000D RID: 13 RVA: 0x00002091 File Offset: 0x00000291
		public string Id { get; set; }

		/// <summary>
		/// Gets or sets the title.
		/// </summary>
		/// <value>The title.</value>
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000E RID: 14 RVA: 0x0000209A File Offset: 0x0000029A
		// (set) Token: 0x0600000F RID: 15 RVA: 0x000020A2 File Offset: 0x000002A2
		public string Title { get; set; }

		/// <summary>
		/// Gets or sets the description.
		/// </summary>
		/// <value>The description.</value>
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000010 RID: 16 RVA: 0x000020AB File Offset: 0x000002AB
		// (set) Token: 0x06000011 RID: 17 RVA: 0x000020B3 File Offset: 0x000002B3
		public string Description { get; set; }

		/// <summary>
		/// Gets or sets the collection's items converter.
		/// </summary>
		/// <value>The collection's items converter.</value>
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000020BC File Offset: 0x000002BC
		// (set) Token: 0x06000013 RID: 19 RVA: 0x000020C4 File Offset: 0x000002C4
		public Type ItemConverterType { get; set; }

		/// <summary>
		/// The parameter list to use when constructing the <see cref="T:Newtonsoft.Json.JsonConverter" /> described by <see cref="P:Newtonsoft.Json.JsonContainerAttribute.ItemConverterType" />.
		/// If <c>null</c>, the default constructor is used.
		/// When non-<c>null</c>, there must be a constructor defined in the <see cref="T:Newtonsoft.Json.JsonConverter" /> that exactly matches the number,
		/// order, and type of these parameters.
		/// </summary>
		/// <example>
		/// <code>
		/// [JsonContainer(ItemConverterType = typeof(MyContainerConverter), ItemConverterParameters = new object[] { 123, "Four" })]
		/// </code>
		/// </example>
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000014 RID: 20 RVA: 0x000020CD File Offset: 0x000002CD
		// (set) Token: 0x06000015 RID: 21 RVA: 0x000020D5 File Offset: 0x000002D5
		public object[] ItemConverterParameters { get; set; }

		/// <summary>
		/// Gets or sets the <see cref="T:System.Type" /> of the <see cref="T:Newtonsoft.Json.Serialization.NamingStrategy" />.
		/// </summary>
		/// <value>The <see cref="T:System.Type" /> of the <see cref="T:Newtonsoft.Json.Serialization.NamingStrategy" />.</value>
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000016 RID: 22 RVA: 0x000020DE File Offset: 0x000002DE
		// (set) Token: 0x06000017 RID: 23 RVA: 0x000020E6 File Offset: 0x000002E6
		public Type NamingStrategyType
		{
			get
			{
				return this._namingStrategyType;
			}
			set
			{
				this._namingStrategyType = value;
				this.NamingStrategyInstance = null;
			}
		}

		/// <summary>
		/// The parameter list to use when constructing the <see cref="T:Newtonsoft.Json.Serialization.NamingStrategy" /> described by <see cref="P:Newtonsoft.Json.JsonContainerAttribute.NamingStrategyType" />.
		/// If <c>null</c>, the default constructor is used.
		/// When non-<c>null</c>, there must be a constructor defined in the <see cref="T:Newtonsoft.Json.Serialization.NamingStrategy" /> that exactly matches the number,
		/// order, and type of these parameters.
		/// </summary>
		/// <example>
		/// <code>
		/// [JsonContainer(NamingStrategyType = typeof(MyNamingStrategy), NamingStrategyParameters = new object[] { 123, "Four" })]
		/// </code>
		/// </example>
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000018 RID: 24 RVA: 0x000020F6 File Offset: 0x000002F6
		// (set) Token: 0x06000019 RID: 25 RVA: 0x000020FE File Offset: 0x000002FE
		public object[] NamingStrategyParameters
		{
			get
			{
				return this._namingStrategyParameters;
			}
			set
			{
				this._namingStrategyParameters = value;
				this.NamingStrategyInstance = null;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600001A RID: 26 RVA: 0x0000210E File Offset: 0x0000030E
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002116 File Offset: 0x00000316
		internal NamingStrategy NamingStrategyInstance { get; set; }

		/// <summary>
		/// Gets or sets a value that indicates whether to preserve object references.
		/// </summary>
		/// <value>
		/// 	<c>true</c> to keep object reference; otherwise, <c>false</c>. The default is <c>false</c>.
		/// </value>
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002120 File Offset: 0x00000320
		// (set) Token: 0x0600001D RID: 29 RVA: 0x00002146 File Offset: 0x00000346
		public bool IsReference
		{
			get
			{
				return this._isReference ?? false;
			}
			set
			{
				this._isReference = new bool?(value);
			}
		}

		/// <summary>
		/// Gets or sets a value that indicates whether to preserve collection's items references.
		/// </summary>
		/// <value>
		/// 	<c>true</c> to keep collection's items object references; otherwise, <c>false</c>. The default is <c>false</c>.
		/// </value>
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002154 File Offset: 0x00000354
		// (set) Token: 0x0600001F RID: 31 RVA: 0x0000217A File Offset: 0x0000037A
		public bool ItemIsReference
		{
			get
			{
				return this._itemIsReference ?? false;
			}
			set
			{
				this._itemIsReference = new bool?(value);
			}
		}

		/// <summary>
		/// Gets or sets the reference loop handling used when serializing the collection's items.
		/// </summary>
		/// <value>The reference loop handling.</value>
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002188 File Offset: 0x00000388
		// (set) Token: 0x06000021 RID: 33 RVA: 0x000021AE File Offset: 0x000003AE
		public ReferenceLoopHandling ItemReferenceLoopHandling
		{
			get
			{
				ReferenceLoopHandling? itemReferenceLoopHandling = this._itemReferenceLoopHandling;
				if (itemReferenceLoopHandling == null)
				{
					return ReferenceLoopHandling.Error;
				}
				return itemReferenceLoopHandling.GetValueOrDefault();
			}
			set
			{
				this._itemReferenceLoopHandling = new ReferenceLoopHandling?(value);
			}
		}

		/// <summary>
		/// Gets or sets the type name handling used when serializing the collection's items.
		/// </summary>
		/// <value>The type name handling.</value>
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000022 RID: 34 RVA: 0x000021BC File Offset: 0x000003BC
		// (set) Token: 0x06000023 RID: 35 RVA: 0x000021E2 File Offset: 0x000003E2
		public TypeNameHandling ItemTypeNameHandling
		{
			get
			{
				TypeNameHandling? itemTypeNameHandling = this._itemTypeNameHandling;
				if (itemTypeNameHandling == null)
				{
					return TypeNameHandling.None;
				}
				return itemTypeNameHandling.GetValueOrDefault();
			}
			set
			{
				this._itemTypeNameHandling = new TypeNameHandling?(value);
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.JsonContainerAttribute" /> class.
		/// </summary>
		// Token: 0x06000024 RID: 36 RVA: 0x000021F0 File Offset: 0x000003F0
		protected JsonContainerAttribute()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.JsonContainerAttribute" /> class with the specified container Id.
		/// </summary>
		/// <param name="id">The container Id.</param>
		// Token: 0x06000025 RID: 37 RVA: 0x000021F8 File Offset: 0x000003F8
		protected JsonContainerAttribute(string id)
		{
			this.Id = id;
		}

		// Token: 0x04000026 RID: 38
		internal bool? _isReference;

		// Token: 0x04000027 RID: 39
		internal bool? _itemIsReference;

		// Token: 0x04000028 RID: 40
		internal ReferenceLoopHandling? _itemReferenceLoopHandling;

		// Token: 0x04000029 RID: 41
		internal TypeNameHandling? _itemTypeNameHandling;

		// Token: 0x0400002A RID: 42
		private Type _namingStrategyType;

		// Token: 0x0400002B RID: 43
		private object[] _namingStrategyParameters;
	}
}
