using System;
using Org.BouncyCastle.Crypto.Agreement.Srp;
using Org.BouncyCastle.Crypto.Macs;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200047C RID: 1148
	public class SimulatedTlsSrpIdentityManager : TlsSrpIdentityManager
	{
		// Token: 0x06001E5A RID: 7770 RVA: 0x0009F4C8 File Offset: 0x0009E4C8
		public static SimulatedTlsSrpIdentityManager GetRfc5054Default(Srp6GroupParameters group, byte[] seedKey)
		{
			Srp6VerifierGenerator srp6VerifierGenerator = new Srp6VerifierGenerator();
			srp6VerifierGenerator.Init(group, TlsUtilities.CreateHash(2));
			HMac hmac = new HMac(TlsUtilities.CreateHash(2));
			hmac.Init(new KeyParameter(seedKey));
			return new SimulatedTlsSrpIdentityManager(group, srp6VerifierGenerator, hmac);
		}

		// Token: 0x06001E5B RID: 7771 RVA: 0x0009F508 File Offset: 0x0009E508
		public SimulatedTlsSrpIdentityManager(Srp6GroupParameters group, Srp6VerifierGenerator verifierGenerator, IMac mac)
		{
			this.mGroup = group;
			this.mVerifierGenerator = verifierGenerator;
			this.mMac = mac;
		}

		// Token: 0x06001E5C RID: 7772 RVA: 0x0009F530 File Offset: 0x0009E530
		public virtual TlsSrpLoginParameters GetLoginParameters(byte[] identity)
		{
			this.mMac.BlockUpdate(SimulatedTlsSrpIdentityManager.PREFIX_SALT, 0, SimulatedTlsSrpIdentityManager.PREFIX_SALT.Length);
			this.mMac.BlockUpdate(identity, 0, identity.Length);
			byte[] array = new byte[this.mMac.GetMacSize()];
			this.mMac.DoFinal(array, 0);
			this.mMac.BlockUpdate(SimulatedTlsSrpIdentityManager.PREFIX_PASSWORD, 0, SimulatedTlsSrpIdentityManager.PREFIX_PASSWORD.Length);
			this.mMac.BlockUpdate(identity, 0, identity.Length);
			byte[] array2 = new byte[this.mMac.GetMacSize()];
			this.mMac.DoFinal(array2, 0);
			BigInteger bigInteger = this.mVerifierGenerator.GenerateVerifier(array, identity, array2);
			return new TlsSrpLoginParameters(this.mGroup, bigInteger, array);
		}

		// Token: 0x040013BE RID: 5054
		private static readonly byte[] PREFIX_PASSWORD = Strings.ToByteArray("password");

		// Token: 0x040013BF RID: 5055
		private static readonly byte[] PREFIX_SALT = Strings.ToByteArray("salt");

		// Token: 0x040013C0 RID: 5056
		protected readonly Srp6GroupParameters mGroup;

		// Token: 0x040013C1 RID: 5057
		protected readonly Srp6VerifierGenerator mVerifierGenerator;

		// Token: 0x040013C2 RID: 5058
		protected readonly IMac mMac;
	}
}
