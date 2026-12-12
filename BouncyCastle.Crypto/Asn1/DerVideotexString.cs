using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001FC RID: 508
	public class DerVideotexString : DerStringBase
	{
		// Token: 0x06000CBE RID: 3262 RVA: 0x00032444 File Offset: 0x00031444
		public static DerVideotexString GetInstance(object obj)
		{
			if (obj == null || obj is DerVideotexString)
			{
				return (DerVideotexString)obj;
			}
			if (obj is byte[])
			{
				try
				{
					return (DerVideotexString)Asn1Object.FromByteArray((byte[])obj);
				}
				catch (Exception ex)
				{
					throw new ArgumentException("encoding error in GetInstance: " + ex.ToString(), "obj");
				}
			}
			throw new ArgumentException("illegal object in GetInstance: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x000324D4 File Offset: 0x000314D4
		public static DerVideotexString GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			Asn1Object @object = obj.GetObject();
			if (isExplicit || @object is DerVideotexString)
			{
				return DerVideotexString.GetInstance(@object);
			}
			return new DerVideotexString(((Asn1OctetString)@object).GetOctets());
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x0003250C File Offset: 0x0003150C
		public DerVideotexString(byte[] encoding)
		{
			this.mString = Arrays.Clone(encoding);
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x0003252C File Offset: 0x0003152C
		public override string GetString()
		{
			return Strings.FromByteArray(this.mString);
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x00032544 File Offset: 0x00031544
		public byte[] GetOctets()
		{
			return Arrays.Clone(this.mString);
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x0003255C File Offset: 0x0003155C
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(21, this.mString);
		}

		// Token: 0x06000CC4 RID: 3268 RVA: 0x00032578 File Offset: 0x00031578
		protected override int Asn1GetHashCode()
		{
			return Arrays.GetHashCode(this.mString);
		}

		// Token: 0x06000CC5 RID: 3269 RVA: 0x00032590 File Offset: 0x00031590
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerVideotexString derVideotexString = asn1Object as DerVideotexString;
			return derVideotexString != null && Arrays.AreEqual(this.mString, derVideotexString.mString);
		}

		// Token: 0x040007D7 RID: 2007
		private readonly byte[] mString;
	}
}
