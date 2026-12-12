using System;
using System.IO;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000474 RID: 1140
	public class ServerSrpParams
	{
		// Token: 0x06001E31 RID: 7729 RVA: 0x0009EEF0 File Offset: 0x0009DEF0
		public ServerSrpParams(BigInteger N, BigInteger g, byte[] s, BigInteger B)
		{
			this.m_N = N;
			this.m_g = g;
			this.m_s = Arrays.Clone(s);
			this.m_B = B;
		}

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x06001E32 RID: 7730 RVA: 0x0009EF28 File Offset: 0x0009DF28
		public virtual BigInteger B
		{
			get
			{
				return this.m_B;
			}
		}

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x06001E33 RID: 7731 RVA: 0x0009EF3C File Offset: 0x0009DF3C
		public virtual BigInteger G
		{
			get
			{
				return this.m_g;
			}
		}

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x06001E34 RID: 7732 RVA: 0x0009EF50 File Offset: 0x0009DF50
		public virtual BigInteger N
		{
			get
			{
				return this.m_N;
			}
		}

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x06001E35 RID: 7733 RVA: 0x0009EF64 File Offset: 0x0009DF64
		public virtual byte[] S
		{
			get
			{
				return this.m_s;
			}
		}

		// Token: 0x06001E36 RID: 7734 RVA: 0x0009EF78 File Offset: 0x0009DF78
		public virtual void Encode(Stream output)
		{
			TlsSrpUtilities.WriteSrpParameter(this.m_N, output);
			TlsSrpUtilities.WriteSrpParameter(this.m_g, output);
			TlsUtilities.WriteOpaque8(this.m_s, output);
			TlsSrpUtilities.WriteSrpParameter(this.m_B, output);
		}

		// Token: 0x06001E37 RID: 7735 RVA: 0x0009EFB8 File Offset: 0x0009DFB8
		public static ServerSrpParams Parse(Stream input)
		{
			BigInteger bigInteger = TlsSrpUtilities.ReadSrpParameter(input);
			BigInteger bigInteger2 = TlsSrpUtilities.ReadSrpParameter(input);
			byte[] array = TlsUtilities.ReadOpaque8(input);
			BigInteger bigInteger3 = TlsSrpUtilities.ReadSrpParameter(input);
			return new ServerSrpParams(bigInteger, bigInteger2, array, bigInteger3);
		}

		// Token: 0x040013A5 RID: 5029
		protected BigInteger m_N;

		// Token: 0x040013A6 RID: 5030
		protected BigInteger m_g;

		// Token: 0x040013A7 RID: 5031
		protected BigInteger m_B;

		// Token: 0x040013A8 RID: 5032
		protected byte[] m_s;
	}
}
