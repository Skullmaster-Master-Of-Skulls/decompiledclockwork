using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class to provide additional serialization information to the <see cref="T:Microsoft.Data.OData.ODataCollectionWriter" /> for an <see cref="T:Microsoft.Data.OData.ODataCollectionStart" />.
	/// </summary>
	// Token: 0x0200011B RID: 283
	public sealed class ODataCollectionStartSerializationInfo
	{
		/// <summary>
		/// The fully qualified type name of the collection to be written.
		/// </summary>
		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000799 RID: 1945 RVA: 0x00019B64 File Offset: 0x00017D64
		// (set) Token: 0x0600079A RID: 1946 RVA: 0x00019B6C File Offset: 0x00017D6C
		public string CollectionTypeName
		{
			get
			{
				return this.collectionTypeName;
			}
			set
			{
				ExceptionUtils.CheckArgumentStringNotNullOrEmpty(value, "CollectionTypeName");
				ValidationUtils.ValidateCollectionTypeName(value);
				this.collectionTypeName = value;
			}
		}

		/// <summary>
		/// Validates the <paramref name="serializationInfo" /> instance.
		/// </summary>
		/// <param name="serializationInfo">The serialization info instance to validate.</param>
		/// <returns>The <paramref name="serializationInfo" /> instance.</returns>
		// Token: 0x0600079B RID: 1947 RVA: 0x00019B87 File Offset: 0x00017D87
		internal static ODataCollectionStartSerializationInfo Validate(ODataCollectionStartSerializationInfo serializationInfo)
		{
			if (serializationInfo != null)
			{
				ExceptionUtils.CheckArgumentNotNull<string>(serializationInfo.CollectionTypeName, "serializationInfo.CollectionTypeName");
			}
			return serializationInfo;
		}

		/// <summary>
		/// The fully qualified type name of the collection to be written.
		/// </summary>
		// Token: 0x040002D8 RID: 728
		private string collectionTypeName;
	}
}
