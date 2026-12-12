using System;

namespace Hangfire.Annotations
{
	/// <summary>
	/// Indicates that the marked symbol is used implicitly
	/// (e.g. via reflection, in external library), so this symbol
	/// will not be marked as unused (as well as by other usage inspections)
	/// </summary>
	// Token: 0x0200009A RID: 154
	[AttributeUsage(AttributeTargets.All)]
	public sealed class UsedImplicitlyAttribute : Attribute
	{
		// Token: 0x0600045C RID: 1116 RVA: 0x0000B2D0 File Offset: 0x000094D0
		public UsedImplicitlyAttribute()
			: this(ImplicitUseKindFlags.Default, ImplicitUseTargetFlags.Default)
		{
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x0000B2DC File Offset: 0x000094DC
		public UsedImplicitlyAttribute(ImplicitUseKindFlags useKindFlags)
			: this(useKindFlags, ImplicitUseTargetFlags.Default)
		{
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x0000B2E8 File Offset: 0x000094E8
		public UsedImplicitlyAttribute(ImplicitUseTargetFlags targetFlags)
			: this(ImplicitUseKindFlags.Default, targetFlags)
		{
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x0000B2F4 File Offset: 0x000094F4
		public UsedImplicitlyAttribute(ImplicitUseKindFlags useKindFlags, ImplicitUseTargetFlags targetFlags)
		{
			this.UseKindFlags = useKindFlags;
			this.TargetFlags = targetFlags;
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x0000B30C File Offset: 0x0000950C
		// (set) Token: 0x06000461 RID: 1121 RVA: 0x0000B314 File Offset: 0x00009514
		public ImplicitUseKindFlags UseKindFlags { get; private set; }

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x0000B320 File Offset: 0x00009520
		// (set) Token: 0x06000463 RID: 1123 RVA: 0x0000B328 File Offset: 0x00009528
		public ImplicitUseTargetFlags TargetFlags { get; private set; }
	}
}
