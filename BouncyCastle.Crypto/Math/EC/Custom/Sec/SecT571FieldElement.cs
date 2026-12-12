using System;
using Org.BouncyCastle.Math.Raw;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Math.EC.Custom.Sec
{
	// Token: 0x0200052D RID: 1325
	internal class SecT571FieldElement : ECFieldElement
	{
		// Token: 0x06002808 RID: 10248 RVA: 0x000CBA50 File Offset: 0x000CAA50
		public SecT571FieldElement(BigInteger x)
		{
			if (x == null || x.SignValue < 0 || x.BitLength > 571)
			{
				throw new ArgumentException("value invalid for SecT571FieldElement", "x");
			}
			this.x = SecT571Field.FromBigInteger(x);
		}

		// Token: 0x06002809 RID: 10249 RVA: 0x000CBA98 File Offset: 0x000CAA98
		public SecT571FieldElement()
		{
			this.x = Nat576.Create64();
		}

		// Token: 0x0600280A RID: 10250 RVA: 0x000CBAB8 File Offset: 0x000CAAB8
		protected internal SecT571FieldElement(ulong[] x)
		{
			this.x = x;
		}

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x0600280B RID: 10251 RVA: 0x000CBAD4 File Offset: 0x000CAAD4
		public override bool IsOne
		{
			get
			{
				return Nat576.IsOne64(this.x);
			}
		}

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x0600280C RID: 10252 RVA: 0x000CBAEC File Offset: 0x000CAAEC
		public override bool IsZero
		{
			get
			{
				return Nat576.IsZero64(this.x);
			}
		}

		// Token: 0x0600280D RID: 10253 RVA: 0x000CBB04 File Offset: 0x000CAB04
		public override bool TestBitZero()
		{
			return (this.x[0] & 1UL) != 0UL;
		}

		// Token: 0x0600280E RID: 10254 RVA: 0x000CBB24 File Offset: 0x000CAB24
		public override BigInteger ToBigInteger()
		{
			return Nat576.ToBigInteger64(this.x);
		}

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x0600280F RID: 10255 RVA: 0x000CBB3C File Offset: 0x000CAB3C
		public override string FieldName
		{
			get
			{
				return "SecT571Field";
			}
		}

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x06002810 RID: 10256 RVA: 0x000CBB50 File Offset: 0x000CAB50
		public override int FieldSize
		{
			get
			{
				return 571;
			}
		}

		// Token: 0x06002811 RID: 10257 RVA: 0x000CBB64 File Offset: 0x000CAB64
		public override ECFieldElement Add(ECFieldElement b)
		{
			ulong[] array = Nat576.Create64();
			SecT571Field.Add(this.x, ((SecT571FieldElement)b).x, array);
			return new SecT571FieldElement(array);
		}

		// Token: 0x06002812 RID: 10258 RVA: 0x000CBB94 File Offset: 0x000CAB94
		public override ECFieldElement AddOne()
		{
			ulong[] array = Nat576.Create64();
			SecT571Field.AddOne(this.x, array);
			return new SecT571FieldElement(array);
		}

		// Token: 0x06002813 RID: 10259 RVA: 0x000CBBBC File Offset: 0x000CABBC
		public override ECFieldElement Subtract(ECFieldElement b)
		{
			return this.Add(b);
		}

		// Token: 0x06002814 RID: 10260 RVA: 0x000CBBD0 File Offset: 0x000CABD0
		public override ECFieldElement Multiply(ECFieldElement b)
		{
			ulong[] array = Nat576.Create64();
			SecT571Field.Multiply(this.x, ((SecT571FieldElement)b).x, array);
			return new SecT571FieldElement(array);
		}

		// Token: 0x06002815 RID: 10261 RVA: 0x000CBC00 File Offset: 0x000CAC00
		public override ECFieldElement MultiplyMinusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y)
		{
			return this.MultiplyPlusProduct(b, x, y);
		}

		// Token: 0x06002816 RID: 10262 RVA: 0x000CBC18 File Offset: 0x000CAC18
		public override ECFieldElement MultiplyPlusProduct(ECFieldElement b, ECFieldElement x, ECFieldElement y)
		{
			ulong[] array = this.x;
			ulong[] array2 = ((SecT571FieldElement)b).x;
			ulong[] array3 = ((SecT571FieldElement)x).x;
			ulong[] array4 = ((SecT571FieldElement)y).x;
			ulong[] array5 = Nat576.CreateExt64();
			SecT571Field.MultiplyAddToExt(array, array2, array5);
			SecT571Field.MultiplyAddToExt(array3, array4, array5);
			ulong[] array6 = Nat576.Create64();
			SecT571Field.Reduce(array5, array6);
			return new SecT571FieldElement(array6);
		}

		// Token: 0x06002817 RID: 10263 RVA: 0x000CBC80 File Offset: 0x000CAC80
		public override ECFieldElement Divide(ECFieldElement b)
		{
			return this.Multiply(b.Invert());
		}

		// Token: 0x06002818 RID: 10264 RVA: 0x000CBC9C File Offset: 0x000CAC9C
		public override ECFieldElement Negate()
		{
			return this;
		}

		// Token: 0x06002819 RID: 10265 RVA: 0x000CBCAC File Offset: 0x000CACAC
		public override ECFieldElement Square()
		{
			ulong[] array = Nat576.Create64();
			SecT571Field.Square(this.x, array);
			return new SecT571FieldElement(array);
		}

		// Token: 0x0600281A RID: 10266 RVA: 0x000CBCD4 File Offset: 0x000CACD4
		public override ECFieldElement SquareMinusProduct(ECFieldElement x, ECFieldElement y)
		{
			return this.SquarePlusProduct(x, y);
		}

		// Token: 0x0600281B RID: 10267 RVA: 0x000CBCEC File Offset: 0x000CACEC
		public override ECFieldElement SquarePlusProduct(ECFieldElement x, ECFieldElement y)
		{
			ulong[] array = this.x;
			ulong[] array2 = ((SecT571FieldElement)x).x;
			ulong[] array3 = ((SecT571FieldElement)y).x;
			ulong[] array4 = Nat576.CreateExt64();
			SecT571Field.SquareAddToExt(array, array4);
			SecT571Field.MultiplyAddToExt(array2, array3, array4);
			ulong[] array5 = Nat576.Create64();
			SecT571Field.Reduce(array4, array5);
			return new SecT571FieldElement(array5);
		}

		// Token: 0x0600281C RID: 10268 RVA: 0x000CBD44 File Offset: 0x000CAD44
		public override ECFieldElement SquarePow(int pow)
		{
			if (pow < 1)
			{
				return this;
			}
			ulong[] array = Nat576.Create64();
			SecT571Field.SquareN(this.x, pow, array);
			return new SecT571FieldElement(array);
		}

		// Token: 0x0600281D RID: 10269 RVA: 0x000CBD70 File Offset: 0x000CAD70
		public override ECFieldElement Invert()
		{
			ulong[] array = Nat576.Create64();
			SecT571Field.Invert(this.x, array);
			return new SecT571FieldElement(array);
		}

		// Token: 0x0600281E RID: 10270 RVA: 0x000CBD98 File Offset: 0x000CAD98
		public override ECFieldElement Sqrt()
		{
			ulong[] array = Nat576.Create64();
			SecT571Field.Sqrt(this.x, array);
			return new SecT571FieldElement(array);
		}

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x0600281F RID: 10271 RVA: 0x000CBDC0 File Offset: 0x000CADC0
		public virtual int Representation
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x06002820 RID: 10272 RVA: 0x000CBDD0 File Offset: 0x000CADD0
		public virtual int M
		{
			get
			{
				return 571;
			}
		}

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x06002821 RID: 10273 RVA: 0x000CBDE4 File Offset: 0x000CADE4
		public virtual int K1
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x06002822 RID: 10274 RVA: 0x000CBDF4 File Offset: 0x000CADF4
		public virtual int K2
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06002823 RID: 10275 RVA: 0x000CBE04 File Offset: 0x000CAE04
		public virtual int K3
		{
			get
			{
				return 10;
			}
		}

		// Token: 0x06002824 RID: 10276 RVA: 0x000CBE14 File Offset: 0x000CAE14
		public override bool Equals(object obj)
		{
			return this.Equals(obj as SecT571FieldElement);
		}

		// Token: 0x06002825 RID: 10277 RVA: 0x000CBE30 File Offset: 0x000CAE30
		public override bool Equals(ECFieldElement other)
		{
			return this.Equals(other as SecT571FieldElement);
		}

		// Token: 0x06002826 RID: 10278 RVA: 0x000CBE4C File Offset: 0x000CAE4C
		public virtual bool Equals(SecT571FieldElement other)
		{
			return this == other || (other != null && Nat576.Eq64(this.x, other.x));
		}

		// Token: 0x06002827 RID: 10279 RVA: 0x000CBE78 File Offset: 0x000CAE78
		public override int GetHashCode()
		{
			return 5711052 ^ Arrays.GetHashCode(this.x, 0, 9);
		}

		// Token: 0x0400157F RID: 5503
		protected readonly ulong[] x;
	}
}
