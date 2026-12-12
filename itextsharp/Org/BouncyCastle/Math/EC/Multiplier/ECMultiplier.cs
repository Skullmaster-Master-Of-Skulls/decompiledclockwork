using System;

namespace Org.BouncyCastle.Math.EC.Multiplier
{
	/// Interface for classes encapsulating a point multiplication algorithm
	/// for <code>ECPoint</code>s.
	// Token: 0x02000081 RID: 129
	internal interface ECMultiplier
	{
		/// Multiplies the <code>ECPoint p</code> by <code>k</code>, i.e.
		/// <code>p</code> is added <code>k</code> times to itself.
		/// @param p The <code>ECPoint</code> to be multiplied.
		/// @param k The factor by which <code>p</code> i multiplied.
		/// @return <code>p</code> multiplied by <code>k</code>.
		// Token: 0x0600041A RID: 1050
		ECPoint Multiply(ECPoint p, BigInteger k, PreCompInfo preCompInfo);
	}
}
