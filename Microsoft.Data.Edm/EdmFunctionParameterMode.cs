using System;

namespace Microsoft.Data.Edm
{
	/// <summary>
	/// Enumerates the modes of parameters of EDM functions.
	/// </summary>
	// Token: 0x020001BE RID: 446
	public enum EdmFunctionParameterMode
	{
		/// <summary>
		/// Denotes that a parameter with an unknown or error directionality.
		/// </summary>
		// Token: 0x040004F4 RID: 1268
		None,
		/// <summary>
		/// Denotes that a parameter is used for input.
		/// </summary>
		// Token: 0x040004F5 RID: 1269
		In,
		/// <summary>
		/// Denotes that a parameter is used for output.
		/// </summary>
		// Token: 0x040004F6 RID: 1270
		Out,
		/// <summary>
		/// Denotes that a parameter is used for input and output.
		/// </summary>
		// Token: 0x040004F7 RID: 1271
		InOut
	}
}
