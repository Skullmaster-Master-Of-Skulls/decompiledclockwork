using System;

namespace Org.BouncyCastle.Math.EC
{
	// Token: 0x020004C9 RID: 1225
	public abstract class ECPointBase : ECPoint
	{
		// Token: 0x060021FF RID: 8703 RVA: 0x000AF4B0 File Offset: 0x000AE4B0
		protected internal ECPointBase(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression)
			: base(curve, x, y, withCompression)
		{
		}

		// Token: 0x06002200 RID: 8704 RVA: 0x000AF4C8 File Offset: 0x000AE4C8
		protected internal ECPointBase(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
			: base(curve, x, y, zs, withCompression)
		{
		}

		// Token: 0x06002201 RID: 8705 RVA: 0x000AF4E4 File Offset: 0x000AE4E4
		public override byte[] GetEncoded(bool compressed)
		{
			if (base.IsInfinity)
			{
				return new byte[1];
			}
			ECPoint ecpoint = this.Normalize();
			byte[] encoded = ecpoint.XCoord.GetEncoded();
			if (compressed)
			{
				byte[] array = new byte[encoded.Length + 1];
				array[0] = (ecpoint.CompressionYTilde ? 3 : 2);
				Array.Copy(encoded, 0, array, 1, encoded.Length);
				return array;
			}
			byte[] encoded2 = ecpoint.YCoord.GetEncoded();
			byte[] array2 = new byte[encoded.Length + encoded2.Length + 1];
			array2[0] = 4;
			Array.Copy(encoded, 0, array2, 1, encoded.Length);
			Array.Copy(encoded2, 0, array2, encoded.Length + 1, encoded2.Length);
			return array2;
		}

		// Token: 0x06002202 RID: 8706 RVA: 0x000AF580 File Offset: 0x000AE580
		public override ECPoint Multiply(BigInteger k)
		{
			return this.Curve.GetMultiplier().Multiply(this, k);
		}
	}
}
