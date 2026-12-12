using System;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000187 RID: 391
	public abstract class X509NameEntryConverter
	{
		// Token: 0x060009EF RID: 2543 RVA: 0x00027868 File Offset: 0x00026868
		protected Asn1Object ConvertHexEncoded(string hexString, int offset)
		{
			string text = hexString.Substring(offset);
			return Asn1Object.FromByteArray(Hex.Decode(text));
		}

		// Token: 0x060009F0 RID: 2544 RVA: 0x00027888 File Offset: 0x00026888
		protected bool CanBePrintable(string str)
		{
			return DerPrintableString.IsPrintableString(str);
		}

		// Token: 0x060009F1 RID: 2545
		public abstract Asn1Object GetConvertedValue(DerObjectIdentifier oid, string value);
	}
}
