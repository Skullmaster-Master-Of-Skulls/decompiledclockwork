using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Represents the unknown typed value of a property, not including null value.
	/// </summary>
	// Token: 0x02000100 RID: 256
	public sealed class ODataUntypedValue : ODataAnnotatable
	{
		/// <summary>
		/// Gets or sets raw Json string.
		/// </summary>
		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060006D7 RID: 1751 RVA: 0x00018280 File Offset: 0x00016480
		// (set) Token: 0x060006D8 RID: 1752 RVA: 0x00018288 File Offset: 0x00016488
		public string RawJson { get; set; }
	}
}
