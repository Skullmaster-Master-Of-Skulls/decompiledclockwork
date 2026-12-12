using System;
using System.IO;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001B7 RID: 439
	public abstract class Asn1Generator
	{
		// Token: 0x06000AF6 RID: 2806 RVA: 0x0002CA50 File Offset: 0x0002BA50
		protected Asn1Generator(Stream outStream)
		{
			this._out = outStream;
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000AF7 RID: 2807 RVA: 0x0002CA6C File Offset: 0x0002BA6C
		protected Stream Out
		{
			get
			{
				return this._out;
			}
		}

		// Token: 0x06000AF8 RID: 2808
		public abstract void AddObject(Asn1Encodable obj);

		// Token: 0x06000AF9 RID: 2809
		public abstract Stream GetRawOutputStream();

		// Token: 0x06000AFA RID: 2810
		public abstract void Close();

		// Token: 0x04000767 RID: 1895
		private Stream _out;
	}
}
