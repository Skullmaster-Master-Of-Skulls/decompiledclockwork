using System;

namespace Newtonsoft.Json
{
	/// <summary>
	/// Instructs the <see cref="T:Newtonsoft.Json.JsonSerializer" /> how to serialize the object.
	/// </summary>
	// Token: 0x02000017 RID: 23
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface, AllowMultiple = false)]
	public sealed class JsonObjectAttribute : JsonContainerAttribute
	{
		/// <summary>
		/// Gets or sets the member serialization.
		/// </summary>
		/// <value>The member serialization.</value>
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000084 RID: 132 RVA: 0x00002C68 File Offset: 0x00000E68
		// (set) Token: 0x06000085 RID: 133 RVA: 0x00002C70 File Offset: 0x00000E70
		public MemberSerialization MemberSerialization
		{
			get
			{
				return this._memberSerialization;
			}
			set
			{
				this._memberSerialization = value;
			}
		}

		/// <summary>
		/// Gets or sets a value that indicates whether the object's properties are required.
		/// </summary>
		/// <value>
		/// 	A value indicating whether the object's properties are required.
		/// </value>
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00002C7C File Offset: 0x00000E7C
		// (set) Token: 0x06000087 RID: 135 RVA: 0x00002CA2 File Offset: 0x00000EA2
		public Required ItemRequired
		{
			get
			{
				Required? itemRequired = this._itemRequired;
				if (itemRequired == null)
				{
					return Required.Default;
				}
				return itemRequired.GetValueOrDefault();
			}
			set
			{
				this._itemRequired = new Required?(value);
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.JsonObjectAttribute" /> class.
		/// </summary>
		// Token: 0x06000088 RID: 136 RVA: 0x00002CB0 File Offset: 0x00000EB0
		public JsonObjectAttribute()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.JsonObjectAttribute" /> class with the specified member serialization.
		/// </summary>
		/// <param name="memberSerialization">The member serialization.</param>
		// Token: 0x06000089 RID: 137 RVA: 0x00002CB8 File Offset: 0x00000EB8
		public JsonObjectAttribute(MemberSerialization memberSerialization)
		{
			this.MemberSerialization = memberSerialization;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.JsonObjectAttribute" /> class with the specified container Id.
		/// </summary>
		/// <param name="id">The container Id.</param>
		// Token: 0x0600008A RID: 138 RVA: 0x00002CC7 File Offset: 0x00000EC7
		public JsonObjectAttribute(string id)
			: base(id)
		{
		}

		// Token: 0x04000038 RID: 56
		private MemberSerialization _memberSerialization;

		// Token: 0x04000039 RID: 57
		internal Required? _itemRequired;
	}
}
