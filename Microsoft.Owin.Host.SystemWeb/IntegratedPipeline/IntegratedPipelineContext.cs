using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using Microsoft.Owin.Host.SystemWeb.CallEnvironment;
using Microsoft.Owin.Host.SystemWeb.Infrastructure;

namespace Microsoft.Owin.Host.SystemWeb.IntegratedPipeline
{
	// Token: 0x0200001E RID: 30
	internal class IntegratedPipelineContext
	{
		// Token: 0x060000BF RID: 191 RVA: 0x00004C0D File Offset: 0x00002E0D
		public IntegratedPipelineContext(IntegratedPipelineBlueprint blueprint)
		{
			this._blueprint = blueprint;
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00004C1C File Offset: 0x00002E1C
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x00004C29 File Offset: 0x00002E29
		public bool PreventNextStage
		{
			get
			{
				return this._state.PreventNextStage;
			}
			set
			{
				this._state.PreventNextStage = value;
			}
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00004C38 File Offset: 0x00002E38
		public void Initialize(HttpApplication application)
		{
			IntegratedPipelineBlueprintStage integratedPipelineBlueprintStage = this._blueprint.FirstStage;
			while (integratedPipelineBlueprintStage != null)
			{
				IntegratedPipelineContextStage integratedPipelineContextStage = new IntegratedPipelineContextStage(this, integratedPipelineBlueprintStage);
				string name;
				if ((name = integratedPipelineBlueprintStage.Name) != null)
				{
					if (<PrivateImplementationDetails>{D9E6B6F2-55BF-4301-A4E5-4F7B988A8BE6}.$$method0x60000b7-1 == null)
					{
						<PrivateImplementationDetails>{D9E6B6F2-55BF-4301-A4E5-4F7B988A8BE6}.$$method0x60000b7-1 = new Dictionary<string, int>(11)
						{
							{ "Authenticate", 0 },
							{ "PostAuthenticate", 1 },
							{ "Authorize", 2 },
							{ "PostAuthorize", 3 },
							{ "ResolveCache", 4 },
							{ "PostResolveCache", 5 },
							{ "MapHandler", 6 },
							{ "PostMapHandler", 7 },
							{ "AcquireState", 8 },
							{ "PostAcquireState", 9 },
							{ "PreHandlerExecute", 10 }
						};
					}
					int num;
					if (<PrivateImplementationDetails>{D9E6B6F2-55BF-4301-A4E5-4F7B988A8BE6}.$$method0x60000b7-1.TryGetValue(name, out num))
					{
						switch (num)
						{
						case 0:
							application.AddOnAuthenticateRequestAsync(new BeginEventHandler(integratedPipelineContextStage.BeginEvent), new EndEventHandler(integratedPipelineContextStage.EndEvent));
							break;
						case 1:
							application.AddOnPostAuthenticateRequestAsync(new BeginEventHandler(integratedPipelineContextStage.BeginEvent), new EndEventHandler(integratedPipelineContextStage.EndEvent));
							break;
						case 2:
							application.AddOnAuthorizeRequestAsync(new BeginEventHandler(integratedPipelineContextStage.BeginEvent), new EndEventHandler(integratedPipelineContextStage.EndEvent));
							break;
						case 3:
							application.AddOnPostAuthorizeRequestAsync(new BeginEventHandler(integratedPipelineContextStage.BeginEvent), new EndEventHandler(integratedPipelineContextStage.EndEvent));
							break;
						case 4:
							application.AddOnResolveRequestCacheAsync(new BeginEventHandler(integratedPipelineContextStage.BeginEvent), new EndEventHandler(integratedPipelineContextStage.EndEvent));
							break;
						case 5:
							application.AddOnPostResolveRequestCacheAsync(new BeginEventHandler(integratedPipelineContextStage.BeginEvent), new EndEventHandler(integratedPipelineContextStage.EndEvent));
							break;
						case 6:
							application.AddOnMapRequestHandlerAsync(new BeginEventHandler(integratedPipelineContextStage.BeginEvent), new EndEventHandler(integratedPipelineContextStage.EndEvent));
							break;
						case 7:
							application.AddOnPostMapRequestHandlerAsync(new BeginEventHandler(integratedPipelineContextStage.BeginEvent), new EndEventHandler(integratedPipelineContextStage.EndEvent));
							break;
						case 8:
							application.AddOnAcquireRequestStateAsync(new BeginEventHandler(integratedPipelineContextStage.BeginEvent), new EndEventHandler(integratedPipelineContextStage.EndEvent));
							break;
						case 9:
							application.AddOnPostAcquireRequestStateAsync(new BeginEventHandler(integratedPipelineContextStage.BeginEvent), new EndEventHandler(integratedPipelineContextStage.EndEvent));
							break;
						case 10:
							application.AddOnPreRequestHandlerExecuteAsync(new BeginEventHandler(integratedPipelineContextStage.BeginEvent), new EndEventHandler(integratedPipelineContextStage.EndEvent));
							break;
						default:
							goto IL_0289;
						}
						integratedPipelineBlueprintStage = integratedPipelineBlueprintStage.NextStage;
						continue;
					}
				}
				IL_0289:
				throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, Resources.Exception_UnsupportedPipelineStage, new object[] { integratedPipelineBlueprintStage.Name }));
			}
			application.AddOnEndRequestAsync(new BeginEventHandler(this.BeginFinalWork), new EndEventHandler(this.EndFinalWork));
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00004F22 File Offset: 0x00003122
		private void Reset()
		{
			this.PushExecutingStage(null);
			this._state = default(IntegratedPipelineContext.State);
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00004F38 File Offset: 0x00003138
		public static Task DefaultAppInvoked(IDictionary<string, object> env)
		{
			object obj;
			if (env.TryGetValue("integratedpipeline.Context", out obj))
			{
				IntegratedPipelineContext integratedPipelineContext = (IntegratedPipelineContext)obj;
				return integratedPipelineContext._state.ExecutingStage.DefaultAppInvoked(env);
			}
			throw new InvalidOperationException();
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00004F74 File Offset: 0x00003174
		public static Task ExitPointInvoked(IDictionary<string, object> env)
		{
			object obj;
			if (env.TryGetValue("integratedpipeline.Context", out obj))
			{
				IntegratedPipelineContext integratedPipelineContext = (IntegratedPipelineContext)obj;
				return integratedPipelineContext._state.ExecutingStage.ExitPointInvoked(env);
			}
			throw new InvalidOperationException();
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00004FB0 File Offset: 0x000031B0
		private IAsyncResult BeginFinalWork(object sender, EventArgs e, AsyncCallback cb, object extradata)
		{
			StageAsyncResult stageAsyncResult = new StageAsyncResult(cb, extradata, delegate
			{
			});
			TaskCompletionSource<object> taskCompletionSource = this.TakeLastCompletionSource();
			if (taskCompletionSource != null)
			{
				taskCompletionSource.TrySetResult(null);
			}
			if (this._state.OriginalTask != null)
			{
				this.DoFinalWork(stageAsyncResult);
			}
			else
			{
				stageAsyncResult.TryComplete();
			}
			stageAsyncResult.InitialThreadReturning();
			return stageAsyncResult;
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00005174 File Offset: 0x00003374
		private async Task DoFinalWork(StageAsyncResult result)
		{
			try
			{
				await this._state.OriginalTask;
				this._state.CallContext.OnEnd();
				CallContextAsyncResult.End(this._state.CallContext.AsyncResult);
				result.TryComplete();
			}
			catch (Exception ex)
			{
				this._state.CallContext.AbortIfHeaderSent();
				result.Fail(ErrorState.Capture(ex));
			}
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x000051C2 File Offset: 0x000033C2
		private void EndFinalWork(IAsyncResult ar)
		{
			this.Reset();
			StageAsyncResult.End(ar);
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x000051D0 File Offset: 0x000033D0
		public Func<IDictionary<string, object>, Task> PrepareInitialContext(HttpApplication application)
		{
			IDictionary<string, object> initialEnvironment = this.GetInitialEnvironment(application);
			TaskCompletionSource<object> taskCompletionSource = new TaskCompletionSource<object>();
			this._state.OriginalTask = taskCompletionSource.Task;
			this.PushLastObjects(initialEnvironment, taskCompletionSource);
			return this._blueprint.AppContext.AppFunc;
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00005214 File Offset: 0x00003414
		public IDictionary<string, object> GetInitialEnvironment(HttpApplication application)
		{
			if (this._state.CallContext != null)
			{
				return this._state.CallContext.Environment;
			}
			string text = application.Request.Path.Substring(0, this._blueprint.PathBase.Length);
			string text2 = application.Request.AppRelativeCurrentExecutionFilePath.Substring(1) + application.Request.PathInfo;
			this._state.CallContext = this._blueprint.AppContext.CreateCallContext(application.Request.RequestContext, text, text2, null, null);
			this._state.CallContext.CreateEnvironment();
			AspNetDictionary environment = this._state.CallContext.Environment;
			environment.IntegratedPipelineContext = this;
			return environment;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x000052D8 File Offset: 0x000034D8
		public void PushExecutingStage(IntegratedPipelineContextStage stage)
		{
			IntegratedPipelineContextStage integratedPipelineContextStage = Interlocked.Exchange<IntegratedPipelineContextStage>(ref this._state.ExecutingStage, stage);
			if (integratedPipelineContextStage != null)
			{
				integratedPipelineContextStage.Reset();
			}
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00005300 File Offset: 0x00003500
		public void PushLastObjects(IDictionary<string, object> environment, TaskCompletionSource<object> completionSource)
		{
			IDictionary<string, object> dictionary = Interlocked.CompareExchange<IDictionary<string, object>>(ref this._state.LastEnvironment, environment, null);
			TaskCompletionSource<object> taskCompletionSource = Interlocked.CompareExchange<TaskCompletionSource<object>>(ref this._state.LastCompletionSource, completionSource, null);
			if (dictionary != null || taskCompletionSource != null)
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x060000CD RID: 205 RVA: 0x0000533F File Offset: 0x0000353F
		public IDictionary<string, object> TakeLastEnvironment()
		{
			return Interlocked.Exchange<IDictionary<string, object>>(ref this._state.LastEnvironment, null);
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00005352 File Offset: 0x00003552
		public TaskCompletionSource<object> TakeLastCompletionSource()
		{
			return Interlocked.Exchange<TaskCompletionSource<object>>(ref this._state.LastCompletionSource, null);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00005368 File Offset: 0x00003568
		internal static bool VerifyStageOrder(string stage1, string stage2)
		{
			int num = IntegratedPipelineContext.StageNames.IndexOf(stage1);
			int num2 = IntegratedPipelineContext.StageNames.IndexOf(stage2);
			return num != -1 && num2 != -1 && num < num2;
		}

		// Token: 0x04000057 RID: 87
		private static readonly IList<string> StageNames = new string[]
		{
			"Authenticate", "PostAuthenticate", "Authorize", "PostAuthorize", "ResolveCache", "PostResolveCache", "MapHandler", "PostMapHandler", "AcquireState", "PostAcquireState",
			"PreHandlerExecute"
		};

		// Token: 0x04000058 RID: 88
		private readonly IntegratedPipelineBlueprint _blueprint;

		// Token: 0x04000059 RID: 89
		private IntegratedPipelineContext.State _state;

		// Token: 0x0200001F RID: 31
		private struct State
		{
			// Token: 0x0400005B RID: 91
			public IDictionary<string, object> LastEnvironment;

			// Token: 0x0400005C RID: 92
			public TaskCompletionSource<object> LastCompletionSource;

			// Token: 0x0400005D RID: 93
			public Task OriginalTask;

			// Token: 0x0400005E RID: 94
			public OwinCallContext CallContext;

			// Token: 0x0400005F RID: 95
			public bool PreventNextStage;

			// Token: 0x04000060 RID: 96
			public IntegratedPipelineContextStage ExecutingStage;
		}
	}
}
