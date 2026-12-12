using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using Microsoft.Owin.Host.SystemWeb.IntegratedPipeline;
using Owin;

namespace Microsoft.Owin.Host.SystemWeb
{
	// Token: 0x0200002E RID: 46
	internal sealed class OwinHttpModule : IHttpModule
	{
		// Token: 0x06000205 RID: 517 RVA: 0x0000BAB4 File Offset: 0x00009CB4
		public void Init(HttpApplication context)
		{
			IntegratedPipelineBlueprint integratedPipelineBlueprint = LazyInitializer.EnsureInitialized<IntegratedPipelineBlueprint>(ref OwinHttpModule._blueprint, ref OwinHttpModule._blueprintInitialized, ref OwinHttpModule._blueprintLock, new Func<IntegratedPipelineBlueprint>(this.InitializeBlueprint));
			if (integratedPipelineBlueprint != null)
			{
				IntegratedPipelineContext integratedPipelineContext = new IntegratedPipelineContext(integratedPipelineBlueprint);
				integratedPipelineContext.Initialize(context);
			}
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0000BAF3 File Offset: 0x00009CF3
		public void Dispose()
		{
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0000BB28 File Offset: 0x00009D28
		private IntegratedPipelineBlueprint InitializeBlueprint()
		{
			IntegratedPipelineBlueprintStage firstStage = null;
			Action<IAppBuilder> startup = OwinBuilder.GetAppStartup();
			OwinAppContext owinAppContext = OwinBuilder.Build(delegate(IAppBuilder builder)
			{
				OwinHttpModule.EnableIntegratedPipeline(builder, delegate(IntegratedPipelineBlueprintStage stage)
				{
					firstStage = stage;
				});
				startup(builder);
			});
			string text = Utils.NormalizePath(HttpRuntime.AppDomainAppVirtualPath);
			return new IntegratedPipelineBlueprint(owinAppContext, firstStage, text);
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0000BC80 File Offset: 0x00009E80
		private static void EnableIntegratedPipeline(IAppBuilder app, Action<IntegratedPipelineBlueprintStage> onStageCreated)
		{
			IntegratedPipelineBlueprintStage stage = new IntegratedPipelineBlueprintStage
			{
				Name = "PreHandlerExecute"
			};
			onStageCreated(stage);
			Action<IAppBuilder, string> action = delegate(IAppBuilder builder, string name)
			{
				Func<Func<IDictionary<string, object>, Task>, Func<IDictionary<string, object>, Task>> func = delegate(Func<IDictionary<string, object>, Task> next)
				{
					if (string.Equals(name, stage.Name, StringComparison.OrdinalIgnoreCase))
					{
						return next;
					}
					if (!IntegratedPipelineContext.VerifyStageOrder(name, stage.Name))
					{
						return next;
					}
					stage.EntryPoint = next;
					stage = new IntegratedPipelineBlueprintStage
					{
						Name = name,
						NextStage = stage
					};
					onStageCreated(stage);
					return new Func<IDictionary<string, object>, Task>(IntegratedPipelineContext.ExitPointInvoked);
				};
				app.Use(func, new object[0]);
			};
			app.Properties["integratedpipeline.StageMarker"] = action;
			app.Properties["builder.DefaultApp"] = new Func<IDictionary<string, object>, Task>(IntegratedPipelineContext.DefaultAppInvoked);
		}

		// Token: 0x040000D2 RID: 210
		private static IntegratedPipelineBlueprint _blueprint;

		// Token: 0x040000D3 RID: 211
		private static bool _blueprintInitialized;

		// Token: 0x040000D4 RID: 212
		private static object _blueprintLock = new object();
	}
}
