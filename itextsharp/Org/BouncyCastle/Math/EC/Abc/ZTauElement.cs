using System;

namespace Org.BouncyCastle.Math.EC.Abc
{
	/// Class representing an element of <code><b>Z</b>[τ]</code>. Let
	/// <code>λ</code> be an element of <code><b>Z</b>[τ]</code>. Then
	/// <code>λ</code> is given as <code>λ = u + vτ</code>. The
	/// components <code>u</code> and <code>v</code> may be used directly, there
	/// are no accessor methods.
	/// Immutable class.
	// Token: 0x02000118 RID: 280
	internal class ZTauElement
	{
		/// Constructor for an element <code>λ</code> of
		/// <code><b>Z</b>[τ]</code>.
		/// @param u The "real" part of <code>λ</code>.
		/// @param v The "<code>τ</code>-adic" part of
		/// <code>λ</code>.
		// Token: 0x06000A7C RID: 2684 RVA: 0x0003791B File Offset: 0x0003691B
		public ZTauElement(BigInteger u, BigInteger v)
		{
			this.u = u;
			this.v = v;
		}

		/// The "real" part of <code>λ</code>.
		// Token: 0x0400086F RID: 2159
		public readonly BigInteger u;

		/// The "<code>τ</code>-adic" part of <code>λ</code>.
		// Token: 0x04000870 RID: 2160
		public readonly BigInteger v;
	}
}
