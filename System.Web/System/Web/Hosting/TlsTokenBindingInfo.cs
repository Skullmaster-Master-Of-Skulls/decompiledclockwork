using System;

namespace System.Web.Hosting
{
	// Token: 0x020007EE RID: 2030
	internal sealed class TlsTokenBindingInfo : ITlsTokenBindingInfo
	{
		// Token: 0x060060DD RID: 24797 RVA: 0x0014DEC7 File Offset: 0x0014C0C7
		internal TlsTokenBindingInfo(byte[] providedTokenBindingId, byte[] referredTokenBindingId)
		{
			this._providedTokenBindingId = providedTokenBindingId;
			this._referredTokenBindingId = referredTokenBindingId;
		}

		// Token: 0x060060DE RID: 24798 RVA: 0x0014DEDD File Offset: 0x0014C0DD
		public byte[] GetProvidedTokenBindingId()
		{
			if (this._providedTokenBindingId == null)
			{
				return null;
			}
			return (byte[])this._providedTokenBindingId.Clone();
		}

		// Token: 0x060060DF RID: 24799 RVA: 0x0014DEF9 File Offset: 0x0014C0F9
		public byte[] GetReferredTokenBindingId()
		{
			if (this._referredTokenBindingId == null)
			{
				return null;
			}
			return (byte[])this._referredTokenBindingId.Clone();
		}

		// Token: 0x04003266 RID: 12902
		private readonly byte[] _providedTokenBindingId;

		// Token: 0x04003267 RID: 12903
		private readonly byte[] _referredTokenBindingId;
	}
}
