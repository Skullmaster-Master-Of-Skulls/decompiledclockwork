using System;

namespace Hangfire.Annotations
{
	// Token: 0x020000A1 RID: 161
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
	public sealed class HtmlElementAttributesAttribute : Attribute
	{
		// Token: 0x06000472 RID: 1138 RVA: 0x0000B3DC File Offset: 0x000095DC
		public HtmlElementAttributesAttribute()
			: this(string.Empty)
		{
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x0000B3EC File Offset: 0x000095EC
		public HtmlElementAttributesAttribute([NotNull] string name)
		{
			this.Name = name;
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x0000B3FC File Offset: 0x000095FC
		// (set) Token: 0x06000475 RID: 1141 RVA: 0x0000B404 File Offset: 0x00009604
		[NotNull]
		public string Name { get; private set; }
	}
}
