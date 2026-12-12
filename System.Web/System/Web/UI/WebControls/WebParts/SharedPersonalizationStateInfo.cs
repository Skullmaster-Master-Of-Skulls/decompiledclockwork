using System;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Represents a lightweight version of shared personalization information about a page. This class cannot be inherited.</summary>
	// Token: 0x0200056A RID: 1386
	[Serializable]
	public sealed class SharedPersonalizationStateInfo : PersonalizationStateInfo
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.SharedPersonalizationStateInfo" /> class. </summary>
		/// <param name="path">The page that the information applies to. <paramref name="path" /> is an application-relative (using tilde syntax) virtual path.</param>
		/// <param name="lastUpdatedDate">A <see cref="T:System.DateTime" /> indicating when the shared information for the page was last updated.</param>
		/// <param name="size">The size, in bytes, of the shared state information for the page.</param>
		/// <param name="sizeOfPersonalizations">The total size, in bytes, of all per-user personalization information that exists for the page.</param>
		/// <param name="countOfPersonalizations">The total number of users who have personalized the page.</param>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="path" />, when trimmed, is an empty string ("").</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="path" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="size" />, <paramref name="sizeOfPersonalizations" /> or <paramref name="countOfPersonalizations" /> is negative.</exception>
		// Token: 0x06004656 RID: 18006 RVA: 0x000E78B1 File Offset: 0x000E5AB1
		public SharedPersonalizationStateInfo(string path, DateTime lastUpdatedDate, int size, int sizeOfPersonalizations, int countOfPersonalizations)
			: base(path, lastUpdatedDate, size)
		{
			PersonalizationProviderHelper.CheckNegativeInteger(sizeOfPersonalizations, "sizeOfPersonalizations");
			PersonalizationProviderHelper.CheckNegativeInteger(countOfPersonalizations, "countOfPersonalizations");
			this._sizeOfPersonalizations = sizeOfPersonalizations;
			this._countOfPersonalizations = countOfPersonalizations;
		}

		/// <summary>Gets the total size of all per-user personalization information for a page.</summary>
		/// <returns>The total size, in bytes, of all personalization information for a page.</returns>
		// Token: 0x170014B9 RID: 5305
		// (get) Token: 0x06004657 RID: 18007 RVA: 0x000E78E4 File Offset: 0x000E5AE4
		public int SizeOfPersonalizations
		{
			get
			{
				return this._sizeOfPersonalizations;
			}
		}

		/// <summary>Gets the total number of users that have personalized a page.</summary>
		/// <returns>The total number of per-user personalization settings that have been applied to a page.</returns>
		// Token: 0x170014BA RID: 5306
		// (get) Token: 0x06004658 RID: 18008 RVA: 0x000E78EC File Offset: 0x000E5AEC
		public int CountOfPersonalizations
		{
			get
			{
				return this._countOfPersonalizations;
			}
		}

		// Token: 0x04002699 RID: 9881
		private int _sizeOfPersonalizations;

		// Token: 0x0400269A RID: 9882
		private int _countOfPersonalizations;
	}
}
