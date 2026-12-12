using System;

namespace System.Security.Authentication.ExtendedProtection
{
	/// <summary>Contains APIs used for token binding.</summary>
	// Token: 0x02000447 RID: 1095
	public class TokenBinding
	{
		// Token: 0x0600288A RID: 10378 RVA: 0x000BA3D4 File Offset: 0x000B85D4
		internal TokenBinding(TokenBindingType bindingType, byte[] rawData)
		{
			this.BindingType = bindingType;
			this._rawTokenBindingId = rawData;
		}

		/// <summary>Gets the raw token binding Id.</summary>
		/// <returns>The raw token binding Id. The first byte of the raw Id, which represents the binding type, is removed.</returns>
		// Token: 0x0600288B RID: 10379 RVA: 0x000BA3EA File Offset: 0x000B85EA
		public byte[] GetRawTokenBindingId()
		{
			if (this._rawTokenBindingId == null)
			{
				return null;
			}
			return (byte[])this._rawTokenBindingId.Clone();
		}

		/// <summary>Gets the token binding type.</summary>
		/// <returns>The token binding type.</returns>
		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x0600288C RID: 10380 RVA: 0x000BA406 File Offset: 0x000B8606
		// (set) Token: 0x0600288D RID: 10381 RVA: 0x000BA40E File Offset: 0x000B860E
		public TokenBindingType BindingType { get; private set; }

		// Token: 0x04002257 RID: 8791
		private byte[] _rawTokenBindingId;
	}
}
