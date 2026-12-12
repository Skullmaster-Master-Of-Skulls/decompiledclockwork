using System;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x0200007A RID: 122
	public class DerInteger : Asn1Object
	{
		// Token: 0x06000357 RID: 855 RVA: 0x0000D2F8 File Offset: 0x0000C2F8
		public static DerInteger GetInstance(object obj)
		{
			if (obj == null || obj is DerInteger)
			{
				return (DerInteger)obj;
			}
			throw new ArgumentException("illegal object in GetInstance: " + Platform.GetTypeName(obj));
		}

		// Token: 0x06000358 RID: 856 RVA: 0x0000D32C File Offset: 0x0000C32C
		public static DerInteger GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			Asn1Object @object = obj.GetObject();
			if (isExplicit || @object is DerInteger)
			{
				return DerInteger.GetInstance(@object);
			}
			return new DerInteger(Asn1OctetString.GetInstance(@object).GetOctets());
		}

		// Token: 0x06000359 RID: 857 RVA: 0x0000D370 File Offset: 0x0000C370
		public DerInteger(int value)
		{
			this.bytes = BigInteger.ValueOf((long)value).ToByteArray();
		}

		// Token: 0x0600035A RID: 858 RVA: 0x0000D398 File Offset: 0x0000C398
		public DerInteger(BigInteger value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.bytes = value.ToByteArray();
		}

		// Token: 0x0600035B RID: 859 RVA: 0x0000D3C8 File Offset: 0x0000C3C8
		public DerInteger(byte[] bytes)
		{
			this.bytes = bytes;
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600035C RID: 860 RVA: 0x0000D3E4 File Offset: 0x0000C3E4
		public BigInteger Value
		{
			get
			{
				return new BigInteger(this.bytes);
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600035D RID: 861 RVA: 0x0000D3FC File Offset: 0x0000C3FC
		public BigInteger PositiveValue
		{
			get
			{
				return new BigInteger(1, this.bytes);
			}
		}

		// Token: 0x0600035E RID: 862 RVA: 0x0000D418 File Offset: 0x0000C418
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(2, this.bytes);
		}

		// Token: 0x0600035F RID: 863 RVA: 0x0000D434 File Offset: 0x0000C434
		protected override int Asn1GetHashCode()
		{
			return Arrays.GetHashCode(this.bytes);
		}

		// Token: 0x06000360 RID: 864 RVA: 0x0000D44C File Offset: 0x0000C44C
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerInteger derInteger = asn1Object as DerInteger;
			return derInteger != null && Arrays.AreEqual(this.bytes, derInteger.bytes);
		}

		// Token: 0x06000361 RID: 865 RVA: 0x0000D478 File Offset: 0x0000C478
		public override string ToString()
		{
			return this.Value.ToString();
		}

		// Token: 0x040001DA RID: 474
		private readonly byte[] bytes;
	}
}
