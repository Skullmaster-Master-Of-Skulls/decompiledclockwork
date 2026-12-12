using System;

namespace Newtonsoft.Json.Linq
{
	/// <summary>
	/// Specifies the settings used when merging JSON.
	/// </summary>
	// Token: 0x020000B8 RID: 184
	public class JsonMergeSettings
	{
		/// <summary>
		/// Gets or sets the method used when merging JSON arrays.
		/// </summary>
		/// <value>The method used when merging JSON arrays.</value>
		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000A6C RID: 2668 RVA: 0x0002A036 File Offset: 0x00028236
		// (set) Token: 0x06000A6D RID: 2669 RVA: 0x0002A03E File Offset: 0x0002823E
		public MergeArrayHandling MergeArrayHandling
		{
			get
			{
				return this._mergeArrayHandling;
			}
			set
			{
				if (value < MergeArrayHandling.Concat || value > MergeArrayHandling.Merge)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._mergeArrayHandling = value;
			}
		}

		/// <summary>
		/// Gets or sets how null value properties are merged.
		/// </summary>
		/// <value>How null value properties are merged.</value>
		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000A6E RID: 2670 RVA: 0x0002A05A File Offset: 0x0002825A
		// (set) Token: 0x06000A6F RID: 2671 RVA: 0x0002A062 File Offset: 0x00028262
		public MergeNullValueHandling MergeNullValueHandling
		{
			get
			{
				return this._mergeNullValueHandling;
			}
			set
			{
				if (value < MergeNullValueHandling.Ignore || value > MergeNullValueHandling.Merge)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._mergeNullValueHandling = value;
			}
		}

		// Token: 0x0400035F RID: 863
		private MergeArrayHandling _mergeArrayHandling;

		// Token: 0x04000360 RID: 864
		private MergeNullValueHandling _mergeNullValueHandling;
	}
}
