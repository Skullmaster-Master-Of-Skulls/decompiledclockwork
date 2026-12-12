using System;
using Owin;

namespace Microsoft.Owin.Extensions
{
	// Token: 0x02000163 RID: 355
	internal static class IntegratedPipelineExtensions
	{
		// Token: 0x060009D6 RID: 2518 RVA: 0x0002033C File Offset: 0x0001E53C
		public static IAppBuilder UseStageMarker(this IAppBuilder app, string stageName)
		{
			if (app == null)
			{
				throw new ArgumentNullException("app");
			}
			object obj;
			if (app.Properties.TryGetValue("integratedpipeline.StageMarker", out obj))
			{
				Action<IAppBuilder, string> action = (Action<IAppBuilder, string>)obj;
				action(app, stageName);
			}
			return app;
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x00020388 File Offset: 0x0001E588
		public static IAppBuilder UseStageMarker(this IAppBuilder app, PipelineStage stage)
		{
			return app.UseStageMarker(stage.ToString());
		}

		// Token: 0x04000318 RID: 792
		private const string IntegratedPipelineStageMarker = "integratedpipeline.StageMarker";
	}
}
