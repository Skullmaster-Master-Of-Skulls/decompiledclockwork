using System;

namespace Microsoft.Web.Services3.Referral
{
	// Token: 0x0200015C RID: 348
	public class Registration
	{
		// Token: 0x06000ACF RID: 2767 RVA: 0x0002F4B8 File Offset: 0x0002E4B8
		public Registration()
		{
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x0002F4C0 File Offset: 0x0002E4C0
		public Registration(Referral referral)
		{
			if (referral == null)
			{
				throw new ArgumentNullException("referral");
			}
			referral.CheckValid();
			this._referral = referral;
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000AD1 RID: 2769 RVA: 0x0002F4E3 File Offset: 0x0002E4E3
		// (set) Token: 0x06000AD2 RID: 2770 RVA: 0x0002F4EB File Offset: 0x0002E4EB
		public Referral Referral
		{
			get
			{
				return this._referral;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("Referral");
				}
				value.CheckValid();
				this._referral = value;
			}
		}

		// Token: 0x0400070A RID: 1802
		private Referral _referral;
	}
}
