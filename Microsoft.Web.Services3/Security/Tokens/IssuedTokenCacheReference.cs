using System;

namespace Microsoft.Web.Services3.Security.Tokens
{
	// Token: 0x02000230 RID: 560
	public class IssuedTokenCacheReference
	{
		// Token: 0x06001055 RID: 4181 RVA: 0x00046F50 File Offset: 0x00045F50
		public IssuedTokenCacheReference(SecurityToken token)
		{
			if (token == null)
			{
				throw new ArgumentNullException("token");
			}
			SecurityTokenReference securityTokenReference = token.AttachedReference;
			SecurityTokenReference securityTokenReference2 = token.UnattachedReference;
			if (securityTokenReference == null && securityTokenReference2 == null)
			{
				throw new ArgumentException(SR.GetString("WSE2409"), "token");
			}
			this._internalReference = securityTokenReference;
			this._externalReference = securityTokenReference2;
		}

		// Token: 0x06001056 RID: 4182 RVA: 0x00046FB2 File Offset: 0x00045FB2
		public IssuedTokenCacheReference(SecurityTokenReference internalReference, SecurityTokenReference externalReference)
		{
			if (internalReference == null && externalReference == null)
			{
				throw new ArgumentException(SR.GetString("WSE2409"), "token");
			}
			this._internalReference = internalReference;
			this._externalReference = externalReference;
		}

		// Token: 0x06001057 RID: 4183 RVA: 0x00046FE4 File Offset: 0x00045FE4
		public override bool Equals(object obj)
		{
			if (obj == null || obj.GetType() != base.GetType())
			{
				return false;
			}
			IssuedTokenCacheReference issuedTokenCacheReference = obj as IssuedTokenCacheReference;
			return (this.InternalReference == null || this.InternalReference.Equals(issuedTokenCacheReference.InternalReference)) && (this.InternalReference != null || issuedTokenCacheReference.InternalReference == null) && (this.ExternalReference == null || this.ExternalReference.Equals(issuedTokenCacheReference.ExternalReference)) && (this.ExternalReference != null || issuedTokenCacheReference.ExternalReference == null);
		}

		// Token: 0x06001058 RID: 4184 RVA: 0x0004706C File Offset: 0x0004606C
		public override int GetHashCode()
		{
			int num = 0;
			if (this._internalReference != null)
			{
				num += this._internalReference.GetHashCode();
			}
			if (this._externalReference != null)
			{
				num += this._externalReference.GetHashCode();
			}
			return num;
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06001059 RID: 4185 RVA: 0x000470A8 File Offset: 0x000460A8
		public SecurityTokenReference InternalReference
		{
			get
			{
				return this._internalReference;
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x0600105A RID: 4186 RVA: 0x000470B0 File Offset: 0x000460B0
		public SecurityTokenReference ExternalReference
		{
			get
			{
				return this._externalReference;
			}
		}

		// Token: 0x0400096F RID: 2415
		private SecurityTokenReference _internalReference;

		// Token: 0x04000970 RID: 2416
		private SecurityTokenReference _externalReference;
	}
}
