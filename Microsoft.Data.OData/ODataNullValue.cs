using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Represents a null property value.
	/// </summary>
	// Token: 0x02000151 RID: 337
	public sealed class ODataNullValue : ODataValue
	{
		/// <summary>
		/// Indicates whether the given value is a null value.
		/// </summary>
		/// <value> true, since this object always represents a null value. </value>
		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000918 RID: 2328 RVA: 0x0001CD1A File Offset: 0x0001AF1A
		internal override bool IsNullValue
		{
			get
			{
				return true;
			}
		}
	}
}
