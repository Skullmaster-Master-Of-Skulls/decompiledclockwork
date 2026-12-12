using System;

namespace Microsoft.Data.Edm
{
	/// <summary>
	/// Enumerates the multiplicities of EDM navigation properties.
	/// </summary>
	// Token: 0x020001BF RID: 447
	public enum EdmMultiplicity
	{
		/// <summary>
		/// The Multiplicity of the association end is unknown.
		/// </summary>
		// Token: 0x040004F9 RID: 1273
		Unknown,
		/// <summary>
		/// The Multiplicity of the association end is zero or one.
		/// </summary>
		// Token: 0x040004FA RID: 1274
		ZeroOrOne,
		/// <summary>
		/// The Multiplicity of the association end is one.
		/// </summary>
		// Token: 0x040004FB RID: 1275
		One,
		/// <summary>
		/// The Multiplicity of the association end is many.
		/// </summary>
		// Token: 0x040004FC RID: 1276
		Many
	}
}
