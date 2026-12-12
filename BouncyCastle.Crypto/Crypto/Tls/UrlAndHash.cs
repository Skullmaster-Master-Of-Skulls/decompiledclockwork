using System;
using System.IO;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x020004AE RID: 1198
	public class UrlAndHash
	{
		// Token: 0x060020A5 RID: 8357 RVA: 0x000AB308 File Offset: 0x000AA308
		public UrlAndHash(string url, byte[] sha1Hash)
		{
			if (url == null || url.Length < 1 || url.Length >= 65536)
			{
				throw new ArgumentException("must have length from 1 to (2^16 - 1)", "url");
			}
			if (sha1Hash != null && sha1Hash.Length != 20)
			{
				throw new ArgumentException("must have length == 20, if present", "sha1Hash");
			}
			this.mUrl = url;
			this.mSha1Hash = sha1Hash;
		}

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x060020A6 RID: 8358 RVA: 0x000AB36C File Offset: 0x000AA36C
		public virtual string Url
		{
			get
			{
				return this.mUrl;
			}
		}

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x060020A7 RID: 8359 RVA: 0x000AB380 File Offset: 0x000AA380
		public virtual byte[] Sha1Hash
		{
			get
			{
				return this.mSha1Hash;
			}
		}

		// Token: 0x060020A8 RID: 8360 RVA: 0x000AB394 File Offset: 0x000AA394
		public virtual void Encode(Stream output)
		{
			byte[] array = Strings.ToByteArray(this.mUrl);
			TlsUtilities.WriteOpaque16(array, output);
			if (this.mSha1Hash == null)
			{
				TlsUtilities.WriteUint8(0, output);
				return;
			}
			TlsUtilities.WriteUint8(1, output);
			output.Write(this.mSha1Hash, 0, this.mSha1Hash.Length);
		}

		// Token: 0x060020A9 RID: 8361 RVA: 0x000AB3E0 File Offset: 0x000AA3E0
		public static UrlAndHash Parse(TlsContext context, Stream input)
		{
			byte[] array = TlsUtilities.ReadOpaque16(input);
			if (array.Length < 1)
			{
				throw new TlsFatalAlert(47);
			}
			string text = Strings.FromByteArray(array);
			byte[] array2 = null;
			switch (TlsUtilities.ReadUint8(input))
			{
			case 0:
				if (TlsUtilities.IsTlsV12(context))
				{
					throw new TlsFatalAlert(47);
				}
				break;
			case 1:
				array2 = TlsUtilities.ReadFully(20, input);
				break;
			default:
				throw new TlsFatalAlert(47);
			}
			return new UrlAndHash(text, array2);
		}

		// Token: 0x04001489 RID: 5257
		protected readonly string mUrl;

		// Token: 0x0400148A RID: 5258
		protected readonly byte[] mSha1Hash;
	}
}
