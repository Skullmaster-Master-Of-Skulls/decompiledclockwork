using System;
using System.Collections.Generic;
using System.Linq;

namespace System.Web.Routing
{
	// Token: 0x0200013E RID: 318
	internal sealed class ContentPathSegment : PathSegment
	{
		// Token: 0x060012F6 RID: 4854 RVA: 0x00036803 File Offset: 0x00034A03
		public ContentPathSegment(IList<PathSubsegment> subsegments)
		{
			this.Subsegments = subsegments;
		}

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x060012F7 RID: 4855 RVA: 0x00036812 File Offset: 0x00034A12
		public bool IsCatchAll
		{
			get
			{
				return this.Subsegments.Any<PathSubsegment>((PathSubsegment seg) => seg is ParameterSubsegment && ((ParameterSubsegment)seg).IsCatchAll);
			}
		}

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x060012F8 RID: 4856 RVA: 0x0003683E File Offset: 0x00034A3E
		// (set) Token: 0x060012F9 RID: 4857 RVA: 0x00036846 File Offset: 0x00034A46
		public IList<PathSubsegment> Subsegments { get; private set; }
	}
}
