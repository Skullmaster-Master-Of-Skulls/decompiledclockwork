using System;
using System.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Xml
{
	// Token: 0x02000271 RID: 625
	internal sealed class CanonicalHashEncoder : CanonicalEncoder
	{
		// Token: 0x06001201 RID: 4609 RVA: 0x0004F85A File Offset: 0x0004E85A
		public CanonicalHashEncoder(HashAlgorithm hash)
			: this(hash, false)
		{
		}

		// Token: 0x06001202 RID: 4610 RVA: 0x0004F864 File Offset: 0x0004E864
		public CanonicalHashEncoder(HashAlgorithm hash, bool transformFinalBlockOnFlush)
		{
			this.hash = hash;
			this.transformFinalBlockOnFlush = transformFinalBlockOnFlush;
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06001203 RID: 4611 RVA: 0x0004F87A File Offset: 0x0004E87A
		// (set) Token: 0x06001204 RID: 4612 RVA: 0x0004F882 File Offset: 0x0004E882
		public HashAlgorithm HashAlgorithm
		{
			get
			{
				return this.hash;
			}
			set
			{
				this.hash = value;
			}
		}

		// Token: 0x06001205 RID: 4613 RVA: 0x0004F88B File Offset: 0x0004E88B
		protected override void ResetCore()
		{
			if (this.hash != null && this.needsHashReset)
			{
				this.hash.Initialize();
				this.needsHashReset = false;
			}
		}

		// Token: 0x06001206 RID: 4614 RVA: 0x0004F8AF File Offset: 0x0004E8AF
		protected override void WriteBufferCore(byte[] buffer, int offset, int count, bool flush)
		{
			this.needsHashReset = true;
			this.hash.TransformBlock(buffer, offset, count, buffer, offset);
			if (flush && this.transformFinalBlockOnFlush)
			{
				this.hash.TransformFinalBlock(buffer, 0, 0);
			}
		}

		// Token: 0x04000ADD RID: 2781
		private HashAlgorithm hash;

		// Token: 0x04000ADE RID: 2782
		private readonly bool transformFinalBlockOnFlush;

		// Token: 0x04000ADF RID: 2783
		private bool needsHashReset;
	}
}
