using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Extension methods on the OData object model.
	/// </summary>
	// Token: 0x0200011A RID: 282
	public static class ODataObjectModelExtensions
	{
		/// <summary>
		/// Provide additional serialization information to the <see cref="T:Microsoft.Data.OData.ODataWriter" /> for <paramref name="feed" />.
		/// </summary>
		/// <param name="feed">The instance to set the serialization info.</param>
		/// <param name="serializationInfo">The serialization info to set.</param>
		// Token: 0x06000793 RID: 1939 RVA: 0x00019AEC File Offset: 0x00017CEC
		public static void SetSerializationInfo(this ODataFeed feed, ODataFeedAndEntrySerializationInfo serializationInfo)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataFeed>(feed, "feed");
			feed.SerializationInfo = serializationInfo;
		}

		/// <summary>
		/// Provide additional serialization information to the <see cref="T:Microsoft.Data.OData.ODataWriter" /> for <paramref name="entry" />.
		/// </summary>
		/// <param name="entry">The instance to set the serialization info.</param>
		/// <param name="serializationInfo">The serialization info to set.</param>
		// Token: 0x06000794 RID: 1940 RVA: 0x00019B00 File Offset: 0x00017D00
		public static void SetSerializationInfo(this ODataEntry entry, ODataFeedAndEntrySerializationInfo serializationInfo)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataEntry>(entry, "entry");
			entry.SerializationInfo = serializationInfo;
		}

		/// <summary>
		/// Provide additional serialization information to the <see cref="T:Microsoft.Data.OData.ODataWriter" /> for <paramref name="property" />.
		/// </summary>
		/// <param name="property">The instance to set the serialization info.</param>
		/// <param name="serializationInfo">The serialization info to set.</param>
		// Token: 0x06000795 RID: 1941 RVA: 0x00019B14 File Offset: 0x00017D14
		public static void SetSerializationInfo(this ODataProperty property, ODataPropertySerializationInfo serializationInfo)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataProperty>(property, "property");
			property.SerializationInfo = serializationInfo;
		}

		/// <summary>
		/// Provide additional serialization information to the <see cref="T:Microsoft.Data.OData.ODataCollectionWriter" /> for <paramref name="collectionStart" />.
		/// </summary>
		/// <param name="collectionStart">The instance to set the serialization info.</param>
		/// <param name="serializationInfo">The serialization info to set.</param>
		// Token: 0x06000796 RID: 1942 RVA: 0x00019B28 File Offset: 0x00017D28
		public static void SetSerializationInfo(this ODataCollectionStart collectionStart, ODataCollectionStartSerializationInfo serializationInfo)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataCollectionStart>(collectionStart, "collectionStart");
			collectionStart.SerializationInfo = serializationInfo;
		}

		/// <summary>
		/// Provide additional serialization information to the <see cref="T:Microsoft.Data.OData.ODataMessageWriter" /> for <paramref name="entityReferenceLink" />.
		/// </summary>
		/// <param name="entityReferenceLink">The instance to set the serialization info.</param>
		/// <param name="serializationInfo">The serialization info to set.</param>
		// Token: 0x06000797 RID: 1943 RVA: 0x00019B3C File Offset: 0x00017D3C
		public static void SetSerializationInfo(this ODataEntityReferenceLink entityReferenceLink, ODataEntityReferenceLinkSerializationInfo serializationInfo)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataEntityReferenceLink>(entityReferenceLink, "entityReferenceLink");
			entityReferenceLink.SerializationInfo = serializationInfo;
		}

		/// <summary>
		/// Provide additional serialization information to the <see cref="T:Microsoft.Data.OData.ODataMessageWriter" /> for <paramref name="entityReferenceLinks" />.
		/// </summary>
		/// <param name="entityReferenceLinks">The instance to set the serialization info.</param>
		/// <param name="serializationInfo">The serialization info to set.</param>
		// Token: 0x06000798 RID: 1944 RVA: 0x00019B50 File Offset: 0x00017D50
		public static void SetSerializationInfo(this ODataEntityReferenceLinks entityReferenceLinks, ODataEntityReferenceLinksSerializationInfo serializationInfo)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataEntityReferenceLinks>(entityReferenceLinks, "entityReferenceLinks");
			entityReferenceLinks.SerializationInfo = serializationInfo;
		}
	}
}
