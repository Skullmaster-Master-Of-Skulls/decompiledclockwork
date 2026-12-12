using System;

namespace System.Data.Entity.Core.Metadata.Edm
{
	/// <summary>
	/// DataSpace
	/// </summary>
	// Token: 0x020004B6 RID: 1206
	public enum DataSpace
	{
		/// <summary>
		/// OSpace indicates the item in the clr space
		/// </summary>
		// Token: 0x04001061 RID: 4193
		OSpace,
		/// <summary>
		/// CSpace indicates the item in the CSpace - edm primitive types +
		/// types defined in csdl
		/// </summary>
		// Token: 0x04001062 RID: 4194
		CSpace,
		/// <summary>
		/// SSpace indicates the item in the SSpace
		/// </summary>
		// Token: 0x04001063 RID: 4195
		SSpace,
		/// <summary>
		/// Mapping between OSpace and CSpace
		/// </summary>
		// Token: 0x04001064 RID: 4196
		OCSpace,
		/// <summary>
		/// Mapping between CSpace and SSpace
		/// </summary>
		// Token: 0x04001065 RID: 4197
		CSSpace
	}
}
