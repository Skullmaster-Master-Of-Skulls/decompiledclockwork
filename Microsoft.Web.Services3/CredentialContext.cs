using System;
using Microsoft.Web.Services3.Security;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000164 RID: 356
	public class CredentialContext
	{
		// Token: 0x06000B0A RID: 2826 RVA: 0x0002FEC8 File Offset: 0x0002EEC8
		internal CredentialContext(SoapContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("credentials");
			}
			this.context = context;
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000B0B RID: 2827 RVA: 0x0002FEE5 File Offset: 0x0002EEE5
		public CredentialSet UltimateReceiver
		{
			get
			{
				return this[string.Empty];
			}
		}

		// Token: 0x1700025F RID: 607
		public CredentialSet this[string actor]
		{
			get
			{
				if (actor == null)
				{
					throw new ArgumentOutOfRangeException("actor");
				}
				CredentialSet credentialSet = this.context.OperationState.Get<CredentialSet>(actor);
				if (credentialSet == null)
				{
					credentialSet = new CredentialSet();
					this.SetCredentials(credentialSet, actor);
				}
				return credentialSet;
			}
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x0002FF34 File Offset: 0x0002EF34
		public CredentialSet SetCredentials(CredentialSet credentials)
		{
			return this.SetCredentials(credentials, string.Empty);
		}

		// Token: 0x06000B0E RID: 2830 RVA: 0x0002FF42 File Offset: 0x0002EF42
		public CredentialSet SetCredentials(CredentialSet credentials, string actor)
		{
			if (credentials == null)
			{
				throw new ArgumentNullException("credentials");
			}
			if (actor == null)
			{
				throw new ArgumentNullException("actor");
			}
			return this.context.OperationState.Set<CredentialSet>(credentials, actor);
		}

		// Token: 0x06000B0F RID: 2831 RVA: 0x0002FF72 File Offset: 0x0002EF72
		public void SetSecurityContextToken(SecurityContextToken token)
		{
			this.SetSecurityContextToken(token, string.Empty);
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x0002FF80 File Offset: 0x0002EF80
		public void SetSecurityContextToken(SecurityContextToken token, string actor)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			if (actor == null)
			{
				throw new ArgumentNullException("actor");
			}
			this.context.SessionState.Set<SecureConversationCorrelationState>(new SecureConversationCorrelationState(token), actor);
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x0002FFB6 File Offset: 0x0002EFB6
		public SecurityContextToken GetSecurityContextToken()
		{
			return this.GetSecurityContextToken(string.Empty);
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x0002FFC4 File Offset: 0x0002EFC4
		public SecurityContextToken GetSecurityContextToken(string actor)
		{
			if (actor == null)
			{
				throw new ArgumentNullException("actor");
			}
			SecureConversationCorrelationState secureConversationCorrelationState = this.context.SessionState.Get<SecureConversationCorrelationState>(actor);
			if (secureConversationCorrelationState != null)
			{
				return secureConversationCorrelationState.Token;
			}
			return null;
		}

		// Token: 0x04000715 RID: 1813
		private SoapContext context;
	}
}
