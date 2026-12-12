using System;

namespace System.Web.Compilation
{
	/// <summary>Contains the fields from a parsed resource expression.</summary>
	// Token: 0x02000858 RID: 2136
	public sealed class ResourceExpressionFields
	{
		// Token: 0x06006537 RID: 25911 RVA: 0x0016447C File Offset: 0x0016267C
		internal ResourceExpressionFields(string classKey, string resourceKey)
		{
			this._classKey = classKey;
			this._resourceKey = resourceKey;
		}

		/// <summary>Gets the class key for a parsed resource expression.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the class key, or <see cref="F:System.String.Empty" /> if the class key has not been set.</returns>
		// Token: 0x17001C70 RID: 7280
		// (get) Token: 0x06006538 RID: 25912 RVA: 0x00164492 File Offset: 0x00162692
		public string ClassKey
		{
			get
			{
				if (this._classKey == null)
				{
					return string.Empty;
				}
				return this._classKey;
			}
		}

		/// <summary>Gets the resource key for a parsed resource expression.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the resource key, or <see cref="F:System.String.Empty" /> if the resource key has not been set.</returns>
		// Token: 0x17001C71 RID: 7281
		// (get) Token: 0x06006539 RID: 25913 RVA: 0x001644A8 File Offset: 0x001626A8
		public string ResourceKey
		{
			get
			{
				if (this._resourceKey == null)
				{
					return string.Empty;
				}
				return this._resourceKey;
			}
		}

		// Token: 0x0400342E RID: 13358
		private string _classKey;

		// Token: 0x0400342F RID: 13359
		private string _resourceKey;
	}
}
