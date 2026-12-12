using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200046A RID: 1130
	public sealed class ProtocolVersion
	{
		// Token: 0x06001DD9 RID: 7641 RVA: 0x0009DDBC File Offset: 0x0009CDBC
		private ProtocolVersion(int v, string name)
		{
			this.version = v & 65535;
			this.name = name;
		}

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x06001DDA RID: 7642 RVA: 0x0009DDE4 File Offset: 0x0009CDE4
		public int FullVersion
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x06001DDB RID: 7643 RVA: 0x0009DDF8 File Offset: 0x0009CDF8
		public int MajorVersion
		{
			get
			{
				return this.version >> 8;
			}
		}

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x06001DDC RID: 7644 RVA: 0x0009DE10 File Offset: 0x0009CE10
		public int MinorVersion
		{
			get
			{
				return this.version & 255;
			}
		}

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x06001DDD RID: 7645 RVA: 0x0009DE2C File Offset: 0x0009CE2C
		public bool IsDtls
		{
			get
			{
				return this.MajorVersion == 254;
			}
		}

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x06001DDE RID: 7646 RVA: 0x0009DE48 File Offset: 0x0009CE48
		public bool IsSsl
		{
			get
			{
				return this == ProtocolVersion.SSLv3;
			}
		}

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x06001DDF RID: 7647 RVA: 0x0009DE60 File Offset: 0x0009CE60
		public bool IsTls
		{
			get
			{
				return this.MajorVersion == 3;
			}
		}

		// Token: 0x06001DE0 RID: 7648 RVA: 0x0009DE78 File Offset: 0x0009CE78
		public ProtocolVersion GetEquivalentTLSVersion()
		{
			if (!this.IsDtls)
			{
				return this;
			}
			if (this == ProtocolVersion.DTLSv10)
			{
				return ProtocolVersion.TLSv11;
			}
			return ProtocolVersion.TLSv12;
		}

		// Token: 0x06001DE1 RID: 7649 RVA: 0x0009DEA4 File Offset: 0x0009CEA4
		public bool IsEqualOrEarlierVersionOf(ProtocolVersion version)
		{
			if (this.MajorVersion != version.MajorVersion)
			{
				return false;
			}
			int num = version.MinorVersion - this.MinorVersion;
			if (!this.IsDtls)
			{
				return num >= 0;
			}
			return num <= 0;
		}

		// Token: 0x06001DE2 RID: 7650 RVA: 0x0009DEE8 File Offset: 0x0009CEE8
		public bool IsLaterVersionOf(ProtocolVersion version)
		{
			if (this.MajorVersion != version.MajorVersion)
			{
				return false;
			}
			int num = version.MinorVersion - this.MinorVersion;
			if (!this.IsDtls)
			{
				return num < 0;
			}
			return num > 0;
		}

		// Token: 0x06001DE3 RID: 7651 RVA: 0x0009DF24 File Offset: 0x0009CF24
		public override bool Equals(object other)
		{
			return this == other || (other is ProtocolVersion && this.Equals((ProtocolVersion)other));
		}

		// Token: 0x06001DE4 RID: 7652 RVA: 0x0009DF50 File Offset: 0x0009CF50
		public bool Equals(ProtocolVersion other)
		{
			return other != null && this.version == other.version;
		}

		// Token: 0x06001DE5 RID: 7653 RVA: 0x0009DF70 File Offset: 0x0009CF70
		public override int GetHashCode()
		{
			return this.version;
		}

		// Token: 0x06001DE6 RID: 7654 RVA: 0x0009DF84 File Offset: 0x0009CF84
		public static ProtocolVersion Get(int major, int minor)
		{
			if (major != 3)
			{
				if (major != 254)
				{
					throw new TlsFatalAlert(47);
				}
				switch (minor)
				{
				case 253:
					return ProtocolVersion.DTLSv12;
				case 254:
					throw new TlsFatalAlert(47);
				case 255:
					return ProtocolVersion.DTLSv10;
				default:
					return ProtocolVersion.GetUnknownVersion(major, minor, "DTLS");
				}
			}
			else
			{
				switch (minor)
				{
				case 0:
					return ProtocolVersion.SSLv3;
				case 1:
					return ProtocolVersion.TLSv10;
				case 2:
					return ProtocolVersion.TLSv11;
				case 3:
					return ProtocolVersion.TLSv12;
				default:
					return ProtocolVersion.GetUnknownVersion(major, minor, "TLS");
				}
			}
		}

		// Token: 0x06001DE7 RID: 7655 RVA: 0x0009E024 File Offset: 0x0009D024
		public override string ToString()
		{
			return this.name;
		}

		// Token: 0x06001DE8 RID: 7656 RVA: 0x0009E038 File Offset: 0x0009D038
		private static ProtocolVersion GetUnknownVersion(int major, int minor, string prefix)
		{
			TlsUtilities.CheckUint8(major);
			TlsUtilities.CheckUint8(minor);
			int num = (major << 8) | minor;
			string text = Platform.ToUpperInvariant(Convert.ToString(65536 | num, 16).Substring(1));
			return new ProtocolVersion(num, prefix + " 0x" + text);
		}

		// Token: 0x04001370 RID: 4976
		public static readonly ProtocolVersion SSLv3 = new ProtocolVersion(768, "SSL 3.0");

		// Token: 0x04001371 RID: 4977
		public static readonly ProtocolVersion TLSv10 = new ProtocolVersion(769, "TLS 1.0");

		// Token: 0x04001372 RID: 4978
		public static readonly ProtocolVersion TLSv11 = new ProtocolVersion(770, "TLS 1.1");

		// Token: 0x04001373 RID: 4979
		public static readonly ProtocolVersion TLSv12 = new ProtocolVersion(771, "TLS 1.2");

		// Token: 0x04001374 RID: 4980
		public static readonly ProtocolVersion DTLSv10 = new ProtocolVersion(65279, "DTLS 1.0");

		// Token: 0x04001375 RID: 4981
		public static readonly ProtocolVersion DTLSv12 = new ProtocolVersion(65277, "DTLS 1.2");

		// Token: 0x04001376 RID: 4982
		private readonly int version;

		// Token: 0x04001377 RID: 4983
		private readonly string name;
	}
}
