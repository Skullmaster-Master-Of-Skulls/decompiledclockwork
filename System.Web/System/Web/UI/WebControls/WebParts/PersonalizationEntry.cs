using System;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Represents core pieces of custom personalization state information contained in a <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationDictionary" /> object. This class cannot be inherited. </summary>
	// Token: 0x02000558 RID: 1368
	public sealed class PersonalizationEntry
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationEntry" /> class using the specified value and scope.</summary>
		/// <param name="value">An object of personalization data associated with the personalization scope in the <paramref name="scope" /> parameter.</param>
		/// <param name="scope">The <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationScope" /> that applies to the custom personalization information.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="scope" /> is set to a value that is not a valid member of <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationScope" />.</exception>
		// Token: 0x0600459B RID: 17819 RVA: 0x000E56B9 File Offset: 0x000E38B9
		public PersonalizationEntry(object value, PersonalizationScope scope)
			: this(value, scope, false)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationEntry" /> class using the provided parameters.</summary>
		/// <param name="value">An object of personalization data associated with the personalization scope in the <paramref name="scope" /> parameter.</param>
		/// <param name="scope">The <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationScope" /> that applies to the custom personalization information.</param>
		/// <param name="isSensitive">A Boolean value indicating if the custom state information is sensitive and should not be exported.</param>
		// Token: 0x0600459C RID: 17820 RVA: 0x000E56C4 File Offset: 0x000E38C4
		public PersonalizationEntry(object value, PersonalizationScope scope, bool isSensitive)
		{
			PersonalizationProviderHelper.CheckPersonalizationScope(scope);
			this._value = value;
			this._scope = scope;
			this._isSensitive = isSensitive;
		}

		/// <summary>Gets or sets the personalization scope associated with this personalization data entry.</summary>
		/// <returns>The personalization scope associated with this personalization data entry.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="scope" /> is set to a value that is not a valid member of <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationScope" />.</exception>
		// Token: 0x17001486 RID: 5254
		// (get) Token: 0x0600459D RID: 17821 RVA: 0x000E56E7 File Offset: 0x000E38E7
		// (set) Token: 0x0600459E RID: 17822 RVA: 0x000E56EF File Offset: 0x000E38EF
		public PersonalizationScope Scope
		{
			get
			{
				return this._scope;
			}
			set
			{
				if (value < PersonalizationScope.User || value > PersonalizationScope.Shared)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._scope = value;
			}
		}

		/// <summary>Gets or sets the personalization state information for this entry.</summary>
		/// <returns>An object representing personalization state information.</returns>
		// Token: 0x17001487 RID: 5255
		// (get) Token: 0x0600459F RID: 17823 RVA: 0x000E570B File Offset: 0x000E390B
		// (set) Token: 0x060045A0 RID: 17824 RVA: 0x000E5713 File Offset: 0x000E3913
		public object Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
			}
		}

		/// <summary>Gets or sets the Boolean value that indicates if the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationEntry" /> contains sensitive information.</summary>
		/// <returns>
		///     <see langword="true" /> if the sensitive setting for the attribute is set; otherwise <see langword="false" />.</returns>
		// Token: 0x17001488 RID: 5256
		// (get) Token: 0x060045A1 RID: 17825 RVA: 0x000E571C File Offset: 0x000E391C
		// (set) Token: 0x060045A2 RID: 17826 RVA: 0x000E5724 File Offset: 0x000E3924
		public bool IsSensitive
		{
			get
			{
				return this._isSensitive;
			}
			set
			{
				this._isSensitive = value;
			}
		}

		// Token: 0x0400266F RID: 9839
		private PersonalizationScope _scope;

		// Token: 0x04002670 RID: 9840
		private object _value;

		// Token: 0x04002671 RID: 9841
		private bool _isSensitive;
	}
}
