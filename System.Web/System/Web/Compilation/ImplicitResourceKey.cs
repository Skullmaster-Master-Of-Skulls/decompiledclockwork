using System;

namespace System.Web.Compilation
{
	/// <summary>Contains fields that identify an implicit resource key.</summary>
	// Token: 0x02000843 RID: 2115
	public sealed class ImplicitResourceKey
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Compilation.ImplicitResourceKey" /> class. </summary>
		// Token: 0x06006491 RID: 25745 RVA: 0x000030B5 File Offset: 0x000012B5
		public ImplicitResourceKey()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Compilation.ImplicitResourceKey" /> class with the specified values for the <see cref="P:System.Web.Compilation.ImplicitResourceKey.Filter" />, <see cref="P:System.Web.Compilation.ImplicitResourceKey.KeyPrefix" /> and <see cref="P:System.Web.Compilation.ImplicitResourceKey.Property" /> properties.</summary>
		/// <param name="filter">The filter value of an implicit resource key.</param>
		/// <param name="keyPrefix">The prefix for identifying a group of properties.</param>
		/// <param name="property">A property and subproperty, if provided, for an implicit resource key.</param>
		// Token: 0x06006492 RID: 25746 RVA: 0x0016049E File Offset: 0x0015E69E
		public ImplicitResourceKey(string filter, string keyPrefix, string property)
		{
			this._filter = filter;
			this._keyPrefix = keyPrefix;
			this._property = property;
		}

		/// <summary>Gets or sets the filter value of an implicit resource key.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the filter value for the implicit resource expression.</returns>
		// Token: 0x17001C54 RID: 7252
		// (get) Token: 0x06006493 RID: 25747 RVA: 0x001604BB File Offset: 0x0015E6BB
		// (set) Token: 0x06006494 RID: 25748 RVA: 0x001604C3 File Offset: 0x0015E6C3
		public string Filter
		{
			get
			{
				return this._filter;
			}
			set
			{
				this._filter = value;
			}
		}

		/// <summary>Gets or sets the prefix for identifying a group of properties.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the prefix for an implicit resource expression.</returns>
		// Token: 0x17001C55 RID: 7253
		// (get) Token: 0x06006495 RID: 25749 RVA: 0x001604CC File Offset: 0x0015E6CC
		// (set) Token: 0x06006496 RID: 25750 RVA: 0x001604D4 File Offset: 0x0015E6D4
		public string KeyPrefix
		{
			get
			{
				return this._keyPrefix;
			}
			set
			{
				this._keyPrefix = value;
			}
		}

		/// <summary>Gets or sets a property and subproperty, if provided, for an implicit resource key.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the property and subproperty for an implicit resource expression.</returns>
		// Token: 0x17001C56 RID: 7254
		// (get) Token: 0x06006497 RID: 25751 RVA: 0x001604DD File Offset: 0x0015E6DD
		// (set) Token: 0x06006498 RID: 25752 RVA: 0x001604E5 File Offset: 0x0015E6E5
		public string Property
		{
			get
			{
				return this._property;
			}
			set
			{
				this._property = value;
			}
		}

		// Token: 0x040033EA RID: 13290
		private string _filter;

		// Token: 0x040033EB RID: 13291
		private string _keyPrefix;

		// Token: 0x040033EC RID: 13292
		private string _property;
	}
}
