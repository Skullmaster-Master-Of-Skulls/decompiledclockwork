using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents the policy tag of an item or folder.
	/// </summary>
	// Token: 0x02000087 RID: 135
	public sealed class PolicyTag : RetentionTagBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.PolicyTag" /> class.
		/// </summary>
		// Token: 0x0600060E RID: 1550 RVA: 0x00014C28 File Offset: 0x00013C28
		public PolicyTag()
			: base("PolicyTag")
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.PolicyTag" /> class.
		/// </summary>
		/// <param name="isExplicit">Is explicit.</param>
		/// <param name="retentionId">Retention id.</param>
		// Token: 0x0600060F RID: 1551 RVA: 0x00014C35 File Offset: 0x00013C35
		public PolicyTag(bool isExplicit, Guid retentionId)
			: this()
		{
			base.IsExplicit = isExplicit;
			base.RetentionId = retentionId;
		}
	}
}
