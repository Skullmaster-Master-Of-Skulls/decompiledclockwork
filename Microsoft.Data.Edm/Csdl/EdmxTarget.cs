using System;

namespace Microsoft.Data.Edm.Csdl
{
	/// <summary>
	/// Specifies what target of an EDMX file.
	/// </summary>
	// Token: 0x02000005 RID: 5
	public enum EdmxTarget
	{
		/// <summary>
		/// The target is Entity Framework.
		/// </summary>
		// Token: 0x04000006 RID: 6
		EntityFramework,
		/// <summary>
		/// The target is OData.
		/// </summary>
		// Token: 0x04000007 RID: 7
		OData
	}
}
