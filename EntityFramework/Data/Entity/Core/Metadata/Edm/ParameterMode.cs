using System;

namespace System.Data.Entity.Core.Metadata.Edm
{
	/// <summary>
	/// The enumeration defining the mode of a parameter
	/// </summary>
	// Token: 0x020004F4 RID: 1268
	public enum ParameterMode
	{
		/// <summary>
		/// In parameter
		/// </summary>
		// Token: 0x040011EC RID: 4588
		In,
		/// <summary>
		/// Out parameter
		/// </summary>
		// Token: 0x040011ED RID: 4589
		Out,
		/// <summary>
		/// Both in and out parameter
		/// </summary>
		// Token: 0x040011EE RID: 4590
		InOut,
		/// <summary>
		/// Return Parameter
		/// </summary>
		// Token: 0x040011EF RID: 4591
		ReturnValue
	}
}
