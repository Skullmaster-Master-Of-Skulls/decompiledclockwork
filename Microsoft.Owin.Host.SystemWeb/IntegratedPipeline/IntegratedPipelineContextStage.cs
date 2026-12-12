using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace Microsoft.Owin.Host.SystemWeb.IntegratedPipeline
{
	// Token: 0x02000020 RID: 32
	internal class IntegratedPipelineContextStage
	{
		// Token: 0x060000D2 RID: 210 RVA: 0x00005411 File Offset: 0x00003611
		public IntegratedPipelineContextStage(IntegratedPipelineContext context, IntegratedPipelineBlueprintStage stage)
		{
			this._context = context;
			this._stage = stage;
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00005427 File Offset: 0x00003627
		public void Reset()
		{
			this._result = null;
			this._responseShouldEnd = false;
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00005470 File Offset: 0x00003670
		public IAsyncResult BeginEvent(object sender, EventArgs e, AsyncCallback cb, object extradata)
		{
			if (this._result != null)
			{
				throw new InvalidOperationException();
			}
			if (this._context.PreventNextStage)
			{
				StageAsyncResult stageAsyncResult = new StageAsyncResult(cb, extradata, delegate
				{
				});
				stageAsyncResult.TryComplete();
				stageAsyncResult.InitialThreadReturning();
				return stageAsyncResult;
			}
			this._context.PreventNextStage = true;
			this._responseShouldEnd = true;
			this._context.PushExecutingStage(this);
			Func<IDictionary<string, object>, Task> func = this._stage.EntryPoint ?? this._context.PrepareInitialContext((HttpApplication)sender);
			IDictionary<string, object> dictionary = this._context.TakeLastEnvironment();
			TaskCompletionSource<object> taskCompletionSource = this._context.TakeLastCompletionSource();
			StageAsyncResult stageAsyncResult2 = new StageAsyncResult(cb, extradata, delegate
			{
				HttpApplication httpApplication = (HttpApplication)sender;
				if (this._responseShouldEnd)
				{
					httpApplication.CompleteRequest();
				}
			});
			this._result = stageAsyncResult2;
			dictionary["integratedpipeline.CurrentStage"] = this._stage.Name;
			this.RunApp(func, dictionary, taskCompletionSource, stageAsyncResult2);
			stageAsyncResult2.InitialThreadReturning();
			return stageAsyncResult2;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x000056B4 File Offset: 0x000038B4
		private async Task RunApp(Func<IDictionary<string, object>, Task> entryPoint, IDictionary<string, object> environment, TaskCompletionSource<object> tcs, StageAsyncResult result)
		{
			try
			{
				await entryPoint(environment);
				tcs.TrySetResult(null);
				result.TryComplete();
			}
			catch (Exception ex)
			{
				tcs.TrySetException(ex);
				result.TryComplete();
			}
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x0000571B File Offset: 0x0000391B
		public void EndEvent(IAsyncResult ar)
		{
			StageAsyncResult.End(ar);
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00005723 File Offset: 0x00003923
		public Task DefaultAppInvoked(IDictionary<string, object> env)
		{
			return this.Epilog(env);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x0000572C File Offset: 0x0000392C
		public Task ExitPointInvoked(IDictionary<string, object> env)
		{
			this._context.PreventNextStage = false;
			return this.Epilog(env);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00005744 File Offset: 0x00003944
		private Task Epilog(IDictionary<string, object> env)
		{
			TaskCompletionSource<object> taskCompletionSource = new TaskCompletionSource<object>();
			this._responseShouldEnd = false;
			this._context.PushLastObjects(env, taskCompletionSource);
			StageAsyncResult stageAsyncResult = Interlocked.Exchange<StageAsyncResult>(ref this._result, null);
			if (stageAsyncResult != null)
			{
				stageAsyncResult.TryComplete();
			}
			return taskCompletionSource.Task;
		}

		// Token: 0x04000061 RID: 97
		private readonly IntegratedPipelineContext _context;

		// Token: 0x04000062 RID: 98
		private readonly IntegratedPipelineBlueprintStage _stage;

		// Token: 0x04000063 RID: 99
		private StageAsyncResult _result;

		// Token: 0x04000064 RID: 100
		private bool _responseShouldEnd;
	}
}
