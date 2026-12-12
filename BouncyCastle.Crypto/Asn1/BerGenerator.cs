using System;
using System.IO;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001D0 RID: 464
	public class BerGenerator : Asn1Generator
	{
		// Token: 0x06000B92 RID: 2962 RVA: 0x0002EBF4 File Offset: 0x0002DBF4
		protected BerGenerator(Stream outStream)
			: base(outStream)
		{
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x0002EC10 File Offset: 0x0002DC10
		public BerGenerator(Stream outStream, int tagNo, bool isExplicit)
			: base(outStream)
		{
			this._tagged = true;
			this._isExplicit = isExplicit;
			this._tagNo = tagNo;
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x0002EC40 File Offset: 0x0002DC40
		public override void AddObject(Asn1Encodable obj)
		{
			new BerOutputStream(base.Out).WriteObject(obj);
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x0002EC60 File Offset: 0x0002DC60
		public override Stream GetRawOutputStream()
		{
			return base.Out;
		}

		// Token: 0x06000B96 RID: 2966 RVA: 0x0002EC74 File Offset: 0x0002DC74
		public override void Close()
		{
			this.WriteBerEnd();
		}

		// Token: 0x06000B97 RID: 2967 RVA: 0x0002EC88 File Offset: 0x0002DC88
		private void WriteHdr(int tag)
		{
			base.Out.WriteByte((byte)tag);
			base.Out.WriteByte(128);
		}

		// Token: 0x06000B98 RID: 2968 RVA: 0x0002ECB4 File Offset: 0x0002DCB4
		protected void WriteBerHeader(int tag)
		{
			if (!this._tagged)
			{
				this.WriteHdr(tag);
				return;
			}
			int num = this._tagNo | 128;
			if (this._isExplicit)
			{
				this.WriteHdr(num | 32);
				this.WriteHdr(tag);
				return;
			}
			if ((tag & 32) != 0)
			{
				this.WriteHdr(num | 32);
				return;
			}
			this.WriteHdr(num);
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x0002ED10 File Offset: 0x0002DD10
		protected void WriteBerBody(Stream contentStream)
		{
			Streams.PipeAll(contentStream, base.Out);
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x0002ED2C File Offset: 0x0002DD2C
		protected void WriteBerEnd()
		{
			base.Out.WriteByte(0);
			base.Out.WriteByte(0);
			if (this._tagged && this._isExplicit)
			{
				base.Out.WriteByte(0);
				base.Out.WriteByte(0);
			}
		}

		// Token: 0x0400079B RID: 1947
		private bool _tagged = false;

		// Token: 0x0400079C RID: 1948
		private bool _isExplicit;

		// Token: 0x0400079D RID: 1949
		private int _tagNo;
	}
}
