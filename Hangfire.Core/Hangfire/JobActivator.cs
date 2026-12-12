using System;
using System.Collections.Generic;
using Hangfire.Annotations;

namespace Hangfire
{
	// Token: 0x02000038 RID: 56
	public class JobActivator
	{
		/// <summary>
		/// Gets or sets the current <see cref="T:Hangfire.JobActivator" /> instance 
		/// that will be used to activate jobs during performance.
		/// </summary>
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x00006944 File Offset: 0x00004B44
		// (set) Token: 0x060001C5 RID: 453 RVA: 0x0000694C File Offset: 0x00004B4C
		public static JobActivator Current
		{
			get
			{
				return JobActivator._current;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				JobActivator._current = value;
			}
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00006968 File Offset: 0x00004B68
		public virtual object ActivateJob(Type jobType)
		{
			return Activator.CreateInstance(jobType);
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00006970 File Offset: 0x00004B70
		[Obsolete("Please implement/use the BeginScope(JobActivatorContext) method instead. Will be removed in 2.0.0.")]
		public virtual JobActivatorScope BeginScope()
		{
			return new JobActivator.SimpleJobActivatorScope(this);
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00006978 File Offset: 0x00004B78
		public virtual JobActivatorScope BeginScope(JobActivatorContext context)
		{
			return this.BeginScope();
		}

		// Token: 0x04000079 RID: 121
		private static JobActivator _current = new JobActivator();

		// Token: 0x0200019A RID: 410
		private class SimpleJobActivatorScope : JobActivatorScope
		{
			// Token: 0x06000B6A RID: 2922 RVA: 0x000232B0 File Offset: 0x000214B0
			public SimpleJobActivatorScope([NotNull] JobActivator activator)
			{
				if (activator == null)
				{
					throw new ArgumentNullException("activator");
				}
				this._activator = activator;
			}

			// Token: 0x06000B6B RID: 2923 RVA: 0x000232DC File Offset: 0x000214DC
			public override object Resolve(Type type)
			{
				object obj = this._activator.ActivateJob(type);
				IDisposable disposable = obj as IDisposable;
				if (disposable != null)
				{
					this._disposables.Add(disposable);
				}
				return obj;
			}

			// Token: 0x06000B6C RID: 2924 RVA: 0x00023314 File Offset: 0x00021514
			public override void DisposeScope()
			{
				foreach (IDisposable disposable in this._disposables)
				{
					disposable.Dispose();
				}
			}

			// Token: 0x04000389 RID: 905
			private readonly JobActivator _activator;

			// Token: 0x0400038A RID: 906
			private readonly List<IDisposable> _disposables = new List<IDisposable>();
		}
	}
}
