using System;
using Microsoft.Web.Services3.Design;
using Microsoft.Web.Services3.Referral;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x020001AE RID: 430
	internal class Wse2PipelinePolicy : Policy
	{
		// Token: 0x06000DBC RID: 3516 RVA: 0x0003E6AC File Offset: 0x0003D6AC
		public Wse2PipelinePolicy()
			: base(new PolicyAssertion[0])
		{
			base.Assertions.Add(Wse2PipelinePolicy.LegacyReferralAssertion.Instance);
			base.Assertions.Add(Wse2PipelinePolicy.LegacySecurityAssertion.Instance);
		}

		// Token: 0x020001AF RID: 431
		private class LegacySecurityAssertion : PolicyAssertion
		{
			// Token: 0x17000313 RID: 787
			// (get) Token: 0x06000DBD RID: 3517 RVA: 0x0003E6DA File Offset: 0x0003D6DA
			public static Wse2PipelinePolicy.LegacySecurityAssertion Instance
			{
				get
				{
					if (Wse2PipelinePolicy.LegacySecurityAssertion.instance == null)
					{
						Wse2PipelinePolicy.LegacySecurityAssertion.instance = new Wse2PipelinePolicy.LegacySecurityAssertion();
					}
					return Wse2PipelinePolicy.LegacySecurityAssertion.instance;
				}
			}

			// Token: 0x06000DBF RID: 3519 RVA: 0x0003E6FA File Offset: 0x0003D6FA
			public override SoapFilter CreateClientInputFilter(FilterCreationContext context)
			{
				return new Wse2PipelinePolicy.LegacyFilterWrapper(new SecurityInputFilter());
			}

			// Token: 0x06000DC0 RID: 3520 RVA: 0x0003E706 File Offset: 0x0003D706
			public override SoapFilter CreateClientOutputFilter(FilterCreationContext context)
			{
				return new Wse2PipelinePolicy.LegacyFilterWrapper(new SecurityOutputFilter());
			}

			// Token: 0x06000DC1 RID: 3521 RVA: 0x0003E712 File Offset: 0x0003D712
			public override SoapFilter CreateServiceInputFilter(FilterCreationContext context)
			{
				return new Wse2PipelinePolicy.LegacyFilterWrapper(new SecurityInputFilter());
			}

			// Token: 0x06000DC2 RID: 3522 RVA: 0x0003E71E File Offset: 0x0003D71E
			public override SoapFilter CreateServiceOutputFilter(FilterCreationContext context)
			{
				return new Wse2PipelinePolicy.LegacyFilterWrapper(new SecurityOutputFilter());
			}

			// Token: 0x04000826 RID: 2086
			private static Wse2PipelinePolicy.LegacySecurityAssertion instance;
		}

		// Token: 0x020001B0 RID: 432
		private class LegacyReferralAssertion : PolicyAssertion
		{
			// Token: 0x17000314 RID: 788
			// (get) Token: 0x06000DC3 RID: 3523 RVA: 0x0003E72A File Offset: 0x0003D72A
			public static Wse2PipelinePolicy.LegacyReferralAssertion Instance
			{
				get
				{
					if (Wse2PipelinePolicy.LegacyReferralAssertion.instance == null)
					{
						Wse2PipelinePolicy.LegacyReferralAssertion.instance = new Wse2PipelinePolicy.LegacyReferralAssertion();
					}
					return Wse2PipelinePolicy.LegacyReferralAssertion.instance;
				}
			}

			// Token: 0x06000DC5 RID: 3525 RVA: 0x0003E74A File Offset: 0x0003D74A
			public override SoapFilter CreateClientInputFilter(FilterCreationContext context)
			{
				return new Wse2PipelinePolicy.LegacyFilterWrapper(new ReferralInputFilter());
			}

			// Token: 0x06000DC6 RID: 3526 RVA: 0x0003E756 File Offset: 0x0003D756
			public override SoapFilter CreateClientOutputFilter(FilterCreationContext context)
			{
				return new Wse2PipelinePolicy.LegacyFilterWrapper(new ReferralOutputFilter());
			}

			// Token: 0x06000DC7 RID: 3527 RVA: 0x0003E762 File Offset: 0x0003D762
			public override SoapFilter CreateServiceInputFilter(FilterCreationContext context)
			{
				return new Wse2PipelinePolicy.LegacyFilterWrapper(new ReferralInputFilter());
			}

			// Token: 0x06000DC8 RID: 3528 RVA: 0x0003E76E File Offset: 0x0003D76E
			public override SoapFilter CreateServiceOutputFilter(FilterCreationContext context)
			{
				return new Wse2PipelinePolicy.LegacyFilterWrapper(new ReferralOutputFilter());
			}

			// Token: 0x04000827 RID: 2087
			private static Wse2PipelinePolicy.LegacyReferralAssertion instance;
		}

		// Token: 0x020001B1 RID: 433
		private class LegacyFilterWrapper : SoapFilter
		{
			// Token: 0x06000DC9 RID: 3529 RVA: 0x0003E77A File Offset: 0x0003D77A
			public LegacyFilterWrapper(SoapOutputFilter legacy)
			{
				this.legacyOutput = legacy;
			}

			// Token: 0x06000DCA RID: 3530 RVA: 0x0003E789 File Offset: 0x0003D789
			public LegacyFilterWrapper(SoapInputFilter legacy)
			{
				this.legacyInput = legacy;
			}

			// Token: 0x06000DCB RID: 3531 RVA: 0x0003E798 File Offset: 0x0003D798
			public override SoapFilterResult ProcessMessage(SoapEnvelope envelope)
			{
				if (this.legacyInput == null)
				{
					this.legacyOutput.ProcessMessage(envelope);
				}
				else
				{
					this.legacyInput.ProcessMessage(envelope);
				}
				return SoapFilterResult.Continue;
			}

			// Token: 0x04000828 RID: 2088
			private SoapInputFilter legacyInput;

			// Token: 0x04000829 RID: 2089
			private SoapOutputFilter legacyOutput;
		}
	}
}
