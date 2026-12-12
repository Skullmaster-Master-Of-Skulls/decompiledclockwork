using System;

namespace System.Runtime.ExceptionServices
{
	/// <summary>Represents an exception whose state is captured at a certain point in code.</summary>
	// Token: 0x0200077D RID: 1917
	[__DynamicallyInvokable]
	public sealed class ExceptionDispatchInfo
	{
		// Token: 0x060053DB RID: 21467 RVA: 0x001297A0 File Offset: 0x001279A0
		private ExceptionDispatchInfo(Exception exception)
		{
			this.m_Exception = exception;
			this.m_remoteStackTrace = exception.RemoteStackTrace;
			object obj;
			object obj2;
			this.m_Exception.GetStackTracesDeepCopy(out obj, out obj2);
			this.m_stackTrace = obj;
			this.m_dynamicMethods = obj2;
			this.m_IPForWatsonBuckets = exception.IPForWatsonBuckets;
			this.m_WatsonBuckets = exception.WatsonBuckets;
		}

		// Token: 0x17000DD9 RID: 3545
		// (get) Token: 0x060053DC RID: 21468 RVA: 0x001297FB File Offset: 0x001279FB
		internal UIntPtr IPForWatsonBuckets
		{
			get
			{
				return this.m_IPForWatsonBuckets;
			}
		}

		// Token: 0x17000DDA RID: 3546
		// (get) Token: 0x060053DD RID: 21469 RVA: 0x00129803 File Offset: 0x00127A03
		internal object WatsonBuckets
		{
			get
			{
				return this.m_WatsonBuckets;
			}
		}

		// Token: 0x17000DDB RID: 3547
		// (get) Token: 0x060053DE RID: 21470 RVA: 0x0012980B File Offset: 0x00127A0B
		internal object BinaryStackTraceArray
		{
			get
			{
				return this.m_stackTrace;
			}
		}

		// Token: 0x17000DDC RID: 3548
		// (get) Token: 0x060053DF RID: 21471 RVA: 0x00129813 File Offset: 0x00127A13
		internal object DynamicMethodArray
		{
			get
			{
				return this.m_dynamicMethods;
			}
		}

		// Token: 0x17000DDD RID: 3549
		// (get) Token: 0x060053E0 RID: 21472 RVA: 0x0012981B File Offset: 0x00127A1B
		internal string RemoteStackTrace
		{
			get
			{
				return this.m_remoteStackTrace;
			}
		}

		/// <summary>Creates an <see cref="T:System.Runtime.ExceptionServices.ExceptionDispatchInfo" /> object that represents the specified exception at the current point in code.</summary>
		/// <param name="source">The exception whose state is captured, and which is represented by the returned object.</param>
		/// <returns>An object that represents the specified exception at the current point in code.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="source" /> is <see langword="null" />.</exception>
		// Token: 0x060053E1 RID: 21473 RVA: 0x00129823 File Offset: 0x00127A23
		[__DynamicallyInvokable]
		public static ExceptionDispatchInfo Capture(Exception source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source", Environment.GetResourceString("ArgumentNull_Obj"));
			}
			return new ExceptionDispatchInfo(source);
		}

		/// <summary>Gets the exception that is represented by the current instance.</summary>
		/// <returns>The exception that is represented by the current instance.</returns>
		// Token: 0x17000DDE RID: 3550
		// (get) Token: 0x060053E2 RID: 21474 RVA: 0x00129843 File Offset: 0x00127A43
		[__DynamicallyInvokable]
		public Exception SourceException
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_Exception;
			}
		}

		/// <summary>Throws the exception that is represented by the current <see cref="T:System.Runtime.ExceptionServices.ExceptionDispatchInfo" /> object, after restoring the state that was saved when the exception was captured.</summary>
		// Token: 0x060053E3 RID: 21475 RVA: 0x0012984B File Offset: 0x00127A4B
		[__DynamicallyInvokable]
		public void Throw()
		{
			this.m_Exception.RestoreExceptionDispatchInfo(this);
			throw this.m_Exception;
		}

		// Token: 0x04002665 RID: 9829
		private Exception m_Exception;

		// Token: 0x04002666 RID: 9830
		private string m_remoteStackTrace;

		// Token: 0x04002667 RID: 9831
		private object m_stackTrace;

		// Token: 0x04002668 RID: 9832
		private object m_dynamicMethods;

		// Token: 0x04002669 RID: 9833
		private UIntPtr m_IPForWatsonBuckets;

		// Token: 0x0400266A RID: 9834
		private object m_WatsonBuckets;
	}
}
