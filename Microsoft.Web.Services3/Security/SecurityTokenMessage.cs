using System;
using Microsoft.Web.Services3.Design;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x0200018D RID: 397
	public abstract class SecurityTokenMessage : OpenElement
	{
		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000C8A RID: 3210 RVA: 0x000375BF File Offset: 0x000365BF
		// (set) Token: 0x06000C8B RID: 3211 RVA: 0x000375C7 File Offset: 0x000365C7
		public AppliesTo AppliesTo
		{
			get
			{
				return this._appliesTo;
			}
			set
			{
				this._appliesTo = value;
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000C8C RID: 3212 RVA: 0x000375D0 File Offset: 0x000365D0
		// (set) Token: 0x06000C8D RID: 3213 RVA: 0x000375D8 File Offset: 0x000365D8
		public Uri Context
		{
			get
			{
				return this._context;
			}
			set
			{
				this._context = value;
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000C8E RID: 3214 RVA: 0x000375E1 File Offset: 0x000365E1
		// (set) Token: 0x06000C8F RID: 3215 RVA: 0x000375E9 File Offset: 0x000365E9
		public Entropy Entropy
		{
			get
			{
				return this._entropy;
			}
			set
			{
				this._entropy = value;
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000C90 RID: 3216 RVA: 0x000375F2 File Offset: 0x000365F2
		// (set) Token: 0x06000C91 RID: 3217 RVA: 0x000375FA File Offset: 0x000365FA
		public LifeTime LifeTime
		{
			get
			{
				return this._lifeTime;
			}
			set
			{
				this._lifeTime = value;
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000C92 RID: 3218 RVA: 0x00037603 File Offset: 0x00036603
		// (set) Token: 0x06000C93 RID: 3219 RVA: 0x0003760B File Offset: 0x0003660B
		public string TokenType
		{
			get
			{
				return this._tokenType;
			}
			set
			{
				this._tokenType = value;
			}
		}

		// Token: 0x0400079A RID: 1946
		private string _tokenType;

		// Token: 0x0400079B RID: 1947
		private AppliesTo _appliesTo;

		// Token: 0x0400079C RID: 1948
		private Uri _context;

		// Token: 0x0400079D RID: 1949
		private Entropy _entropy;

		// Token: 0x0400079E RID: 1950
		private LifeTime _lifeTime;
	}
}
