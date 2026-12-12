using System;

namespace Newtonsoft.Json
{
	/// <summary>
	/// Instructs the <see cref="T:Newtonsoft.Json.JsonSerializer" /> how to serialize the collection.
	/// </summary>
	// Token: 0x0200000C RID: 12
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = false)]
	public sealed class JsonArrayAttribute : JsonContainerAttribute
	{
		/// <summary>
		/// Gets or sets a value indicating whether null items are allowed in the collection.
		/// </summary>
		/// <value><c>true</c> if null items are allowed in the collection; otherwise, <c>false</c>.</value>
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000006 RID: 6 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000007 RID: 7 RVA: 0x00002058 File Offset: 0x00000258
		public bool AllowNullItems
		{
			get
			{
				return this._allowNullItems;
			}
			set
			{
				this._allowNullItems = value;
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.JsonArrayAttribute" /> class.
		/// </summary>
		// Token: 0x06000008 RID: 8 RVA: 0x00002061 File Offset: 0x00000261
		public JsonArrayAttribute()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.JsonObjectAttribute" /> class with a flag indicating whether the array can contain null items.
		/// </summary>
		/// <param name="allowNullItems">A flag indicating whether the array can contain null items.</param>
		// Token: 0x06000009 RID: 9 RVA: 0x00002069 File Offset: 0x00000269
		public JsonArrayAttribute(bool allowNullItems)
		{
			this._allowNullItems = allowNullItems;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.JsonArrayAttribute" /> class with the specified container Id.
		/// </summary>
		/// <param name="id">The container Id.</param>
		// Token: 0x0600000A RID: 10 RVA: 0x00002078 File Offset: 0x00000278
		public JsonArrayAttribute(string id)
			: base(id)
		{
		}

		// Token: 0x0400001F RID: 31
		private bool _allowNullItems;
	}
}
