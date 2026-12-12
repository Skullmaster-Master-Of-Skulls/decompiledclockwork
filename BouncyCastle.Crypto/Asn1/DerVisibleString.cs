using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001FD RID: 509
	public class DerVisibleString : DerStringBase
	{
		// Token: 0x06000CC6 RID: 3270 RVA: 0x000325BC File Offset: 0x000315BC
		public static DerVisibleString GetInstance(object obj)
		{
			if (obj == null || obj is DerVisibleString)
			{
				return (DerVisibleString)obj;
			}
			if (obj is Asn1OctetString)
			{
				return new DerVisibleString(((Asn1OctetString)obj).GetOctets());
			}
			if (obj is Asn1TaggedObject)
			{
				return DerVisibleString.GetInstance(((Asn1TaggedObject)obj).GetObject());
			}
			throw new ArgumentException("illegal object in GetInstance: " + Platform.GetTypeName(obj));
		}

		// Token: 0x06000CC7 RID: 3271 RVA: 0x00032624 File Offset: 0x00031624
		public static DerVisibleString GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return DerVisibleString.GetInstance(obj.GetObject());
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x0003263C File Offset: 0x0003163C
		public DerVisibleString(byte[] str)
			: this(Strings.FromAsciiByteArray(str))
		{
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x00032658 File Offset: 0x00031658
		public DerVisibleString(string str)
		{
			if (str == null)
			{
				throw new ArgumentNullException("str");
			}
			this.str = str;
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x00032680 File Offset: 0x00031680
		public override string GetString()
		{
			return this.str;
		}

		// Token: 0x06000CCB RID: 3275 RVA: 0x00032694 File Offset: 0x00031694
		public byte[] GetOctets()
		{
			return Strings.ToAsciiByteArray(this.str);
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x000326AC File Offset: 0x000316AC
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(26, this.GetOctets());
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x000326C8 File Offset: 0x000316C8
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerVisibleString derVisibleString = asn1Object as DerVisibleString;
			return derVisibleString != null && this.str.Equals(derVisibleString.str);
		}

		// Token: 0x06000CCE RID: 3278 RVA: 0x000326F4 File Offset: 0x000316F4
		protected override int Asn1GetHashCode()
		{
			return this.str.GetHashCode();
		}

		// Token: 0x040007D8 RID: 2008
		private readonly string str;
	}
}
