using System;
using System.IO;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001F6 RID: 502
	public class DerSetGenerator : DerGenerator
	{
		// Token: 0x06000C8F RID: 3215 RVA: 0x00031BD8 File Offset: 0x00030BD8
		public DerSetGenerator(Stream outStream)
			: base(outStream)
		{
		}

		// Token: 0x06000C90 RID: 3216 RVA: 0x00031BF8 File Offset: 0x00030BF8
		public DerSetGenerator(Stream outStream, int tagNo, bool isExplicit)
			: base(outStream, tagNo, isExplicit)
		{
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x00031C1C File Offset: 0x00030C1C
		public override void AddObject(Asn1Encodable obj)
		{
			new DerOutputStream(this._bOut).WriteObject(obj);
		}

		// Token: 0x06000C92 RID: 3218 RVA: 0x00031C3C File Offset: 0x00030C3C
		public override Stream GetRawOutputStream()
		{
			return this._bOut;
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x00031C50 File Offset: 0x00030C50
		public override void Close()
		{
			base.WriteDerEncoded(49, this._bOut.ToArray());
		}

		// Token: 0x040007D0 RID: 2000
		private readonly MemoryStream _bOut = new MemoryStream();
	}
}
