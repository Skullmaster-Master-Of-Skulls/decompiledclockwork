using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020000C1 RID: 193
	public class DerIA5String : DerStringBase
	{
		// Token: 0x06000500 RID: 1280 RVA: 0x000147FC File Offset: 0x000137FC
		public static DerIA5String GetInstance(object obj)
		{
			if (obj == null || obj is DerIA5String)
			{
				return (DerIA5String)obj;
			}
			throw new ArgumentException("illegal object in GetInstance: " + Platform.GetTypeName(obj));
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x00014830 File Offset: 0x00013830
		public static DerIA5String GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			Asn1Object @object = obj.GetObject();
			if (isExplicit || @object is DerIA5String)
			{
				return DerIA5String.GetInstance(@object);
			}
			return new DerIA5String(((Asn1OctetString)@object).GetOctets());
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x00014868 File Offset: 0x00013868
		public DerIA5String(byte[] str)
			: this(Strings.FromAsciiByteArray(str), false)
		{
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x00014884 File Offset: 0x00013884
		public DerIA5String(string str)
			: this(str, false)
		{
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x0001489C File Offset: 0x0001389C
		public DerIA5String(string str, bool validate)
		{
			if (str == null)
			{
				throw new ArgumentNullException("str");
			}
			if (validate && !DerIA5String.IsIA5String(str))
			{
				throw new ArgumentException("string contains illegal characters", "str");
			}
			this.str = str;
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x000148E0 File Offset: 0x000138E0
		public override string GetString()
		{
			return this.str;
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x000148F4 File Offset: 0x000138F4
		public byte[] GetOctets()
		{
			return Strings.ToAsciiByteArray(this.str);
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x0001490C File Offset: 0x0001390C
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(22, this.GetOctets());
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00014928 File Offset: 0x00013928
		protected override int Asn1GetHashCode()
		{
			return this.str.GetHashCode();
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00014940 File Offset: 0x00013940
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerIA5String derIA5String = asn1Object as DerIA5String;
			return derIA5String != null && this.str.Equals(derIA5String.str);
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x0001496C File Offset: 0x0001396C
		public static bool IsIA5String(string str)
		{
			foreach (char c in str)
			{
				if (c > '\u007f')
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x04000326 RID: 806
		private readonly string str;
	}
}
