using System;

namespace Hangfire.Annotations
{
	// Token: 0x020000A2 RID: 162
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
	public sealed class HtmlAttributeValueAttribute : Attribute
	{
		// Token: 0x06000476 RID: 1142 RVA: 0x0000B410 File Offset: 0x00009610
		public HtmlAttributeValueAttribute([NotNull] string name)
		{
			this.Name = name;
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000477 RID: 1143 RVA: 0x0000B420 File Offset: 0x00009620
		// (set) Token: 0x06000478 RID: 1144 RVA: 0x0000B428 File Offset: 0x00009628
		[NotNull]
		public string Name { get; private set; }
	}
}
