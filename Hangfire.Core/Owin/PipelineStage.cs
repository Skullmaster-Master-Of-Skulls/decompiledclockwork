using System;

namespace Owin
{
	// Token: 0x02000148 RID: 328
	internal enum PipelineStage
	{
		// Token: 0x040002C1 RID: 705
		Authenticate,
		// Token: 0x040002C2 RID: 706
		PostAuthenticate,
		// Token: 0x040002C3 RID: 707
		Authorize,
		// Token: 0x040002C4 RID: 708
		PostAuthorize,
		// Token: 0x040002C5 RID: 709
		ResolveCache,
		// Token: 0x040002C6 RID: 710
		PostResolveCache,
		// Token: 0x040002C7 RID: 711
		MapHandler,
		// Token: 0x040002C8 RID: 712
		PostMapHandler,
		// Token: 0x040002C9 RID: 713
		AcquireState,
		// Token: 0x040002CA RID: 714
		PostAcquireState,
		// Token: 0x040002CB RID: 715
		PreHandlerExecute
	}
}
