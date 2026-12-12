using System;
using System.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200045D RID: 1117
	public class HeartbeatExtension
	{
		// Token: 0x06001DB9 RID: 7609 RVA: 0x0009D818 File Offset: 0x0009C818
		public HeartbeatExtension(byte mode)
		{
			if (!HeartbeatMode.IsValid(mode))
			{
				throw new ArgumentException("not a valid HeartbeatMode value", "mode");
			}
			this.mMode = mode;
		}

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x06001DBA RID: 7610 RVA: 0x0009D84C File Offset: 0x0009C84C
		public virtual byte Mode
		{
			get
			{
				return this.mMode;
			}
		}

		// Token: 0x06001DBB RID: 7611 RVA: 0x0009D860 File Offset: 0x0009C860
		public virtual void Encode(Stream output)
		{
			TlsUtilities.WriteUint8(this.mMode, output);
		}

		// Token: 0x06001DBC RID: 7612 RVA: 0x0009D87C File Offset: 0x0009C87C
		public static HeartbeatExtension Parse(Stream input)
		{
			byte b = TlsUtilities.ReadUint8(input);
			if (!HeartbeatMode.IsValid(b))
			{
				throw new TlsFatalAlert(47);
			}
			return new HeartbeatExtension(b);
		}

		// Token: 0x0400131D RID: 4893
		protected readonly byte mMode;
	}
}
