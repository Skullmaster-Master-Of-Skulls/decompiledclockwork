using System;

namespace System.Data.Services.Client
{
	/// <summary>
	/// A simple implementation of LazyOfT since the framework version is not available in all platforms we compile this code in...
	/// </summary>
	/// <typeparam name="T">Type to lazy create.</typeparam>
	// Token: 0x02000007 RID: 7
	internal sealed class SimpleLazy<T>
	{
		/// <summary>
		/// Creates an instance of ODataLazyOfT.
		/// </summary>
		/// <param name="factory">The factory method to create the lazy instance.</param>
		// Token: 0x06000021 RID: 33 RVA: 0x000026DD File Offset: 0x000008DD
		internal SimpleLazy(Func<T> factory)
			: this(factory, false)
		{
		}

		/// <summary>
		/// Creates an instance of ODataLazyOfT.
		/// </summary>
		/// <param name="factory">The factory method to create the lazy instance.</param>
		/// <param name="isThreadSafe">true if the value will be created in a thread safety, false assume single thread access to Value.</param>
		// Token: 0x06000022 RID: 34 RVA: 0x000026E7 File Offset: 0x000008E7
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
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000023 RID: 35 RVA: 0x0000270C File Offset: 0x0000090C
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
		// Token: 0x06000024 RID: 36 RVA: 0x00002770 File Offset: 0x00000970
		private void CreateValue()
		{
			this.value = this.factory();
			this.valueCreated = true;
		}

		/// <summary>
		/// For thread safty in creating the value.
		/// </summary>
		// Token: 0x04000001 RID: 1
		private readonly object mutex;

		/// <summary>
		/// The factory method to create the lazy instance.
		/// </summary>
		// Token: 0x04000002 RID: 2
		private readonly Func<T> factory;

		/// <summary>
		/// Holds the lazy instance to create.
		/// </summary>
		// Token: 0x04000003 RID: 3
		private T value;

		/// <summary>
		/// true if the factory method has been called, false otherwise.
		/// </summary>
		// Token: 0x04000004 RID: 4
		private bool valueCreated;
	}
}
