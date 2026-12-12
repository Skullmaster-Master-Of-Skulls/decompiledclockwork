using System;
using System.IO;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x0200020C RID: 524
	public abstract class SignatureFormatter
	{
		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06000F09 RID: 3849
		public abstract string AlgorithmURI { get; }

		// Token: 0x06000F0A RID: 3850
		public abstract byte[] Sign(byte[] data);

		// Token: 0x06000F0B RID: 3851
		public abstract byte[] Sign(Stream data);

		// Token: 0x06000F0C RID: 3852
		public abstract bool Verify(byte[] signature, byte[] data);

		// Token: 0x06000F0D RID: 3853
		public abstract bool Verify(byte[] signature, Stream data);
	}
}
