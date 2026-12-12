using System;
using System.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000443 RID: 1091
	public class DigitallySigned
	{
		// Token: 0x06001D32 RID: 7474 RVA: 0x0009A16C File Offset: 0x0009916C
		public DigitallySigned(SignatureAndHashAlgorithm algorithm, byte[] signature)
		{
			if (signature == null)
			{
				throw new ArgumentNullException("signature");
			}
			this.mAlgorithm = algorithm;
			this.mSignature = signature;
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x06001D33 RID: 7475 RVA: 0x0009A19C File Offset: 0x0009919C
		public virtual SignatureAndHashAlgorithm Algorithm
		{
			get
			{
				return this.mAlgorithm;
			}
		}

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06001D34 RID: 7476 RVA: 0x0009A1B0 File Offset: 0x000991B0
		public virtual byte[] Signature
		{
			get
			{
				return this.mSignature;
			}
		}

		// Token: 0x06001D35 RID: 7477 RVA: 0x0009A1C4 File Offset: 0x000991C4
		public virtual void Encode(Stream output)
		{
			if (this.mAlgorithm != null)
			{
				this.mAlgorithm.Encode(output);
			}
			TlsUtilities.WriteOpaque16(this.mSignature, output);
		}

		// Token: 0x06001D36 RID: 7478 RVA: 0x0009A1F4 File Offset: 0x000991F4
		public static DigitallySigned Parse(TlsContext context, Stream input)
		{
			SignatureAndHashAlgorithm signatureAndHashAlgorithm = null;
			if (TlsUtilities.IsTlsV12(context))
			{
				signatureAndHashAlgorithm = SignatureAndHashAlgorithm.Parse(input);
			}
			byte[] array = TlsUtilities.ReadOpaque16(input);
			return new DigitallySigned(signatureAndHashAlgorithm, array);
		}

		// Token: 0x04001271 RID: 4721
		protected readonly SignatureAndHashAlgorithm mAlgorithm;

		// Token: 0x04001272 RID: 4722
		protected readonly byte[] mSignature;
	}
}
