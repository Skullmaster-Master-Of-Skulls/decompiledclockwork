using System;
using NLog.Config;

namespace NLog.Targets
{
	/// <summary>
	/// Marks class as a logging target and assigns a name to it.
	/// </summary>
	/// <remarks>This attribute is not required when registering the target in the API.</remarks>
	// Token: 0x0200016E RID: 366
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class TargetAttribute : NameBaseAttribute
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.TargetAttribute" /> class.
		/// </summary>
		/// <param name="name">Name of the target.</param>
		// Token: 0x06000DD6 RID: 3542 RVA: 0x0002164C File Offset: 0x0001F84C
		public TargetAttribute(string name)
			: base(name)
		{
		}

		/// <summary>
		/// Gets or sets a value indicating whether to the target is a wrapper target (used to generate the target summary documentation page).
		/// </summary>
		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000DD7 RID: 3543 RVA: 0x00021655 File Offset: 0x0001F855
		// (set) Token: 0x06000DD8 RID: 3544 RVA: 0x0002165D File Offset: 0x0001F85D
		public bool IsWrapper { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to the target is a compound target (used to generate the target summary documentation page).
		/// </summary>
		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000DD9 RID: 3545 RVA: 0x00021666 File Offset: 0x0001F866
		// (set) Token: 0x06000DDA RID: 3546 RVA: 0x0002166E File Offset: 0x0001F86E
		public bool IsCompound { get; set; }
	}
}
