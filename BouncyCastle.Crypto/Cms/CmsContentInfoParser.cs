using System;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000256 RID: 598
	public class CmsContentInfoParser
	{
		// Token: 0x06000E83 RID: 3715 RVA: 0x000392C0 File Offset: 0x000382C0
		protected CmsContentInfoParser(Stream data)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			this.data = data;
			try
			{
				Asn1StreamParser asn1StreamParser = new Asn1StreamParser(data);
				this.contentInfo = new ContentInfoParser((Asn1SequenceParser)asn1StreamParser.ReadObject());
			}
			catch (IOException ex)
			{
				throw new CmsException("IOException reading content.", ex);
			}
			catch (InvalidCastException ex2)
			{
				throw new CmsException("Unexpected object reading content.", ex2);
			}
		}

		// Token: 0x06000E84 RID: 3716 RVA: 0x00039358 File Offset: 0x00038358
		public void Close()
		{
			Platform.Dispose(this.data);
		}

		// Token: 0x0400091A RID: 2330
		protected ContentInfoParser contentInfo;

		// Token: 0x0400091B RID: 2331
		protected Stream data;
	}
}
