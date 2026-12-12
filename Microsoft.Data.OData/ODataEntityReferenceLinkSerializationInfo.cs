using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class to provide additional serialization information to the <see cref="T:Microsoft.Data.OData.ODataMessageWriter" /> for an <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLink" />.
	/// </summary>
	// Token: 0x0200011D RID: 285
	public sealed class ODataEntityReferenceLinkSerializationInfo
	{
		/// <summary>
		/// The source entity set name of the navigation property. Should be fully qualified if the entity set is not in the default container.
		/// </summary>
		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060007A5 RID: 1957 RVA: 0x00019C27 File Offset: 0x00017E27
		// (set) Token: 0x060007A6 RID: 1958 RVA: 0x00019C2F File Offset: 0x00017E2F
		public string SourceEntitySetName
		{
			get
			{
				return this.sourceEntitySetName;
			}
			set
			{
				ExceptionUtils.CheckArgumentStringNotNullOrEmpty(value, "SourceEntitySetName");
				this.sourceEntitySetName = value;
			}
		}

		/// <summary>
		/// The fully qualified type name of the declaring entity type of the navigation property if the declaring entity type is not the base type of the source entity set.
		/// Should be null if the declaring entity type is the base type of the source entity set.
		/// </summary>
		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060007A7 RID: 1959 RVA: 0x00019C43 File Offset: 0x00017E43
		// (set) Token: 0x060007A8 RID: 1960 RVA: 0x00019C4B File Offset: 0x00017E4B
		public string Typecast
		{
			get
			{
				return this.typecast;
			}
			set
			{
				ExceptionUtils.CheckArgumentStringNotEmpty(value, "Typecast");
				this.typecast = value;
			}
		}

		/// <summary>
		/// The name of the navigation property to write the entity reference link for.
		/// </summary>
		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060007A9 RID: 1961 RVA: 0x00019C5F File Offset: 0x00017E5F
		// (set) Token: 0x060007AA RID: 1962 RVA: 0x00019C67 File Offset: 0x00017E67
		public string NavigationPropertyName
		{
			get
			{
				return this.navigationPropertyName;
			}
			set
			{
				ExceptionUtils.CheckArgumentStringNotNullOrEmpty(value, "NavigationPropertyName");
				this.navigationPropertyName = value;
			}
		}

		/// <summary>
		/// true if the navigation property navigates to a collection of entities; false otherwise.
		/// </summary>
		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060007AB RID: 1963 RVA: 0x00019C7B File Offset: 0x00017E7B
		// (set) Token: 0x060007AC RID: 1964 RVA: 0x00019C83 File Offset: 0x00017E83
		public bool IsCollectionNavigationProperty { get; set; }

		/// <summary>
		/// Validates the <paramref name="serializationInfo" /> instance.
		/// </summary>
		/// <param name="serializationInfo">The serialization info instance to validate.</param>
		/// <returns>The <paramref name="serializationInfo" /> instance.</returns>
		// Token: 0x060007AD RID: 1965 RVA: 0x00019C8C File Offset: 0x00017E8C
		internal static ODataEntityReferenceLinkSerializationInfo Validate(ODataEntityReferenceLinkSerializationInfo serializationInfo)
		{
			if (serializationInfo != null)
			{
				ExceptionUtils.CheckArgumentNotNull<string>(serializationInfo.SourceEntitySetName, "serializationInfo.SourceEntitySetName");
				ExceptionUtils.CheckArgumentNotNull<string>(serializationInfo.NavigationPropertyName, "serializationInfo.NavigationPropertyName");
			}
			return serializationInfo;
		}

		/// <summary>
		/// The source entity set name of the navigation property. Should be fully qualified if the entity set is not in the default container.
		/// </summary>
		// Token: 0x040002DC RID: 732
		private string sourceEntitySetName;

		/// <summary>
		/// The fully qualified type name of the declaring entity type of the navigation property if the declaring entity type is not the base type of the source entity set.
		/// Should be null if the declaring entity type is the base type of the source entity set.
		/// </summary>
		// Token: 0x040002DD RID: 733
		private string typecast;

		/// <summary>
		/// The name of the navigation property to write the entity reference link for.
		/// </summary>
		// Token: 0x040002DE RID: 734
		private string navigationPropertyName;
	}
}
