using System;
using System.Collections.Generic;
using NLog.Common;
using NLog.Config;
using NLog.Internal;

namespace NLog.Targets
{
	/// <summary>
	/// The base class for all targets which call methods (local or remote). 
	/// Manages parameters and type coercion.
	/// </summary>
	// Token: 0x02000165 RID: 357
	public abstract class MethodCallTargetBase : Target
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.MethodCallTargetBase" /> class.
		/// </summary>
		// Token: 0x06000D9E RID: 3486 RVA: 0x00020DAD File Offset: 0x0001EFAD
		protected MethodCallTargetBase()
		{
			this.Parameters = new List<MethodCallParameter>();
		}

		/// <summary>
		/// Gets the array of parameters to be passed.
		/// </summary>
		/// <docgen category="Parameter Options" order="10" />
		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000D9F RID: 3487 RVA: 0x00020DC0 File Offset: 0x0001EFC0
		// (set) Token: 0x06000DA0 RID: 3488 RVA: 0x00020DC8 File Offset: 0x0001EFC8
		[ArrayParameter(typeof(MethodCallParameter), "parameter")]
		public IList<MethodCallParameter> Parameters { get; private set; }

		/// <summary>
		/// Prepares an array of parameters to be passed based on the logging event and calls DoInvoke().
		/// </summary>
		/// <param name="logEvent">
		/// The logging event.
		/// </param>
		// Token: 0x06000DA1 RID: 3489 RVA: 0x00020DD4 File Offset: 0x0001EFD4
		protected override void Write(AsyncLogEventInfo logEvent)
		{
			object[] array = new object[this.Parameters.Count];
			int num = 0;
			foreach (MethodCallParameter methodCallParameter in this.Parameters)
			{
				array[num++] = methodCallParameter.GetValue(logEvent.LogEvent);
			}
			this.DoInvoke(array, logEvent.Continuation);
		}

		/// <summary>
		/// Calls the target method. Must be implemented in concrete classes.
		/// </summary>
		/// <param name="parameters">Method call parameters.</param>
		/// <param name="continuation">The continuation.</param>
		// Token: 0x06000DA2 RID: 3490 RVA: 0x00020E50 File Offset: 0x0001F050
		protected virtual void DoInvoke(object[] parameters, AsyncContinuation continuation)
		{
			try
			{
				this.DoInvoke(parameters);
				continuation(null);
			}
			catch (Exception ex)
			{
				if (ex.MustBeRethrown())
				{
					throw;
				}
				continuation(ex);
			}
		}

		/// <summary>
		/// Calls the target method. Must be implemented in concrete classes.
		/// </summary>
		/// <param name="parameters">Method call parameters.</param>
		// Token: 0x06000DA3 RID: 3491
		protected abstract void DoInvoke(object[] parameters);
	}
}
