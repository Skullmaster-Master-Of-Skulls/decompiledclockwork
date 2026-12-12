using System;
using System.IO;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001F4 RID: 500
	public class DerSequenceGenerator : DerGenerator
	{
		// Token: 0x06000C87 RID: 3207 RVA: 0x00031AEC File Offset: 0x00030AEC
		public DerSequenceGenerator(Stream outStream)
			: base(outStream)
		{
		}

		// Token: 0x06000C88 RID: 3208 RVA: 0x00031B0C File Offset: 0x00030B0C
		public DerSequenceGenerator(Stream outStream, int tagNo, bool isExplicit)
			: base(outStream, tagNo, isExplicit)
		{
		}

		// Token: 0x06000C89 RID: 3209 RVA: 0x00031B30 File Offset: 0x00030B30
		public override void AddObject(Asn1Encodable obj)
		{
			new DerOutputStream(this._bOut).WriteObject(obj);
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x00031B50 File Offset: 0x00030B50
		public override Stream GetRawOutputStream()
		{
			return this._bOut;
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x00031B64 File Offset: 0x00030B64
		public override void Close()
		{
			base.WriteDerEncoded(48, this._bOut.ToArray());
		}

		// Token: 0x040007CE RID: 1998
		private readonly MemoryStream _bOut = new MemoryStream();
	}
}
