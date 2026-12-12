using System;
using System.IO;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001E7 RID: 487
	internal abstract class LimitedInputStream : BaseInputStream
	{
		// Token: 0x06000C17 RID: 3095 RVA: 0x000302D0 File Offset: 0x0002F2D0
		internal LimitedInputStream(Stream inStream, int limit)
		{
			this._in = inStream;
			this._limit = limit;
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x000302F4 File Offset: 0x0002F2F4
		internal virtual int GetRemaining()
		{
			return this._limit;
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x00030308 File Offset: 0x0002F308
		protected virtual void SetParentEofDetect(bool on)
		{
			if (this._in is IndefiniteLengthInputStream)
			{
				((IndefiniteLengthInputStream)this._in).SetEofOn00(on);
			}
		}

		// Token: 0x040007B6 RID: 1974
		protected readonly Stream _in;

		// Token: 0x040007B7 RID: 1975
		private int _limit;
	}
}
