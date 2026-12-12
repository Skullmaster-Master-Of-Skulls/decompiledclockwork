using System;
using System.Collections;
using System.IO;
using System.Text;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Utilities.IO.Pem
{
	// Token: 0x020005BE RID: 1470
	public class PemReader
	{
		// Token: 0x06002E3F RID: 11839 RVA: 0x000F3A28 File Offset: 0x000F2A28
		public PemReader(TextReader reader)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			this.reader = reader;
		}

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x06002E40 RID: 11840 RVA: 0x000F3A50 File Offset: 0x000F2A50
		public TextReader Reader
		{
			get
			{
				return this.reader;
			}
		}

		// Token: 0x06002E41 RID: 11841 RVA: 0x000F3A64 File Offset: 0x000F2A64
		public PemObject ReadPemObject()
		{
			string text = this.reader.ReadLine();
			if (text != null && Platform.StartsWith(text, "-----BEGIN "))
			{
				text = text.Substring("-----BEGIN ".Length);
				int num = text.IndexOf('-');
				string text2 = text.Substring(0, num);
				if (num > 0)
				{
					return this.LoadObject(text2);
				}
			}
			return null;
		}

		// Token: 0x06002E42 RID: 11842 RVA: 0x000F3AC0 File Offset: 0x000F2AC0
		private PemObject LoadObject(string type)
		{
			string text = "-----END " + type;
			IList list = Platform.CreateArrayList();
			StringBuilder stringBuilder = new StringBuilder();
			string text2;
			while ((text2 = this.reader.ReadLine()) != null && Platform.IndexOf(text2, text) == -1)
			{
				int num = text2.IndexOf(':');
				if (num == -1)
				{
					stringBuilder.Append(text2.Trim());
				}
				else
				{
					string text3 = text2.Substring(0, num).Trim();
					if (Platform.StartsWith(text3, "X-"))
					{
						text3 = text3.Substring(2);
					}
					string text4 = text2.Substring(num + 1).Trim();
					list.Add(new PemHeader(text3, text4));
				}
			}
			if (text2 == null)
			{
				throw new IOException(text + " not found");
			}
			if (stringBuilder.Length % 4 != 0)
			{
				throw new IOException("base64 data appears to be truncated");
			}
			return new PemObject(type, list, Base64.Decode(stringBuilder.ToString()));
		}

		// Token: 0x040016DF RID: 5855
		private const string BeginString = "-----BEGIN ";

		// Token: 0x040016E0 RID: 5856
		private const string EndString = "-----END ";

		// Token: 0x040016E1 RID: 5857
		private readonly TextReader reader;
	}
}
