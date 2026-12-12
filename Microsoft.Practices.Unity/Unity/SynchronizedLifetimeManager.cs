using System;
using System.Threading;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// Base class for Lifetime managers which need to synchronize calls to
	/// <see cref="M:Microsoft.Practices.Unity.SynchronizedLifetimeManager.GetValue" />.
	/// </summary>
	/// <remarks>
	/// <para>
	/// The purpose of this class is to provide a basic implementation of the lifetime manager synchronization pattern.
	/// </para>
	/// <para>
	/// Calls to the <see cref="M:Microsoft.Practices.Unity.SynchronizedLifetimeManager.GetValue" /> method of a <see cref="T:Microsoft.Practices.Unity.SynchronizedLifetimeManager" /> 
	/// instance acquire a lock, and if the instance has not been initialized with a value yet the lock will only be released 
	/// when such an initialization takes place by calling the <see cref="M:Microsoft.Practices.Unity.SynchronizedLifetimeManager.SetValue(System.Object)" /> method or if 
	/// the build request which resulted in the call to the GetValue method fails.
	/// </para>
	/// </remarks>
	/// <see cref="T:Microsoft.Practices.Unity.LifetimeManager" />
	// Token: 0x02000020 RID: 32
	public abstract class SynchronizedLifetimeManager : LifetimeManager, IRequiresRecovery
	{
		/// <summary>
		/// Retrieve a value from the backing store associated with this Lifetime policy.
		/// </summary>
		/// <returns>the object desired, or null if no such object is currently stored.</returns>
		/// <remarks>Calls to this method acquire a lock which is released only if a non-null value
		/// has been set for the lifetime manager.</remarks>
		// Token: 0x0600006E RID: 110 RVA: 0x00003040 File Offset: 0x00001240
		public override object GetValue()
		{
			Monitor.Enter(this.lockObj);
			object obj = this.SynchronizedGetValue();
			if (obj != null)
			{
				Monitor.Exit(this.lockObj);
			}
			return obj;
		}

		/// <summary>
		/// Performs the actual retrieval of a value from the backing store associated 
		/// with this Lifetime policy.
		/// </summary>
		/// <returns>the object desired, or null if no such object is currently stored.</returns>
		/// <remarks>This method is invoked by <see cref="M:Microsoft.Practices.Unity.SynchronizedLifetimeManager.GetValue" />
		/// after it has acquired its lock.</remarks>
		// Token: 0x0600006F RID: 111
		protected abstract object SynchronizedGetValue();

		/// <summary>
		/// Stores the given value into backing store for retrieval later.
		/// </summary>
		/// <param name="newValue">The object being stored.</param>
		/// <remarks>Setting a value will attempt to release the lock acquired by 
		/// <see cref="M:Microsoft.Practices.Unity.SynchronizedLifetimeManager.GetValue" />.</remarks>
		// Token: 0x06000070 RID: 112 RVA: 0x0000306E File Offset: 0x0000126E
		public override void SetValue(object newValue)
		{
			this.SynchronizedSetValue(newValue);
			this.TryExit();
		}

		/// <summary>
		/// Performs the actual storage of the given value into backing store for retrieval later.
		/// </summary>
		/// <param name="newValue">The object being stored.</param>
		/// <remarks>This method is invoked by <see cref="M:Microsoft.Practices.Unity.SynchronizedLifetimeManager.SetValue(System.Object)" />
		/// before releasing its lock.</remarks>
		// Token: 0x06000071 RID: 113
		protected abstract void SynchronizedSetValue(object newValue);

		/// <summary>
		/// Remove the given object from backing store.
		/// </summary>
		// Token: 0x06000072 RID: 114 RVA: 0x0000307D File Offset: 0x0000127D
		public override void RemoveValue()
		{
		}

		/// <summary>
		/// A method that does whatever is needed to clean up
		/// as part of cleaning up after an exception.
		/// </summary>
		/// <remarks>
		/// Don't do anything that could throw in this method,
		/// it will cause later recover operations to get skipped
		/// and play real havoc with the stack trace.
		/// </remarks>
		// Token: 0x06000073 RID: 115 RVA: 0x0000307F File Offset: 0x0000127F
		public void Recover()
		{
			this.TryExit();
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00003088 File Offset: 0x00001288
		private void TryExit()
		{
			if (Monitor.IsEntered(this.lockObj))
			{
				try
				{
					Monitor.Exit(this.lockObj);
				}
				catch (SynchronizationLockException)
				{
				}
			}
		}

		// Token: 0x04000019 RID: 25
		private object lockObj = new object();
	}
}
