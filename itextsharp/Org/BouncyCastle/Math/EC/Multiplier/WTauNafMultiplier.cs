using System;
using Org.BouncyCastle.Math.EC.Abc;

namespace Org.BouncyCastle.Math.EC.Multiplier
{
	/// Class implementing the WTNAF (Window
	/// <code>τ</code>-adic Non-Adjacent Form) algorithm.
	// Token: 0x020002EA RID: 746
	internal class WTauNafMultiplier : ECMultiplier
	{
		/// Multiplies a {@link org.bouncycastle.math.ec.F2mPoint F2mPoint}
		/// by <code>k</code> using the reduced <code>τ</code>-adic NAF (RTNAF)
		/// method.
		/// @param p The F2mPoint to multiply.
		/// @param k The integer by which to multiply <code>k</code>.
		/// @return <code>p</code> multiplied by <code>k</code>.
		// Token: 0x06001B9E RID: 7070 RVA: 0x000A590C File Offset: 0x000A490C
		public ECPoint Multiply(ECPoint point, BigInteger k, PreCompInfo preCompInfo)
		{
			if (!(point is F2mPoint))
			{
				throw new ArgumentException("Only F2mPoint can be used in WTauNafMultiplier");
			}
			F2mPoint f2mPoint = (F2mPoint)point;
			F2mCurve f2mCurve = (F2mCurve)f2mPoint.Curve;
			int m = f2mCurve.M;
			sbyte b = (sbyte)f2mCurve.A.ToBigInteger().IntValue;
			sbyte mu = f2mCurve.GetMu();
			BigInteger[] si = f2mCurve.GetSi();
			ZTauElement ztauElement = Tnaf.PartModReduction(k, m, b, si, mu, 10);
			return this.MultiplyWTnaf(f2mPoint, ztauElement, preCompInfo, b, mu);
		}

		/// Multiplies a {@link org.bouncycastle.math.ec.F2mPoint F2mPoint}
		/// by an element <code>λ</code> of <code><b>Z</b>[τ]</code> using
		/// the <code>τ</code>-adic NAF (TNAF) method.
		/// @param p The F2mPoint to multiply.
		/// @param lambda The element <code>λ</code> of
		/// <code><b>Z</b>[τ]</code> of which to compute the
		/// <code>[τ]</code>-adic NAF.
		/// @return <code>p</code> multiplied by <code>λ</code>.
		// Token: 0x06001B9F RID: 7071 RVA: 0x000A5988 File Offset: 0x000A4988
		private F2mPoint MultiplyWTnaf(F2mPoint p, ZTauElement lambda, PreCompInfo preCompInfo, sbyte a, sbyte mu)
		{
			ZTauElement[] array;
			if (a == 0)
			{
				array = Tnaf.Alpha0;
			}
			else
			{
				array = Tnaf.Alpha1;
			}
			BigInteger tw = Tnaf.GetTw(mu, 4);
			sbyte[] array2 = Tnaf.TauAdicWNaf(mu, lambda, 4, BigInteger.ValueOf(16L), tw, array);
			return WTauNafMultiplier.MultiplyFromWTnaf(p, array2, preCompInfo);
		}

		/// Multiplies a {@link org.bouncycastle.math.ec.F2mPoint F2mPoint}
		/// by an element <code>λ</code> of <code><b>Z</b>[τ]</code>
		/// using the window <code>τ</code>-adic NAF (TNAF) method, given the
		/// WTNAF of <code>λ</code>.
		/// @param p The F2mPoint to multiply.
		/// @param u The the WTNAF of <code>λ</code>..
		/// @return <code>λ * p</code>
		// Token: 0x06001BA0 RID: 7072 RVA: 0x000A59CC File Offset: 0x000A49CC
		private static F2mPoint MultiplyFromWTnaf(F2mPoint p, sbyte[] u, PreCompInfo preCompInfo)
		{
			F2mCurve f2mCurve = (F2mCurve)p.Curve;
			sbyte b = (sbyte)f2mCurve.A.ToBigInteger().IntValue;
			F2mPoint[] array;
			if (preCompInfo == null || !(preCompInfo is WTauNafPreCompInfo))
			{
				array = Tnaf.GetPreComp(p, b);
				p.SetPreCompInfo(new WTauNafPreCompInfo(array));
			}
			else
			{
				array = ((WTauNafPreCompInfo)preCompInfo).GetPreComp();
			}
			F2mPoint f2mPoint = (F2mPoint)p.Curve.Infinity;
			for (int i = u.Length - 1; i >= 0; i--)
			{
				f2mPoint = Tnaf.Tau(f2mPoint);
				if (u[i] != 0)
				{
					if (u[i] > 0)
					{
						f2mPoint = f2mPoint.AddSimple(array[(int)u[i]]);
					}
					else
					{
						f2mPoint = f2mPoint.SubtractSimple(array[(int)(-(int)u[i])]);
					}
				}
			}
			return f2mPoint;
		}
	}
}
