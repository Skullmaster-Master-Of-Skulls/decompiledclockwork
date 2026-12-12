using System;

namespace Newtonsoft.Json
{
	/// <summary>
	/// Instructs the <see cref="T:Newtonsoft.Json.JsonSerializer" /> to always serialize the member with the specified name.
	/// </summary>
	// Token: 0x0200001A RID: 26
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
	public sealed class JsonPropertyAttribute : Attribute
	{
		/// <summary>
		/// Gets or sets the <see cref="T:Newtonsoft.Json.JsonConverter" /> used when serializing the property's collection items.
		/// </summary>
		/// <value>The collection's items <see cref="T:Newtonsoft.Json.JsonConverter" />.</value>
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00002F55 File Offset: 0x00001155
		// (set) Token: 0x06000093 RID: 147 RVA: 0x00002F5D File Offset: 0x0000115D
		public Type ItemConverterType { get; set; }

		/// <summary>
		/// The parameter list to use when constructing the <see cref="T:Newtonsoft.Json.JsonConverter" /> described by <see cref="P:Newtonsoft.Json.JsonPropertyAttribute.ItemConverterType" />.
		/// If <c>null</c>, the default constructor is used.
		/// When non-<c>null</c>, there must be a constructor defined in the <see cref="T:Newtonsoft.Json.JsonConverter" /> that exactly matches the number,
		/// order, and type of these parameters.
		/// </summary>
		/// <example>
		/// <code>
		/// [JsonProperty(ItemConverterType = typeof(MyContainerConverter), ItemConverterParameters = new object[] { 123, "Four" })]
		/// </code>
		/// </example>
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00002F66 File Offset: 0x00001166
		// (set) Token: 0x06000095 RID: 149 RVA: 0x00002F6E File Offset: 0x0000116E
		public object[] ItemConverterParameters { get; set; }

		/// <summary>
		/// Gets or sets the <see cref="T:System.Type" /> of the <see cref="T:Newtonsoft.Json.Serialization.NamingStrategy" />.
		/// </summary>
		/// <value>The <see cref="T:System.Type" /> of the <see cref="T:Newtonsoft.Json.Serialization.NamingStrategy" />.</value>
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00002F77 File Offset: 0x00001177
		// (set) Token: 0x06000097 RID: 151 RVA: 0x00002F7F File Offset: 0x0000117F
		public Type NamingStrategyType { get; set; }

		/// <summary>
		/// The parameter list to use when constructing the <see cref="T:Newtonsoft.Json.Serialization.NamingStrategy" /> described by <see cref="P:Newtonsoft.Json.JsonPropertyAttribute.NamingStrategyType" />.
		/// If <c>null</c>, the default constructor is used.
		/// When non-<c>null</c>, there must be a constructor defined in the <see cref="T:Newtonsoft.Json.Serialization.NamingStrategy" /> that exactly matches the number,
		/// order, and type of these parameters.
		/// </summary>
		/// <example>
		/// <code>
		/// [JsonProperty(NamingStrategyType = typeof(MyNamingStrategy), NamingStrategyParameters = new object[] { 123, "Four" })]
		/// </code>
		/// </example>
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00002F88 File Offset: 0x00001188
		// (set) Token: 0x06000099 RID: 153 RVA: 0x00002F90 File Offset: 0x00001190
		public object[] NamingStrategyParameters { get; set; }

		/// <summary>
		/// Gets or sets the null value handling used when serializing this property.
		/// </summary>
		/// <value>The null value handling.</value>
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00002F9C File Offset: 0x0000119C
		// (set) Token: 0x0600009B RID: 155 RVA: 0x00002FC2 File Offset: 0x000011C2
		public NullValueHandling NullValueHandling
		{
			get
			{
				NullValueHandling? nullValueHandling = this._nullValueHandling;
				if (nullValueHandling == null)
				{
					return NullValueHandling.Include;
				}
				return nullValueHandling.GetValueOrDefault();
			}
			set
			{
				this._nullValueHandling = new NullValueHandling?(value);
			}
		}

		/// <summary>
		/// Gets or sets the default value handling used when serializing this property.
		/// </summary>
		/// <value>The default value handling.</value>
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00002FD0 File Offset: 0x000011D0
		// (set) Token: 0x0600009D RID: 157 RVA: 0x00002FF6 File Offset: 0x000011F6
		public DefaultValueHandling DefaultValueHandling
		{
			get
			{
				DefaultValueHandling? defaultValueHandling = this._defaultValueHandling;
				if (defaultValueHandling == null)
				{
					return DefaultValueHandling.Include;
				}
				return defaultValueHandling.GetValueOrDefault();
			}
			set
			{
				this._defaultValueHandling = new DefaultValueHandling?(value);
			}
		}

		/// <summary>
		/// Gets or sets the reference loop handling used when serializing this property.
		/// </summary>
		/// <value>The reference loop handling.</value>
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00003004 File Offset: 0x00001204
		// (set) Token: 0x0600009F RID: 159 RVA: 0x0000302A File Offset: 0x0000122A
		public ReferenceLoopHandling ReferenceLoopHandling
		{
			get
			{
				ReferenceLoopHandling? referenceLoopHandling = this._referenceLoopHandling;
				if (referenceLoopHandling == null)
				{
					return ReferenceLoopHandling.Error;
				}
				return referenceLoopHandling.GetValueOrDefault();
			}
			set
			{
				this._referenceLoopHandling = new ReferenceLoopHandling?(value);
			}
		}

		/// <summary>
		/// Gets or sets the object creation handling used when deserializing this property.
		/// </summary>
		/// <value>The object creation handling.</value>
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x00003038 File Offset: 0x00001238
		// (set) Token: 0x060000A1 RID: 161 RVA: 0x0000305E File Offset: 0x0000125E
		public ObjectCreationHandling ObjectCreationHandling
		{
			get
			{
				ObjectCreationHandling? objectCreationHandling = this._objectCreationHandling;
				if (objectCreationHandling == null)
				{
					return ObjectCreationHandling.Auto;
				}
				return objectCreationHandling.GetValueOrDefault();
			}
			set
			{
				this._objectCreationHandling = new ObjectCreationHandling?(value);
			}
		}

		/// <summary>
		/// Gets or sets the type name handling used when serializing this property.
		/// </summary>
		/// <value>The type name handling.</value>
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x0000306C File Offset: 0x0000126C
		// (set) Token: 0x060000A3 RID: 163 RVA: 0x00003092 File Offset: 0x00001292
		public TypeNameHandling TypeNameHandling
		{
			get
			{
				TypeNameHandling? typeNameHandling = this._typeNameHandling;
				if (typeNameHandling == null)
				{
					return TypeNameHandling.None;
				}
				return typeNameHandling.GetValueOrDefault();
			}
			set
			{
				this._typeNameHandling = new TypeNameHandling?(value);
			}
		}

		/// <summary>
		/// Gets or sets whether this property's value is serialized as a reference.
		/// </summary>
		/// <value>Whether this property's value is serialized as a reference.</value>
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x000030A0 File Offset: 0x000012A0
		// (set) Token: 0x060000A5 RID: 165 RVA: 0x000030C6 File Offset: 0x000012C6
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
		/// Gets or sets the order of serialization of a member.
		/// </summary>
		/// <value>The numeric order of serialization.</value>
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x000030D4 File Offset: 0x000012D4
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x000030FA File Offset: 0x000012FA
		public int Order
		{
			get
			{
				int? order = this._order;
				if (order == null)
				{
					return 0;
				}
				return order.GetValueOrDefault();
			}
			set
			{
				this._order = new int?(value);
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether this property is required.
		/// </summary>
		/// <value>
		/// 	A value indicating whether this property is required.
		/// </value>
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x00003108 File Offset: 0x00001308
		// (set) Token: 0x060000A9 RID: 169 RVA: 0x0000312E File Offset: 0x0000132E
		public Required Required
		{
			get
			{
				Required? required = this._required;
				if (required == null)
				{
					return Required.Default;
				}
				return required.GetValueOrDefault();
			}
			set
			{
				this._required = new Required?(value);
			}
		}

		/// <summary>
		/// Gets or sets the name of the property.
		/// </summary>
		/// <value>The name of the property.</value>
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000AA RID: 170 RVA: 0x0000313C File Offset: 0x0000133C
		// (set) Token: 0x060000AB RID: 171 RVA: 0x00003144 File Offset: 0x00001344
		public string PropertyName { get; set; }

		/// <summary>
		/// Gets or sets the reference loop handling used when serializing the property's collection items.
		/// </summary>
		/// <value>The collection's items reference loop handling.</value>
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000AC RID: 172 RVA: 0x00003150 File Offset: 0x00001350
		// (set) Token: 0x060000AD RID: 173 RVA: 0x00003176 File Offset: 0x00001376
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
		/// Gets or sets the type name handling used when serializing the property's collection items.
		/// </summary>
		/// <value>The collection's items type name handling.</value>
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000AE RID: 174 RVA: 0x00003184 File Offset: 0x00001384
		// (set) Token: 0x060000AF RID: 175 RVA: 0x000031AA File Offset: 0x000013AA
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
		/// Gets or sets whether this property's collection items are serialized as a reference.
		/// </summary>
		/// <value>Whether this property's collection items are serialized as a reference.</value>
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x000031B8 File Offset: 0x000013B8
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x000031DE File Offset: 0x000013DE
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
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.JsonPropertyAttribute" /> class.
		/// </summary>
		// Token: 0x060000B2 RID: 178 RVA: 0x000031EC File Offset: 0x000013EC
		public JsonPropertyAttribute()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.JsonPropertyAttribute" /> class with the specified name.
		/// </summary>
		/// <param name="propertyName">Name of the property.</param>
		// Token: 0x060000B3 RID: 179 RVA: 0x000031F4 File Offset: 0x000013F4
		public JsonPropertyAttribute(string propertyName)
		{
			this.PropertyName = propertyName;
		}

		// Token: 0x04000044 RID: 68
		internal NullValueHandling? _nullValueHandling;

		// Token: 0x04000045 RID: 69
		internal DefaultValueHandling? _defaultValueHandling;

		// Token: 0x04000046 RID: 70
		internal ReferenceLoopHandling? _referenceLoopHandling;

		// Token: 0x04000047 RID: 71
		internal ObjectCreationHandling? _objectCreationHandling;

		// Token: 0x04000048 RID: 72
		internal TypeNameHandling? _typeNameHandling;

		// Token: 0x04000049 RID: 73
		internal bool? _isReference;

		// Token: 0x0400004A RID: 74
		internal int? _order;

		// Token: 0x0400004B RID: 75
		internal Required? _required;

		// Token: 0x0400004C RID: 76
		internal bool? _itemIsReference;

		// Token: 0x0400004D RID: 77
		internal ReferenceLoopHandling? _itemReferenceLoopHandling;

		// Token: 0x0400004E RID: 78
		internal TypeNameHandling? _itemTypeNameHandling;
	}
}
