using System;
using System.Collections;
using Org.BouncyCastle.Crypto.Agreement.Srp;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200043F RID: 1087
	public class DefaultTlsSrpGroupVerifier : TlsSrpGroupVerifier
	{
		// Token: 0x06001D15 RID: 7445 RVA: 0x00099A84 File Offset: 0x00098A84
		static DefaultTlsSrpGroupVerifier()
		{
			DefaultTlsSrpGroupVerifier.DefaultGroups.Add(Srp6StandardGroups.rfc5054_1024);
			DefaultTlsSrpGroupVerifier.DefaultGroups.Add(Srp6StandardGroups.rfc5054_1536);
			DefaultTlsSrpGroupVerifier.DefaultGroups.Add(Srp6StandardGroups.rfc5054_2048);
			DefaultTlsSrpGroupVerifier.DefaultGroups.Add(Srp6StandardGroups.rfc5054_3072);
			DefaultTlsSrpGroupVerifier.DefaultGroups.Add(Srp6StandardGroups.rfc5054_4096);
			DefaultTlsSrpGroupVerifier.DefaultGroups.Add(Srp6StandardGroups.rfc5054_6144);
			DefaultTlsSrpGroupVerifier.DefaultGroups.Add(Srp6StandardGroups.rfc5054_8192);
		}

		// Token: 0x06001D16 RID: 7446 RVA: 0x00099B0C File Offset: 0x00098B0C
		public DefaultTlsSrpGroupVerifier()
			: this(DefaultTlsSrpGroupVerifier.DefaultGroups)
		{
		}

		// Token: 0x06001D17 RID: 7447 RVA: 0x00099B24 File Offset: 0x00098B24
		public DefaultTlsSrpGroupVerifier(IList groups)
		{
			this.mGroups = groups;
		}

		// Token: 0x06001D18 RID: 7448 RVA: 0x00099B40 File Offset: 0x00098B40
		public virtual bool Accept(Srp6GroupParameters group)
		{
			foreach (object obj in this.mGroups)
			{
				Srp6GroupParameters srp6GroupParameters = (Srp6GroupParameters)obj;
				if (this.AreGroupsEqual(group, srp6GroupParameters))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001D19 RID: 7449 RVA: 0x00099BB0 File Offset: 0x00098BB0
		protected virtual bool AreGroupsEqual(Srp6GroupParameters a, Srp6GroupParameters b)
		{
			return a == b || (this.AreParametersEqual(a.N, b.N) && this.AreParametersEqual(a.G, b.G));
		}

		// Token: 0x06001D1A RID: 7450 RVA: 0x00099BEC File Offset: 0x00098BEC
		protected virtual bool AreParametersEqual(BigInteger a, BigInteger b)
		{
			return a == b || a.Equals(b);
		}

		// Token: 0x04001269 RID: 4713
		protected static readonly IList DefaultGroups = Platform.CreateArrayList();

		// Token: 0x0400126A RID: 4714
		protected readonly IList mGroups;
	}
}
