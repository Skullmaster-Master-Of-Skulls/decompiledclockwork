using System;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020000CF RID: 207
	public class DerEnumerated : Asn1Object
	{
		// Token: 0x06000554 RID: 1364 RVA: 0x00015B54 File Offset: 0x00014B54
		public static DerEnumerated GetInstance(object obj)
		{
			if (obj == null || obj is DerEnumerated)
			{
				return (DerEnumerated)obj;
			}
			throw new ArgumentException("illegal object in GetInstance: " + Platform.GetTypeName(obj));
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x00015B88 File Offset: 0x00014B88
		public static DerEnumerated GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			Asn1Object @object = obj.GetObject();
			if (isExplicit || @object is DerEnumerated)
			{
				return DerEnumerated.GetInstance(@object);
			}
			return DerEnumerated.FromOctetString(((Asn1OctetString)@object).GetOctets());
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x00015BC0 File Offset: 0x00014BC0
		public DerEnumerated(int val)
		{
			this.bytes = BigInteger.ValueOf((long)val).ToByteArray();
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x00015BE8 File Offset: 0x00014BE8
		public DerEnumerated(BigInteger val)
		{
			this.bytes = val.ToByteArray();
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x00015C08 File Offset: 0x00014C08
		public DerEnumerated(byte[] bytes)
		{
			this.bytes = bytes;
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000559 RID: 1369 RVA: 0x00015C24 File Offset: 0x00014C24
		public BigInteger Value
		{
			get
			{
				return new BigInteger(this.bytes);
			}
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x00015C3C File Offset: 0x00014C3C
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(10, this.bytes);
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x00015C58 File Offset: 0x00014C58
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerEnumerated derEnumerated = asn1Object as DerEnumerated;
			return derEnumerated != null && Arrays.AreEqual(this.bytes, derEnumerated.bytes);
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x00015C84 File Offset: 0x00014C84
		protected override int Asn1GetHashCode()
		{
			return Arrays.GetHashCode(this.bytes);
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x00015C9C File Offset: 0x00014C9C
		internal static DerEnumerated FromOctetString(byte[] enc)
		{
			if (enc.Length == 0)
			{
				throw new ArgumentException("ENUMERATED has zero length", "enc");
			}
			if (enc.Length == 1)
			{
				int num = (int)enc[0];
				if (num < DerEnumerated.cache.Length)
				{
					DerEnumerated derEnumerated = DerEnumerated.cache[num];
					if (derEnumerated != null)
					{
						return derEnumerated;
					}
					return DerEnumerated.cache[num] = new DerEnumerated(Arrays.Clone(enc));
				}
			}
			return new DerEnumerated(Arrays.Clone(enc));
		}

		// Token: 0x04000375 RID: 885
		private readonly byte[] bytes;

		// Token: 0x04000376 RID: 886
		private static readonly DerEnumerated[] cache = new DerEnumerated[12];
	}
}
