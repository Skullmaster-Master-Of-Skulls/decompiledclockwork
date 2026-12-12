using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Represents the value of a property.
	/// </summary>
	// Token: 0x0200008A RID: 138
	public abstract class ODataValue : ODataAnnotatable
	{
		/// <summary>
		/// Indicates whether the given value is a null value.
		/// </summary>
		/// <value> true if the value is an ODataNullValue, false otherwise. </value>
		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000341 RID: 833 RVA: 0x0000B63E File Offset: 0x0000983E
		internal virtual bool IsNullValue
		{
			get
			{
				return false;
			}
		}
	}
}
