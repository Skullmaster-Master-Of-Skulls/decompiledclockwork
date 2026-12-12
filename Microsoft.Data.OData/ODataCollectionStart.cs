using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// OData representation of a top-level collection.
	/// </summary>
	// Token: 0x0200023B RID: 571
	public sealed class ODataCollectionStart : ODataAnnotatable
	{
		/// <summary>Gets or sets the name of the collection (ATOM only).</summary>
		/// <returns>The name of the collection.</returns>
		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x0600124E RID: 4686 RVA: 0x00044F6D File Offset: 0x0004316D
		// (set) Token: 0x0600124F RID: 4687 RVA: 0x00044F75 File Offset: 0x00043175
		public string Name { get; set; }

		/// <summary>
		/// Provides additional serialization information to the <see cref="T:Microsoft.Data.OData.ODataCollectionWriter" /> for this <see cref="T:Microsoft.Data.OData.ODataCollectionStart" />.
		/// </summary>
		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06001250 RID: 4688 RVA: 0x00044F7E File Offset: 0x0004317E
		// (set) Token: 0x06001251 RID: 4689 RVA: 0x00044F86 File Offset: 0x00043186
		internal ODataCollectionStartSerializationInfo SerializationInfo
		{
			get
			{
				return this.serializationInfo;
			}
			set
			{
				this.serializationInfo = ODataCollectionStartSerializationInfo.Validate(value);
			}
		}

		/// <summary>
		/// Provides additional serialization information to the <see cref="T:Microsoft.Data.OData.ODataCollectionWriter" /> for this <see cref="T:Microsoft.Data.OData.ODataCollectionStart" />.
		/// </summary>
		// Token: 0x04000698 RID: 1688
		private ODataCollectionStartSerializationInfo serializationInfo;
	}
}
