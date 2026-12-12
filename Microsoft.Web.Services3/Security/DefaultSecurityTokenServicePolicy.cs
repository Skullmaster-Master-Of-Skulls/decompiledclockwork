using System;
using System.Collections.Generic;
using Microsoft.Web.Services3.Design;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000166 RID: 358
	internal class DefaultSecurityTokenServicePolicy : Policy
	{
		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000B25 RID: 2853 RVA: 0x00030586 File Offset: 0x0002F586
		public static DefaultSecurityTokenServicePolicy Instance
		{
			get
			{
				if (DefaultSecurityTokenServicePolicy.instance == null)
				{
					DefaultSecurityTokenServicePolicy.instance = new DefaultSecurityTokenServicePolicy();
				}
				return DefaultSecurityTokenServicePolicy.instance;
			}
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x0003059E File Offset: 0x0002F59E
		private DefaultSecurityTokenServicePolicy()
			: base(new PolicyAssertion[0])
		{
			base.Assertions.Add(DefaultSecurityTokenServicePolicy.STSAssertion.Instance);
		}

		// Token: 0x04000718 RID: 1816
		private static DefaultSecurityTokenServicePolicy instance;

		// Token: 0x02000167 RID: 359
		private class STSAssertion : SecurityPolicyAssertion
		{
			// Token: 0x17000261 RID: 609
			// (get) Token: 0x06000B27 RID: 2855 RVA: 0x000305BC File Offset: 0x0002F5BC
			public static DefaultSecurityTokenServicePolicy.STSAssertion Instance
			{
				get
				{
					if (DefaultSecurityTokenServicePolicy.STSAssertion.instance == null)
					{
						DefaultSecurityTokenServicePolicy.STSAssertion.instance = new DefaultSecurityTokenServicePolicy.STSAssertion();
					}
					return DefaultSecurityTokenServicePolicy.STSAssertion.instance;
				}
			}

			// Token: 0x06000B28 RID: 2856 RVA: 0x000305D4 File Offset: 0x0002F5D4
			public override SoapFilter CreateClientInputFilter(FilterCreationContext context)
			{
				return new DefaultSecurityTokenServicePolicy.STSAssertion.ClientInputFilter(this);
			}

			// Token: 0x06000B29 RID: 2857 RVA: 0x000305DC File Offset: 0x0002F5DC
			public override SoapFilter CreateClientOutputFilter(FilterCreationContext context)
			{
				return new DefaultSecurityTokenServicePolicy.STSAssertion.ClientOutputFilter(this);
			}

			// Token: 0x06000B2A RID: 2858 RVA: 0x000305E4 File Offset: 0x0002F5E4
			public override SoapFilter CreateServiceInputFilter(FilterCreationContext context)
			{
				return new DefaultSecurityTokenServicePolicy.STSAssertion.ServiceInputFilter(this);
			}

			// Token: 0x06000B2B RID: 2859 RVA: 0x000305EC File Offset: 0x0002F5EC
			public override SoapFilter CreateServiceOutputFilter(FilterCreationContext context)
			{
				return new DefaultSecurityTokenServicePolicy.STSAssertion.ServiceOutputFilter(this);
			}

			// Token: 0x04000719 RID: 1817
			private static DefaultSecurityTokenServicePolicy.STSAssertion instance;

			// Token: 0x02000168 RID: 360
			private class ClientOutputFilter : SecureConversationClientSendSecurityFilter
			{
				// Token: 0x06000B2D RID: 2861 RVA: 0x000305FC File Offset: 0x0002F5FC
				public ClientOutputFilter(DefaultSecurityTokenServicePolicy.STSAssertion assertion)
					: base(assertion)
				{
				}

				// Token: 0x06000B2E RID: 2862 RVA: 0x00030605 File Offset: 0x0002F605
				public override void SecureMessage(SoapEnvelope envelope, Security security, MessageProtectionRequirements request)
				{
					throw new InvalidOperationException(SR.GetString("WSE2218"));
				}
			}

			// Token: 0x02000169 RID: 361
			private class ServiceInputFilter : SecureConversationServiceReceiveSecurityFilter
			{
				// Token: 0x06000B2F RID: 2863 RVA: 0x00030616 File Offset: 0x0002F616
				public ServiceInputFilter(DefaultSecurityTokenServicePolicy.STSAssertion assertion)
					: base(assertion)
				{
				}

				// Token: 0x06000B30 RID: 2864 RVA: 0x0003061F File Offset: 0x0002F61F
				public override void ValidateMessageSecurity(SoapEnvelope envelope, Security security, MessageProtectionRequirements response)
				{
					throw new InvalidOperationException(SR.GetString("WSE2219"));
				}
			}

			// Token: 0x0200016A RID: 362
			private class ClientInputFilter : SecureConversationClientReceiveSecurityFilter
			{
				// Token: 0x06000B31 RID: 2865 RVA: 0x00030630 File Offset: 0x0002F630
				public ClientInputFilter(DefaultSecurityTokenServicePolicy.STSAssertion assertion)
					: base(assertion)
				{
				}

				// Token: 0x06000B32 RID: 2866 RVA: 0x00030639 File Offset: 0x0002F639
				public override IEnumerable<SecurityToken> GetUnattachedTokensCore(SoapContext context)
				{
					throw new InvalidOperationException(SR.GetString("WSE2218"));
				}

				// Token: 0x06000B33 RID: 2867 RVA: 0x0003064A File Offset: 0x0002F64A
				public override void ValidateMessageSecurity(SoapEnvelope envelope, Security security, MessageProtectionRequirements response)
				{
					throw new InvalidOperationException(SR.GetString("WSE2218"));
				}
			}

			// Token: 0x0200016B RID: 363
			private class ServiceOutputFilter : SecureConversationServiceSendSecurityFilter
			{
				// Token: 0x06000B34 RID: 2868 RVA: 0x0003065B File Offset: 0x0002F65B
				public ServiceOutputFilter(DefaultSecurityTokenServicePolicy.STSAssertion assertion)
					: base(assertion)
				{
				}

				// Token: 0x06000B35 RID: 2869 RVA: 0x00030664 File Offset: 0x0002F664
				public override void SecureMessage(SoapEnvelope envelope, Security security, MessageProtectionRequirements response)
				{
					throw new InvalidOperationException(SR.GetString("WSE2219"));
				}
			}
		}
	}
}
