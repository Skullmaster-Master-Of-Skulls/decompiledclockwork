using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using Hangfire.Annotations;

namespace Hangfire.Server
{
	// Token: 0x02000071 RID: 113
	internal class CoreBackgroundJobPerformer : IBackgroundJobPerformer
	{
		// Token: 0x060003AE RID: 942 RVA: 0x00008EB8 File Offset: 0x000070B8
		public CoreBackgroundJobPerformer([NotNull] JobActivator activator)
		{
			if (activator == null)
			{
				throw new ArgumentNullException("activator");
			}
			this._activator = activator;
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00008ED8 File Offset: 0x000070D8
		public object Perform(PerformContext context)
		{
			object obj2;
			using (JobActivatorScope jobActivatorScope = this._activator.BeginScope(new JobActivatorContext(context.Connection, context.BackgroundJob, context.CancellationToken)))
			{
				object obj = null;
				if (context.BackgroundJob.Job == null)
				{
					throw new InvalidOperationException("Can't perform a background job with a null job.");
				}
				if (!context.BackgroundJob.Job.Method.IsStatic)
				{
					obj = jobActivatorScope.Resolve(context.BackgroundJob.Job.Type);
					if (obj == null)
					{
						throw new InvalidOperationException(string.Format("JobActivator returned NULL instance of the '{0}' type.", context.BackgroundJob.Job.Type));
					}
				}
				object[] array = CoreBackgroundJobPerformer.SubstituteArguments(context);
				obj2 = CoreBackgroundJobPerformer.InvokeMethod(context, obj, array);
			}
			return obj2;
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00008FB0 File Offset: 0x000071B0
		internal static void HandleJobPerformanceException(Exception exception, CancellationToken shutdownToken)
		{
			if (exception is JobAbortedException)
			{
				ExceptionDispatchInfo.Capture(exception).Throw();
			}
			if (exception is OperationCanceledException && shutdownToken.IsCancellationRequested)
			{
				ExceptionDispatchInfo.Capture(exception).Throw();
				throw exception;
			}
			throw new JobPerformanceException("An exception occurred during performance of the job.", exception);
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00009008 File Offset: 0x00007208
		private static object InvokeMethod(PerformContext context, object instance, object[] arguments)
		{
			object obj2;
			try
			{
				MethodInfo method = context.BackgroundJob.Job.Method;
				object obj = method.Invoke(instance, arguments);
				Task task = obj as Task;
				if (task != null)
				{
					task.Wait();
					if (method.ReturnType.GetTypeInfo().IsGenericType)
					{
						obj = method.ReturnType.GetRuntimeProperty("Result").GetValue(task);
					}
					else
					{
						obj = null;
					}
				}
				obj2 = obj;
			}
			catch (ArgumentException ex)
			{
				CoreBackgroundJobPerformer.HandleJobPerformanceException(ex, context.CancellationToken.ShutdownToken);
				throw;
			}
			catch (AggregateException ex2)
			{
				CoreBackgroundJobPerformer.HandleJobPerformanceException(ex2.InnerException, context.CancellationToken.ShutdownToken);
				throw;
			}
			catch (TargetInvocationException ex3)
			{
				CoreBackgroundJobPerformer.HandleJobPerformanceException(ex3.InnerException, context.CancellationToken.ShutdownToken);
				throw;
			}
			return obj2;
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x000090E8 File Offset: 0x000072E8
		private static object[] SubstituteArguments(PerformContext context)
		{
			if (context.BackgroundJob.Job == null)
			{
				return null;
			}
			ParameterInfo[] parameters = context.BackgroundJob.Job.Method.GetParameters();
			List<object> list = new List<object>(context.BackgroundJob.Job.Args.Count);
			for (int i = 0; i < parameters.Length; i++)
			{
				ParameterInfo parameterInfo = parameters[i];
				object obj = context.BackgroundJob.Job.Args[i];
				object obj2 = (CoreBackgroundJobPerformer.Substitutions.ContainsKey(parameterInfo.ParameterType) ? CoreBackgroundJobPerformer.Substitutions[parameterInfo.ParameterType](context) : obj);
				list.Add(obj2);
			}
			return list.ToArray();
		}

		// Token: 0x04000115 RID: 277
		internal static readonly Dictionary<Type, Func<PerformContext, object>> Substitutions = new Dictionary<Type, Func<PerformContext, object>>
		{
			{
				typeof(IJobCancellationToken),
				(PerformContext x) => x.CancellationToken
			},
			{
				typeof(CancellationToken),
				(PerformContext x) => x.CancellationToken.ShutdownToken
			},
			{
				typeof(PerformContext),
				(PerformContext x) => x
			}
		};

		// Token: 0x04000116 RID: 278
		private readonly JobActivator _activator;
	}
}
