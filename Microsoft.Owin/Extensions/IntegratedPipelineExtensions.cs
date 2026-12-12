using System;
using Owin;

namespace Microsoft.Owin.Extensions
{
	/// <summary>
	/// Extension methods used to indicate at which stage in the integrated pipeline prior middleware should run.
	/// </summary>
	// Token: 0x02000037 RID: 55
	public static class IntegratedPipelineExtensions
	{
		/// <summary>
		/// Call after other middleware to specify when they should run in the integrated pipeline.
		/// </summary>
		/// <param name="app">The IAppBuilder.</param>
		/// <param name="stageName">The name of the integrated pipeline in which to run.</param>
		/// <returns>The original IAppBuilder for chaining.</returns>
		// Token: 0x06000191 RID: 401 RVA: 0x00006430 File Offset: 0x00004630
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

		/// <summary>
		/// Call after other middleware to specify when they should run in the integrated pipeline.
		/// </summary>
		/// <param name="app">The IAppBuilder.</param>
		/// <param name="stage">The stage of the integrated pipeline in which to run.</param>
		/// <returns>The original IAppBuilder for chaining.</returns>
		// Token: 0x06000192 RID: 402 RVA: 0x0000646F File Offset: 0x0000466F
		public static IAppBuilder UseStageMarker(this IAppBuilder app, PipelineStage stage)
		{
			return app.UseStageMarker(stage.ToString());
		}

		// Token: 0x040000AD RID: 173
		private const string IntegratedPipelineStageMarker = "integratedpipeline.StageMarker";
	}
}
