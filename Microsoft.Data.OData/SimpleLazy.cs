using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// A simple implementation of LazyOfT since the framework version is not available in all platforms we compile this code in...
	/// </summary>
	/// <typeparam name="T">Type to lazy create.</typeparam>
	// Token: 0x0200014F RID: 335
	internal sealed class SimpleLazy<T>
	{
		/// <summary>
		/// Creates an instance of ODataLazyOfT.
		/// </summary>
		/// <param name="factory">The factory method to create the lazy instance.</param>
		// Token: 0x06000910 RID: 2320 RVA: 0x0001CC21 File Offset: 0x0001AE21
		internal SimpleLazy(Func<T> factory)
			: this(factory, false)
		{
		}

		/// <summary>
		/// Creates an instance of ODataLazyOfT.
		/// </summary>
		/// <param name="factory">The factory method to create the lazy instance.</param>
		/// <param name="isThreadSafe">true if the value will be created in a thread safety, false assume single thread access to Value.</param>
		// Token: 0x06000911 RID: 2321 RVA: 0x0001CC2B File Offset: 0x0001AE2B
		internal SimpleLazy(Func<T> factory, bool isThreadSafe)
		{
			this.factory = factory;
			this.valueCreated = false;
			if (isThreadSafe)
			{
				this.mutex = new object();
			}
		}

		/// <summary>
		/// Creates the value if it hasn't already been created and returns the created value.
		/// </summary>
		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000912 RID: 2322 RVA: 0x0001CC50 File Offset: 0x0001AE50
		internal T Value
		{
			get
			{
				if (!this.valueCreated)
				{
					if (this.mutex != null)
					{
						lock (this.mutex)
						{
							if (!this.valueCreated)
							{
								this.CreateValue();
							}
							goto IL_0041;
						}
					}
					this.CreateValue();
				}
				IL_0041:
				return this.value;
			}
		}

		/// <summary>
		/// Creates the value.
		/// </summary>
		// Token: 0x06000913 RID: 2323 RVA: 0x0001CCB4 File Offset: 0x0001AEB4
		private void CreateValue()
		{
			this.value = this.factory();
			this.valueCreated = true;
		}

		/// <summary>
		/// For thread safty in creating the value.
		/// </summary>
		// Token: 0x04000360 RID: 864
		private readonly object mutex;

		/// <summary>
		/// The factory method to create the lazy instance.
		/// </summary>
		// Token: 0x04000361 RID: 865
		private readonly Func<T> factory;

		/// <summary>
		/// Holds the lazy instance to create.
		/// </summary>
		// Token: 0x04000362 RID: 866
		private T value;

		/// <summary>
		/// true if the factory method has been called, false otherwise.
		/// </summary>
		// Token: 0x04000363 RID: 867
		private bool valueCreated;
	}
}
