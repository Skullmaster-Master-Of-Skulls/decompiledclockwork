using System;
using System.Diagnostics;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Represents an entity reference link (the result of a $link query).
	/// </summary>
	// Token: 0x0200025E RID: 606
	[DebuggerDisplay("{Url.OriginalString}")]
	public sealed class ODataEntityReferenceLink : ODataItem
	{
		/// <summary>Gets or sets the URI representing the URL of the referenced entity.</summary>
		/// <returns>The URI representing the URL of the referenced entity.</returns>
		/// <remarks>This URL should be usable to retrieve or modify the referenced entity.</remarks>
		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06001404 RID: 5124 RVA: 0x0004B6CF File Offset: 0x000498CF
		// (set) Token: 0x06001405 RID: 5125 RVA: 0x0004B6D7 File Offset: 0x000498D7
		public Uri Url { get; set; }

		/// <summary>
		/// Provides additional serialization information to the <see cref="T:Microsoft.Data.OData.ODataMessageWriter" /> for this <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLink" />.
		/// </summary>
		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06001406 RID: 5126 RVA: 0x0004B6E0 File Offset: 0x000498E0
		// (set) Token: 0x06001407 RID: 5127 RVA: 0x0004B6E8 File Offset: 0x000498E8
		internal ODataEntityReferenceLinkSerializationInfo SerializationInfo
		{
			get
			{
				return this.serializationInfo;
			}
			set
			{
				this.serializationInfo = ODataEntityReferenceLinkSerializationInfo.Validate(value);
			}
		}

		/// <summary>
		/// Provides additional serialization information to the <see cref="T:Microsoft.Data.OData.ODataMessageWriter" /> for this <see cref="T:Microsoft.Data.OData.ODataEntityReferenceLink" />.
		/// </summary>
		// Token: 0x0400071E RID: 1822
		private ODataEntityReferenceLinkSerializationInfo serializationInfo;
	}
}
