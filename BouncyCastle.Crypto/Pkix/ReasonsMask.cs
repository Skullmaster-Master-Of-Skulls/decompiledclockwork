using System;
using Org.BouncyCastle.Asn1.X509;

namespace Org.BouncyCastle.Pkix
{
	// Token: 0x020005E6 RID: 1510
	internal class ReasonsMask
	{
		// Token: 0x06002FA9 RID: 12201 RVA: 0x000FDB94 File Offset: 0x000FCB94
		internal ReasonsMask(int reasons)
		{
			this._reasons = reasons;
		}

		// Token: 0x06002FAA RID: 12202 RVA: 0x000FDBB0 File Offset: 0x000FCBB0
		internal ReasonsMask()
			: this(0)
		{
		}

		// Token: 0x06002FAB RID: 12203 RVA: 0x000FDBC4 File Offset: 0x000FCBC4
		internal void AddReasons(ReasonsMask mask)
		{
			this._reasons |= mask.Reasons.IntValue;
		}

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x06002FAC RID: 12204 RVA: 0x000FDBEC File Offset: 0x000FCBEC
		internal bool IsAllReasons
		{
			get
			{
				return this._reasons == ReasonsMask.AllReasons._reasons;
			}
		}

		// Token: 0x06002FAD RID: 12205 RVA: 0x000FDC0C File Offset: 0x000FCC0C
		internal ReasonsMask Intersect(ReasonsMask mask)
		{
			ReasonsMask reasonsMask = new ReasonsMask();
			reasonsMask.AddReasons(new ReasonsMask(this._reasons & mask.Reasons.IntValue));
			return reasonsMask;
		}

		// Token: 0x06002FAE RID: 12206 RVA: 0x000FDC40 File Offset: 0x000FCC40
		internal bool HasNewReasons(ReasonsMask mask)
		{
			return (this._reasons | (mask.Reasons.IntValue ^ this._reasons)) != 0;
		}

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x06002FAF RID: 12207 RVA: 0x000FDC6C File Offset: 0x000FCC6C
		public ReasonFlags Reasons
		{
			get
			{
				return new ReasonFlags(this._reasons);
			}
		}

		// Token: 0x04001759 RID: 5977
		private int _reasons;

		// Token: 0x0400175A RID: 5978
		internal static readonly ReasonsMask AllReasons = new ReasonsMask(33023);
	}
}
