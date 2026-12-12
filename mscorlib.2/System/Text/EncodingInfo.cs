using System;

namespace System.Text
{
	/// <summary>Provides basic information about an encoding.</summary>
	// Token: 0x02000A47 RID: 2631
	[Serializable]
	public sealed class EncodingInfo
	{
		// Token: 0x06006750 RID: 26448 RVA: 0x0015C052 File Offset: 0x0015A252
		internal EncodingInfo(int codePage, string name, string displayName)
		{
			this.iCodePage = codePage;
			this.strEncodingName = name;
			this.strDisplayName = displayName;
		}

		/// <summary>Gets the code page identifier of the encoding.</summary>
		/// <returns>The code page identifier of the encoding.</returns>
		// Token: 0x170011C5 RID: 4549
		// (get) Token: 0x06006751 RID: 26449 RVA: 0x0015C06F File Offset: 0x0015A26F
		public int CodePage
		{
			get
			{
				return this.iCodePage;
			}
		}

		/// <summary>Gets the name registered with the Internet Assigned Numbers Authority (IANA) for the encoding.</summary>
		/// <returns>The IANA name for the encoding. For more information about the IANA, see www.iana.org.</returns>
		// Token: 0x170011C6 RID: 4550
		// (get) Token: 0x06006752 RID: 26450 RVA: 0x0015C077 File Offset: 0x0015A277
		public string Name
		{
			get
			{
				return this.strEncodingName;
			}
		}

		/// <summary>Gets the human-readable description of the encoding.</summary>
		/// <returns>The human-readable description of the encoding.</returns>
		// Token: 0x170011C7 RID: 4551
		// (get) Token: 0x06006753 RID: 26451 RVA: 0x0015C07F File Offset: 0x0015A27F
		public string DisplayName
		{
			get
			{
				return this.strDisplayName;
			}
		}

		/// <summary>Returns a <see cref="T:System.Text.Encoding" /> object that corresponds to the current <see cref="T:System.Text.EncodingInfo" /> object.</summary>
		/// <returns>A <see cref="T:System.Text.Encoding" /> object that corresponds to the current <see cref="T:System.Text.EncodingInfo" /> object.</returns>
		// Token: 0x06006754 RID: 26452 RVA: 0x0015C087 File Offset: 0x0015A287
		public Encoding GetEncoding()
		{
			return Encoding.GetEncoding(this.iCodePage);
		}

		/// <summary>Gets a value indicating whether the specified object is equal to the current <see cref="T:System.Text.EncodingInfo" /> object.</summary>
		/// <param name="value">An object to compare to the current <see cref="T:System.Text.EncodingInfo" /> object.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> is a <see cref="T:System.Text.EncodingInfo" /> object and is equal to the current <see cref="T:System.Text.EncodingInfo" /> object; otherwise, <see langword="false" />.</returns>
		// Token: 0x06006755 RID: 26453 RVA: 0x0015C094 File Offset: 0x0015A294
		public override bool Equals(object value)
		{
			EncodingInfo encodingInfo = value as EncodingInfo;
			return encodingInfo != null && this.CodePage == encodingInfo.CodePage;
		}

		/// <summary>Returns the hash code for the current <see cref="T:System.Text.EncodingInfo" /> object.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06006756 RID: 26454 RVA: 0x0015C0BB File Offset: 0x0015A2BB
		public override int GetHashCode()
		{
			return this.CodePage;
		}

		// Token: 0x04002DFA RID: 11770
		private int iCodePage;

		// Token: 0x04002DFB RID: 11771
		private string strEncodingName;

		// Token: 0x04002DFC RID: 11772
		private string strDisplayName;
	}
}
