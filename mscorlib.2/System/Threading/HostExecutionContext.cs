using System;
using System.Security;

namespace System.Threading
{
	/// <summary>Encapsulates and propagates the host execution context across threads.</summary>
	// Token: 0x020004CE RID: 1230
	public class HostExecutionContext : IDisposable
	{
		/// <summary>Gets or sets the state of the host execution context.</summary>
		/// <returns>An object representing the host execution context state.</returns>
		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x06003B15 RID: 15125 RVA: 0x000DF4D9 File Offset: 0x000DD6D9
		// (set) Token: 0x06003B16 RID: 15126 RVA: 0x000DF4E1 File Offset: 0x000DD6E1
		protected internal object State
		{
			get
			{
				return this.state;
			}
			set
			{
				this.state = value;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.HostExecutionContext" /> class.</summary>
		// Token: 0x06003B17 RID: 15127 RVA: 0x000DF4EA File Offset: 0x000DD6EA
		public HostExecutionContext()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.HostExecutionContext" /> class using the specified state.</summary>
		/// <param name="state">An object representing the host execution context state.</param>
		// Token: 0x06003B18 RID: 15128 RVA: 0x000DF4F2 File Offset: 0x000DD6F2
		public HostExecutionContext(object state)
		{
			this.state = state;
		}

		/// <summary>Creates a copy of the current host execution context.</summary>
		/// <returns>A <see cref="T:System.Threading.HostExecutionContext" /> object representing the host context for the current thread.</returns>
		// Token: 0x06003B19 RID: 15129 RVA: 0x000DF504 File Offset: 0x000DD704
		[SecuritySafeCritical]
		public virtual HostExecutionContext CreateCopy()
		{
			object obj = this.state;
			if (this.state is IUnknownSafeHandle)
			{
				obj = ((IUnknownSafeHandle)this.state).Clone();
			}
			return new HostExecutionContext(this.state);
		}

		/// <summary>Releases all resources used by the current instance of the <see cref="T:System.Threading.HostExecutionContext" /> class.</summary>
		// Token: 0x06003B1A RID: 15130 RVA: 0x000DF541 File Offset: 0x000DD741
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>When overridden in a derived class, releases the unmanaged resources used by the <see cref="T:System.Threading.WaitHandle" />, and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x06003B1B RID: 15131 RVA: 0x000DF550 File Offset: 0x000DD750
		public virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x040018E0 RID: 6368
		private object state;
	}
}
