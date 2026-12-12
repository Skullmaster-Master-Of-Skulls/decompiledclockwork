using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001E9 RID: 489
	public class DerBmpString : DerStringBase
	{
		// Token: 0x06000C21 RID: 3105 RVA: 0x000305D0 File Offset: 0x0002F5D0
		public static DerBmpString GetInstance(object obj)
		{
			if (obj == null || obj is DerBmpString)
			{
				return (DerBmpString)obj;
			}
			throw new ArgumentException("illegal object in GetInstance: " + Platform.GetTypeName(obj));
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x00030604 File Offset: 0x0002F604
		public static DerBmpString GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			Asn1Object @object = obj.GetObject();
			if (isExplicit || @object is DerBmpString)
			{
				return DerBmpString.GetInstance(@object);
			}
			return new DerBmpString(Asn1OctetString.GetInstance(@object).GetOctets());
		}

		// Token: 0x06000C23 RID: 3107 RVA: 0x0003063C File Offset: 0x0002F63C
		public DerBmpString(byte[] str)
		{
			if (str == null)
			{
				throw new ArgumentNullException("str");
			}
			char[] array = new char[str.Length / 2];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = (char)(((int)str[2 * num] << 8) | (int)(str[2 * num + 1] & byte.MaxValue));
			}
			this.str = new string(array);
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x0003069C File Offset: 0x0002F69C
		public DerBmpString(string str)
		{
			if (str == null)
			{
				throw new ArgumentNullException("str");
			}
			this.str = str;
		}

		// Token: 0x06000C25 RID: 3109 RVA: 0x000306C4 File Offset: 0x0002F6C4
		public override string GetString()
		{
			return this.str;
		}

		// Token: 0x06000C26 RID: 3110 RVA: 0x000306D8 File Offset: 0x0002F6D8
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerBmpString derBmpString = asn1Object as DerBmpString;
			return derBmpString != null && this.str.Equals(derBmpString.str);
		}

		// Token: 0x06000C27 RID: 3111 RVA: 0x00030704 File Offset: 0x0002F704
		internal override void Encode(DerOutputStream derOut)
		{
			char[] array = this.str.ToCharArray();
			byte[] array2 = new byte[array.Length * 2];
			for (int num = 0; num != array.Length; num++)
			{
				array2[2 * num] = (byte)(array[num] >> 8);
				array2[2 * num + 1] = (byte)array[num];
			}
			derOut.WriteEncoded(30, array2);
		}

		// Token: 0x040007BB RID: 1979
		private readonly string str;
	}
}
