using System;

namespace Hangfire.Annotations
{
	/// <summary>
	/// This attribute is intended to mark publicly available API
	/// which should not be removed and so is treated as used
	/// </summary>
	// Token: 0x0200009E RID: 158
	[MeansImplicitUse]
	public sealed class PublicAPIAttribute : Attribute
	{
		// Token: 0x0600046C RID: 1132 RVA: 0x0000B398 File Offset: 0x00009598
		public PublicAPIAttribute()
			: this(string.Empty)
		{
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x0000B3A8 File Offset: 0x000095A8
		public PublicAPIAttribute([NotNull] string comment)
		{
			this.Comment = comment;
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x0000B3B8 File Offset: 0x000095B8
		// (set) Token: 0x0600046F RID: 1135 RVA: 0x0000B3C0 File Offset: 0x000095C0
		[NotNull]
		public string Comment { get; private set; }
	}
}
