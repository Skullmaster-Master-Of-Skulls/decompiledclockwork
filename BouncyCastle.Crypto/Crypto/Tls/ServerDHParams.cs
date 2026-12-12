using System;
using System.IO;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200046F RID: 1135
	public class ServerDHParams
	{
		// Token: 0x06001E1D RID: 7709 RVA: 0x0009EB78 File Offset: 0x0009DB78
		public ServerDHParams(DHPublicKeyParameters publicKey)
		{
			if (publicKey == null)
			{
				throw new ArgumentNullException("publicKey");
			}
			this.mPublicKey = publicKey;
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x06001E1E RID: 7710 RVA: 0x0009EBA0 File Offset: 0x0009DBA0
		public virtual DHPublicKeyParameters PublicKey
		{
			get
			{
				return this.mPublicKey;
			}
		}

		// Token: 0x06001E1F RID: 7711 RVA: 0x0009EBB4 File Offset: 0x0009DBB4
		public virtual void Encode(Stream output)
		{
			DHParameters parameters = this.mPublicKey.Parameters;
			BigInteger y = this.mPublicKey.Y;
			TlsDHUtilities.WriteDHParameter(parameters.P, output);
			TlsDHUtilities.WriteDHParameter(parameters.G, output);
			TlsDHUtilities.WriteDHParameter(y, output);
		}

		// Token: 0x06001E20 RID: 7712 RVA: 0x0009EBF8 File Offset: 0x0009DBF8
		public static ServerDHParams Parse(Stream input)
		{
			BigInteger bigInteger = TlsDHUtilities.ReadDHParameter(input);
			BigInteger bigInteger2 = TlsDHUtilities.ReadDHParameter(input);
			BigInteger bigInteger3 = TlsDHUtilities.ReadDHParameter(input);
			return new ServerDHParams(TlsDHUtilities.ValidateDHPublicKey(new DHPublicKeyParameters(bigInteger3, new DHParameters(bigInteger, bigInteger2))));
		}

		// Token: 0x040013A1 RID: 5025
		protected readonly DHPublicKeyParameters mPublicKey;
	}
}
