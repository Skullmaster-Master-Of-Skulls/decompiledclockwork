using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class to provide additional serialization information to the <see cref="T:Microsoft.Data.OData.ODataMessageWriter" /> for an <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLinks" />.
	/// </summary>
	// Token: 0x0200011C RID: 284
	public sealed class ODataEntityReferenceLinksSerializationInfo
	{
		/// <summary>
		/// The source entity set name of the navigation property. Should be fully qualified if the entity set is not in the default container.
		/// </summary>
		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x0600079D RID: 1949 RVA: 0x00019BA5 File Offset: 0x00017DA5
		// (set) Token: 0x0600079E RID: 1950 RVA: 0x00019BAD File Offset: 0x00017DAD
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
		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x0600079F RID: 1951 RVA: 0x00019BC1 File Offset: 0x00017DC1
		// (set) Token: 0x060007A0 RID: 1952 RVA: 0x00019BC9 File Offset: 0x00017DC9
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
		/// The name of the navigation property to write the entity reference links for.
		/// </summary>
		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060007A1 RID: 1953 RVA: 0x00019BDD File Offset: 0x00017DDD
		// (set) Token: 0x060007A2 RID: 1954 RVA: 0x00019BE5 File Offset: 0x00017DE5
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
		/// Validates the <paramref name="serializationInfo" /> instance.
		/// </summary>
		/// <param name="serializationInfo">The serialization info instance to validate.</param>
		/// <returns>The <paramref name="serializationInfo" /> instance.</returns>
		// Token: 0x060007A3 RID: 1955 RVA: 0x00019BF9 File Offset: 0x00017DF9
		internal static ODataEntityReferenceLinksSerializationInfo Validate(ODataEntityReferenceLinksSerializationInfo serializationInfo)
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
		// Token: 0x040002D9 RID: 729
		private string sourceEntitySetName;

		/// <summary>
		/// The fully qualified type name of the declaring entity type of the navigation property if the declaring entity type is not the base type of the source entity set.
		/// Should be null if the declaring entity type is the base type of the source entity set.
		/// </summary>
		// Token: 0x040002DA RID: 730
		private string typecast;

		/// <summary>
		/// The name of the navigation property to write the entity reference links for.
		/// </summary>
		// Token: 0x040002DB RID: 731
		private string navigationPropertyName;
	}
}
