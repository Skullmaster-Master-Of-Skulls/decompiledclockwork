using System;
using Org.BouncyCastle.Math.EC.Abc;

namespace Org.BouncyCastle.Math.EC.Multiplier
{
	// Token: 0x02000546 RID: 1350
	public class WTauNafMultiplier : AbstractECMultiplier
	{
		// Token: 0x060028A6 RID: 10406 RVA: 0x000CE394 File Offset: 0x000CD394
		protected override ECPoint MultiplyPositive(ECPoint point, BigInteger k)
		{
			if (!(point is AbstractF2mPoint))
			{
				throw new ArgumentException("Only AbstractF2mPoint can be used in WTauNafMultiplier");
			}
			AbstractF2mPoint abstractF2mPoint = (AbstractF2mPoint)point;
			AbstractF2mCurve abstractF2mCurve = (AbstractF2mCurve)abstractF2mPoint.Curve;
			int fieldSize = abstractF2mCurve.FieldSize;
			sbyte b = (sbyte)abstractF2mCurve.A.ToBigInteger().IntValue;
			sbyte mu = Tnaf.GetMu((int)b);
			BigInteger[] si = abstractF2mCurve.GetSi();
			ZTauElement ztauElement = Tnaf.PartModReduction(k, fieldSize, b, si, mu, 10);
			return this.MultiplyWTnaf(abstractF2mPoint, ztauElement, abstractF2mCurve.GetPreCompInfo(abstractF2mPoint, WTauNafMultiplier.PRECOMP_NAME), b, mu);
		}

		// Token: 0x060028A7 RID: 10407 RVA: 0x000CE418 File Offset: 0x000CD418
		private AbstractF2mPoint MultiplyWTnaf(AbstractF2mPoint p, ZTauElement lambda, PreCompInfo preCompInfo, sbyte a, sbyte mu)
		{
			ZTauElement[] array = ((a == 0) ? Tnaf.Alpha0 : Tnaf.Alpha1);
			BigInteger tw = Tnaf.GetTw(mu, 4);
			sbyte[] array2 = Tnaf.TauAdicWNaf(mu, lambda, 4, BigInteger.ValueOf(16L), tw, array);
			return WTauNafMultiplier.MultiplyFromWTnaf(p, array2, preCompInfo);
		}

		// Token: 0x060028A8 RID: 10408 RVA: 0x000CE45C File Offset: 0x000CD45C
		private static AbstractF2mPoint MultiplyFromWTnaf(AbstractF2mPoint p, sbyte[] u, PreCompInfo preCompInfo)
		{
			AbstractF2mCurve abstractF2mCurve = (AbstractF2mCurve)p.Curve;
			sbyte b = (sbyte)abstractF2mCurve.A.ToBigInteger().IntValue;
			AbstractF2mPoint[] array;
			if (preCompInfo == null || !(preCompInfo is WTauNafPreCompInfo))
			{
				array = Tnaf.GetPreComp(p, b);
				WTauNafPreCompInfo wtauNafPreCompInfo = new WTauNafPreCompInfo();
				wtauNafPreCompInfo.PreComp = array;
				abstractF2mCurve.SetPreCompInfo(p, WTauNafMultiplier.PRECOMP_NAME, wtauNafPreCompInfo);
			}
			else
			{
				array = ((WTauNafPreCompInfo)preCompInfo).PreComp;
			}
			AbstractF2mPoint[] array2 = new AbstractF2mPoint[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = (AbstractF2mPoint)array[i].Negate();
			}
			AbstractF2mPoint abstractF2mPoint = (AbstractF2mPoint)p.Curve.Infinity;
			int num = 0;
			for (int j = u.Length - 1; j >= 0; j--)
			{
				num++;
				int num2 = (int)u[j];
				if (num2 != 0)
				{
					abstractF2mPoint = abstractF2mPoint.TauPow(num);
					num = 0;
					ECPoint ecpoint = ((num2 > 0) ? array[num2 >> 1] : array2[-num2 >> 1]);
					abstractF2mPoint = (AbstractF2mPoint)abstractF2mPoint.Add(ecpoint);
				}
			}
			if (num > 0)
			{
				abstractF2mPoint = abstractF2mPoint.TauPow(num);
			}
			return abstractF2mPoint;
		}

		// Token: 0x0400159F RID: 5535
		internal static readonly string PRECOMP_NAME = "bc_wtnaf";
	}
}
