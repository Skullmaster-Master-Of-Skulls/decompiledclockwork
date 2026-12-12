using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class to provide additional serialization information to the <see cref="T:Microsoft.Data.OData.ODataWriter" /> for an <see cref="T:Microsoft.Data.OData.ODataEntry" />.
	/// </summary>
	// Token: 0x02000120 RID: 288
	public sealed class ODataFeedAndEntrySerializationInfo
	{
		/// <summary>
		/// The entity set name of the entry to be written. Should be fully qualified if the entity set is not in the default container.
		/// </summary>
		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060007B2 RID: 1970 RVA: 0x00019CD3 File Offset: 0x00017ED3
		// (set) Token: 0x060007B3 RID: 1971 RVA: 0x00019CDB File Offset: 0x00017EDB
		public string EntitySetName
		{
			get
			{
				return this.entitySetName;
			}
			set
			{
				ExceptionUtils.CheckArgumentStringNotNullOrEmpty(value, "EntitySetName");
				this.entitySetName = value;
			}
		}

		/// <summary>
		/// The namespace qualified element type name of the entity set.
		/// </summary>
		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060007B4 RID: 1972 RVA: 0x00019CEF File Offset: 0x00017EEF
		// (set) Token: 0x060007B5 RID: 1973 RVA: 0x00019CF7 File Offset: 0x00017EF7
		public string EntitySetElementTypeName
		{
			get
			{
				return this.entitySetElementTypeName;
			}
			set
			{
				ExceptionUtils.CheckArgumentStringNotNullOrEmpty(value, "EntitySetElementTypeName");
				this.entitySetElementTypeName = value;
			}
		}

		/// <summary>
		/// The namespace qualified type name of the expected entity type.
		/// </summary>
		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060007B6 RID: 1974 RVA: 0x00019D0B File Offset: 0x00017F0B
		// (set) Token: 0x060007B7 RID: 1975 RVA: 0x00019D1D File Offset: 0x00017F1D
		public string ExpectedTypeName
		{
			get
			{
				return this.expectedTypeName ?? this.EntitySetElementTypeName;
			}
			set
			{
				ExceptionUtils.CheckArgumentStringNotEmpty(value, "ExpectedTypeName");
				this.expectedTypeName = value;
			}
		}

		/// <summary>
		/// Validates the <paramref name="serializationInfo" /> instance.
		/// </summary>
		/// <param name="serializationInfo">The serialization info instance to validate.</param>
		/// <returns>The <paramref name="serializationInfo" /> instance.</returns>
		// Token: 0x060007B8 RID: 1976 RVA: 0x00019D31 File Offset: 0x00017F31
		internal static ODataFeedAndEntrySerializationInfo Validate(ODataFeedAndEntrySerializationInfo serializationInfo)
		{
			if (serializationInfo != null)
			{
				ExceptionUtils.CheckArgumentNotNull<string>(serializationInfo.EntitySetName, "serializationInfo.EntitySetName");
				ExceptionUtils.CheckArgumentNotNull<string>(serializationInfo.EntitySetElementTypeName, "serializationInfo.EntitySetElementTypeName");
			}
			return serializationInfo;
		}

		/// <summary>
		/// The entity set name of the entry to be written. Should be fully qualified if the entity set is not in the default container.
		/// </summary>
		// Token: 0x040002E6 RID: 742
		private string entitySetName;

		/// <summary>
		/// The namespace qualified element type name of the entity set.
		/// </summary>
		// Token: 0x040002E7 RID: 743
		private string entitySetElementTypeName;

		/// <summary>
		/// The namespace qualified type name of the expected entity type.
		/// </summary>
		// Token: 0x040002E8 RID: 744
		private string expectedTypeName;
	}
}
