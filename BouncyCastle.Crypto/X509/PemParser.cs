using System;
using System.IO;
using System.Text;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.X509
{
	// Token: 0x02000662 RID: 1634
	internal class PemParser
	{
		// Token: 0x060033B0 RID: 13232 RVA: 0x00119A68 File Offset: 0x00118A68
		internal PemParser(string type)
		{
			this._header1 = "-----BEGIN " + type + "-----";
			this._header2 = "-----BEGIN X509 " + type + "-----";
			this._footer1 = "-----END " + type + "-----";
			this._footer2 = "-----END X509 " + type + "-----";
		}

		// Token: 0x060033B1 RID: 13233 RVA: 0x00119AD4 File Offset: 0x00118AD4
		private string ReadLine(Stream inStream)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num;
			for (;;)
			{
				if ((num = inStream.ReadByte()) == 13 || num == 10 || num < 0)
				{
					if (num < 0 || stringBuilder.Length != 0)
					{
						break;
					}
				}
				else if (num != 13)
				{
					stringBuilder.Append((char)num);
				}
			}
			if (num < 0)
			{
				return null;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060033B2 RID: 13234 RVA: 0x00119B24 File Offset: 0x00118B24
		internal Asn1Sequence ReadPemObject(Stream inStream)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text;
			while ((text = this.ReadLine(inStream)) != null)
			{
				if (Platform.StartsWith(text, this._header1) || Platform.StartsWith(text, this._header2))
				{
					IL_0055:
					while ((text = this.ReadLine(inStream)) != null && !Platform.StartsWith(text, this._footer1) && !Platform.StartsWith(text, this._footer2))
					{
						stringBuilder.Append(text);
					}
					if (stringBuilder.Length == 0)
					{
						return null;
					}
					Asn1Object asn1Object = Asn1Object.FromByteArray(Base64.Decode(stringBuilder.ToString()));
					if (!(asn1Object is Asn1Sequence))
					{
						throw new IOException("malformed PEM data encountered");
					}
					return (Asn1Sequence)asn1Object;
				}
			}
			goto IL_0055;
		}

		// Token: 0x040019E8 RID: 6632
		private readonly string _header1;

		// Token: 0x040019E9 RID: 6633
		private readonly string _header2;

		// Token: 0x040019EA RID: 6634
		private readonly string _footer1;

		// Token: 0x040019EB RID: 6635
		private readonly string _footer2;
	}
}
