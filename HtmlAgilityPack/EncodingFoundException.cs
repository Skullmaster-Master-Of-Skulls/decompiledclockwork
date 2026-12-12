using System;
using System.Text;

namespace HtmlAgilityPack
{
	// Token: 0x02000003 RID: 3
	internal class EncodingFoundException : Exception
	{
		// Token: 0x0600000A RID: 10 RVA: 0x00002167 File Offset: 0x00000367
		internal EncodingFoundException(Encoding encoding)
		{
			this._encoding = encoding;
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000B RID: 11 RVA: 0x00002176 File Offset: 0x00000376
		internal Encoding Encoding
		{
			get
			{
				return this._encoding;
			}
		}

		// Token: 0x04000003 RID: 3
		private Encoding _encoding;
	}
}
