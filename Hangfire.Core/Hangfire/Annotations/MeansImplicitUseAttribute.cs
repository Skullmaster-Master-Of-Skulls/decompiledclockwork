using System;

namespace Hangfire.Annotations
{
	/// <summary>
	/// Should be used on attributes and causes ReSharper
	/// to not mark symbols marked with such attributes as unused
	/// (as well as by other usage inspections)
	/// </summary>
	// Token: 0x0200009B RID: 155
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class MeansImplicitUseAttribute : Attribute
	{
		// Token: 0x06000464 RID: 1124 RVA: 0x0000B334 File Offset: 0x00009534
		public MeansImplicitUseAttribute()
			: this(ImplicitUseKindFlags.Default, ImplicitUseTargetFlags.Default)
		{
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x0000B340 File Offset: 0x00009540
		public MeansImplicitUseAttribute(ImplicitUseKindFlags useKindFlags)
			: this(useKindFlags, ImplicitUseTargetFlags.Default)
		{
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x0000B34C File Offset: 0x0000954C
		public MeansImplicitUseAttribute(ImplicitUseTargetFlags targetFlags)
			: this(ImplicitUseKindFlags.Default, targetFlags)
		{
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x0000B358 File Offset: 0x00009558
		public MeansImplicitUseAttribute(ImplicitUseKindFlags useKindFlags, ImplicitUseTargetFlags targetFlags)
		{
			this.UseKindFlags = useKindFlags;
			this.TargetFlags = targetFlags;
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000468 RID: 1128 RVA: 0x0000B370 File Offset: 0x00009570
		// (set) Token: 0x06000469 RID: 1129 RVA: 0x0000B378 File Offset: 0x00009578
		[UsedImplicitly]
		public ImplicitUseKindFlags UseKindFlags { get; private set; }

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x0600046A RID: 1130 RVA: 0x0000B384 File Offset: 0x00009584
		// (set) Token: 0x0600046B RID: 1131 RVA: 0x0000B38C File Offset: 0x0000958C
		[UsedImplicitly]
		public ImplicitUseTargetFlags TargetFlags { get; private set; }
	}
}
