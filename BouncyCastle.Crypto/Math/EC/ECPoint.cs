using System;
using System.Collections;
using System.Text;

namespace Org.BouncyCastle.Math.EC
{
	// Token: 0x020004C8 RID: 1224
	public abstract class ECPoint
	{
		// Token: 0x060021D1 RID: 8657 RVA: 0x000AED50 File Offset: 0x000ADD50
		protected static ECFieldElement[] GetInitialZCoords(ECCurve curve)
		{
			int num = ((curve == null) ? 0 : curve.CoordinateSystem);
			int num2 = num;
			if (num2 == 0 || num2 == 5)
			{
				return ECPoint.EMPTY_ZS;
			}
			ECFieldElement ecfieldElement = curve.FromBigInteger(BigInteger.One);
			switch (num)
			{
			case 1:
			case 2:
			case 6:
				return new ECFieldElement[] { ecfieldElement };
			case 3:
				return new ECFieldElement[] { ecfieldElement, ecfieldElement, ecfieldElement };
			case 4:
				return new ECFieldElement[] { ecfieldElement, curve.A };
			}
			throw new ArgumentException("unknown coordinate system");
		}

		// Token: 0x060021D2 RID: 8658 RVA: 0x000AEDEC File Offset: 0x000ADDEC
		protected ECPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, bool withCompression)
			: this(curve, x, y, ECPoint.GetInitialZCoords(curve), withCompression)
		{
		}

		// Token: 0x060021D3 RID: 8659 RVA: 0x000AEE0C File Offset: 0x000ADE0C
		internal ECPoint(ECCurve curve, ECFieldElement x, ECFieldElement y, ECFieldElement[] zs, bool withCompression)
		{
			this.m_curve = curve;
			this.m_x = x;
			this.m_y = y;
			this.m_zs = zs;
			this.m_withCompression = withCompression;
		}

		// Token: 0x060021D4 RID: 8660 RVA: 0x000AEE4C File Offset: 0x000ADE4C
		protected internal bool SatisfiesCofactor()
		{
			BigInteger cofactor = this.Curve.Cofactor;
			return cofactor == null || cofactor.Equals(BigInteger.One) || !ECAlgorithms.ReferenceMultiply(this, cofactor).IsInfinity;
		}

		// Token: 0x060021D5 RID: 8661
		protected abstract bool SatisfiesCurveEquation();

		// Token: 0x060021D6 RID: 8662 RVA: 0x000AEE88 File Offset: 0x000ADE88
		public ECPoint GetDetachedPoint()
		{
			return this.Normalize().Detach();
		}

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x060021D7 RID: 8663 RVA: 0x000AEEA0 File Offset: 0x000ADEA0
		public virtual ECCurve Curve
		{
			get
			{
				return this.m_curve;
			}
		}

		// Token: 0x060021D8 RID: 8664
		protected abstract ECPoint Detach();

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x060021D9 RID: 8665 RVA: 0x000AEEB4 File Offset: 0x000ADEB4
		protected virtual int CurveCoordinateSystem
		{
			get
			{
				if (this.m_curve != null)
				{
					return this.m_curve.CoordinateSystem;
				}
				return 0;
			}
		}

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x060021DA RID: 8666 RVA: 0x000AEED8 File Offset: 0x000ADED8
		[Obsolete("Use AffineXCoord, or Normalize() and XCoord, instead")]
		public virtual ECFieldElement X
		{
			get
			{
				return this.Normalize().XCoord;
			}
		}

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x060021DB RID: 8667 RVA: 0x000AEEF0 File Offset: 0x000ADEF0
		[Obsolete("Use AffineYCoord, or Normalize() and YCoord, instead")]
		public virtual ECFieldElement Y
		{
			get
			{
				return this.Normalize().YCoord;
			}
		}

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x060021DC RID: 8668 RVA: 0x000AEF08 File Offset: 0x000ADF08
		public virtual ECFieldElement AffineXCoord
		{
			get
			{
				this.CheckNormalized();
				return this.XCoord;
			}
		}

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x060021DD RID: 8669 RVA: 0x000AEF24 File Offset: 0x000ADF24
		public virtual ECFieldElement AffineYCoord
		{
			get
			{
				this.CheckNormalized();
				return this.YCoord;
			}
		}

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x060021DE RID: 8670 RVA: 0x000AEF40 File Offset: 0x000ADF40
		public virtual ECFieldElement XCoord
		{
			get
			{
				return this.m_x;
			}
		}

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x060021DF RID: 8671 RVA: 0x000AEF54 File Offset: 0x000ADF54
		public virtual ECFieldElement YCoord
		{
			get
			{
				return this.m_y;
			}
		}

		// Token: 0x060021E0 RID: 8672 RVA: 0x000AEF68 File Offset: 0x000ADF68
		public virtual ECFieldElement GetZCoord(int index)
		{
			if (index >= 0 && index < this.m_zs.Length)
			{
				return this.m_zs[index];
			}
			return null;
		}

		// Token: 0x060021E1 RID: 8673 RVA: 0x000AEF90 File Offset: 0x000ADF90
		public virtual ECFieldElement[] GetZCoords()
		{
			int num = this.m_zs.Length;
			if (num == 0)
			{
				return this.m_zs;
			}
			ECFieldElement[] array = new ECFieldElement[num];
			Array.Copy(this.m_zs, 0, array, 0, num);
			return array;
		}

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x060021E2 RID: 8674 RVA: 0x000AEFC8 File Offset: 0x000ADFC8
		protected internal ECFieldElement RawXCoord
		{
			get
			{
				return this.m_x;
			}
		}

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x060021E3 RID: 8675 RVA: 0x000AEFDC File Offset: 0x000ADFDC
		protected internal ECFieldElement RawYCoord
		{
			get
			{
				return this.m_y;
			}
		}

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x060021E4 RID: 8676 RVA: 0x000AEFF0 File Offset: 0x000ADFF0
		protected internal ECFieldElement[] RawZCoords
		{
			get
			{
				return this.m_zs;
			}
		}

		// Token: 0x060021E5 RID: 8677 RVA: 0x000AF004 File Offset: 0x000AE004
		protected virtual void CheckNormalized()
		{
			if (!this.IsNormalized())
			{
				throw new InvalidOperationException("point not in normal form");
			}
		}

		// Token: 0x060021E6 RID: 8678 RVA: 0x000AF024 File Offset: 0x000AE024
		public virtual bool IsNormalized()
		{
			int curveCoordinateSystem = this.CurveCoordinateSystem;
			return curveCoordinateSystem == 0 || curveCoordinateSystem == 5 || this.IsInfinity || this.RawZCoords[0].IsOne;
		}

		// Token: 0x060021E7 RID: 8679 RVA: 0x000AF058 File Offset: 0x000AE058
		public virtual ECPoint Normalize()
		{
			if (this.IsInfinity)
			{
				return this;
			}
			int curveCoordinateSystem = this.CurveCoordinateSystem;
			if (curveCoordinateSystem == 0 || curveCoordinateSystem == 5)
			{
				return this;
			}
			ECFieldElement ecfieldElement = this.RawZCoords[0];
			if (ecfieldElement.IsOne)
			{
				return this;
			}
			return this.Normalize(ecfieldElement.Invert());
		}

		// Token: 0x060021E8 RID: 8680 RVA: 0x000AF0A0 File Offset: 0x000AE0A0
		internal virtual ECPoint Normalize(ECFieldElement zInv)
		{
			switch (this.CurveCoordinateSystem)
			{
			case 1:
			case 6:
				return this.CreateScaledPoint(zInv, zInv);
			case 2:
			case 3:
			case 4:
			{
				ECFieldElement ecfieldElement = zInv.Square();
				ECFieldElement ecfieldElement2 = ecfieldElement.Multiply(zInv);
				return this.CreateScaledPoint(ecfieldElement, ecfieldElement2);
			}
			}
			throw new InvalidOperationException("not a projective coordinate system");
		}

		// Token: 0x060021E9 RID: 8681 RVA: 0x000AF104 File Offset: 0x000AE104
		protected virtual ECPoint CreateScaledPoint(ECFieldElement sx, ECFieldElement sy)
		{
			return this.Curve.CreateRawPoint(this.RawXCoord.Multiply(sx), this.RawYCoord.Multiply(sy), this.IsCompressed);
		}

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x060021EA RID: 8682 RVA: 0x000AF13C File Offset: 0x000AE13C
		public bool IsInfinity
		{
			get
			{
				return this.m_x == null && this.m_y == null;
			}
		}

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x060021EB RID: 8683 RVA: 0x000AF15C File Offset: 0x000AE15C
		public bool IsCompressed
		{
			get
			{
				return this.m_withCompression;
			}
		}

		// Token: 0x060021EC RID: 8684 RVA: 0x000AF170 File Offset: 0x000AE170
		public bool IsValid()
		{
			if (this.IsInfinity)
			{
				return true;
			}
			ECCurve curve = this.Curve;
			if (curve != null)
			{
				if (!this.SatisfiesCurveEquation())
				{
					return false;
				}
				if (!this.SatisfiesCofactor())
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060021ED RID: 8685 RVA: 0x000AF1A8 File Offset: 0x000AE1A8
		public virtual ECPoint ScaleX(ECFieldElement scale)
		{
			if (!this.IsInfinity)
			{
				return this.Curve.CreateRawPoint(this.RawXCoord.Multiply(scale), this.RawYCoord, this.RawZCoords, this.IsCompressed);
			}
			return this;
		}

		// Token: 0x060021EE RID: 8686 RVA: 0x000AF1E8 File Offset: 0x000AE1E8
		public virtual ECPoint ScaleY(ECFieldElement scale)
		{
			if (!this.IsInfinity)
			{
				return this.Curve.CreateRawPoint(this.RawXCoord, this.RawYCoord.Multiply(scale), this.RawZCoords, this.IsCompressed);
			}
			return this;
		}

		// Token: 0x060021EF RID: 8687 RVA: 0x000AF228 File Offset: 0x000AE228
		public override bool Equals(object obj)
		{
			return this.Equals(obj as ECPoint);
		}

		// Token: 0x060021F0 RID: 8688 RVA: 0x000AF244 File Offset: 0x000AE244
		public virtual bool Equals(ECPoint other)
		{
			if (this == other)
			{
				return true;
			}
			if (other == null)
			{
				return false;
			}
			ECCurve curve = this.Curve;
			ECCurve curve2 = other.Curve;
			bool flag = null == curve;
			bool flag2 = null == curve2;
			bool isInfinity = this.IsInfinity;
			bool isInfinity2 = other.IsInfinity;
			if (isInfinity || isInfinity2)
			{
				return isInfinity && isInfinity2 && (flag || flag2 || curve.Equals(curve2));
			}
			ECPoint ecpoint = this;
			ECPoint ecpoint2 = other;
			if (!flag || !flag2)
			{
				if (flag)
				{
					ecpoint2 = ecpoint2.Normalize();
				}
				else if (flag2)
				{
					ecpoint = ecpoint.Normalize();
				}
				else
				{
					if (!curve.Equals(curve2))
					{
						return false;
					}
					ECPoint[] array = new ECPoint[]
					{
						this,
						curve.ImportPoint(ecpoint2)
					};
					curve.NormalizeAll(array);
					ecpoint = array[0];
					ecpoint2 = array[1];
				}
			}
			return ecpoint.XCoord.Equals(ecpoint2.XCoord) && ecpoint.YCoord.Equals(ecpoint2.YCoord);
		}

		// Token: 0x060021F1 RID: 8689 RVA: 0x000AF334 File Offset: 0x000AE334
		public override int GetHashCode()
		{
			ECCurve curve = this.Curve;
			int num = ((curve == null) ? 0 : (~curve.GetHashCode()));
			if (!this.IsInfinity)
			{
				ECPoint ecpoint = this.Normalize();
				num ^= ecpoint.XCoord.GetHashCode() * 17;
				num ^= ecpoint.YCoord.GetHashCode() * 257;
			}
			return num;
		}

		// Token: 0x060021F2 RID: 8690 RVA: 0x000AF38C File Offset: 0x000AE38C
		public override string ToString()
		{
			if (this.IsInfinity)
			{
				return "INF";
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append('(');
			stringBuilder.Append(this.RawXCoord);
			stringBuilder.Append(',');
			stringBuilder.Append(this.RawYCoord);
			for (int i = 0; i < this.m_zs.Length; i++)
			{
				stringBuilder.Append(',');
				stringBuilder.Append(this.m_zs[i]);
			}
			stringBuilder.Append(')');
			return stringBuilder.ToString();
		}

		// Token: 0x060021F3 RID: 8691 RVA: 0x000AF414 File Offset: 0x000AE414
		public virtual byte[] GetEncoded()
		{
			return this.GetEncoded(this.m_withCompression);
		}

		// Token: 0x060021F4 RID: 8692
		public abstract byte[] GetEncoded(bool compressed);

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x060021F5 RID: 8693
		protected internal abstract bool CompressionYTilde { get; }

		// Token: 0x060021F6 RID: 8694
		public abstract ECPoint Add(ECPoint b);

		// Token: 0x060021F7 RID: 8695
		public abstract ECPoint Subtract(ECPoint b);

		// Token: 0x060021F8 RID: 8696
		public abstract ECPoint Negate();

		// Token: 0x060021F9 RID: 8697 RVA: 0x000AF430 File Offset: 0x000AE430
		public virtual ECPoint TimesPow2(int e)
		{
			if (e < 0)
			{
				throw new ArgumentException("cannot be negative", "e");
			}
			ECPoint ecpoint = this;
			while (--e >= 0)
			{
				ecpoint = ecpoint.Twice();
			}
			return ecpoint;
		}

		// Token: 0x060021FA RID: 8698
		public abstract ECPoint Twice();

		// Token: 0x060021FB RID: 8699
		public abstract ECPoint Multiply(BigInteger b);

		// Token: 0x060021FC RID: 8700 RVA: 0x000AF468 File Offset: 0x000AE468
		public virtual ECPoint TwicePlus(ECPoint b)
		{
			return this.Twice().Add(b);
		}

		// Token: 0x060021FD RID: 8701 RVA: 0x000AF484 File Offset: 0x000AE484
		public virtual ECPoint ThreeTimes()
		{
			return this.TwicePlus(this);
		}

		// Token: 0x040014C6 RID: 5318
		protected static ECFieldElement[] EMPTY_ZS = new ECFieldElement[0];

		// Token: 0x040014C7 RID: 5319
		protected internal readonly ECCurve m_curve;

		// Token: 0x040014C8 RID: 5320
		protected internal readonly ECFieldElement m_x;

		// Token: 0x040014C9 RID: 5321
		protected internal readonly ECFieldElement m_y;

		// Token: 0x040014CA RID: 5322
		protected internal readonly ECFieldElement[] m_zs;

		// Token: 0x040014CB RID: 5323
		protected internal readonly bool m_withCompression;

		// Token: 0x040014CC RID: 5324
		protected internal IDictionary m_preCompTable = null;
	}
}
