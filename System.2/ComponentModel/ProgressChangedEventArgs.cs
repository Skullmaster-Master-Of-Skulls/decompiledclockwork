using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	/// <summary>Provides data for the <see cref="E:System.ComponentModel.BackgroundWorker.ProgressChanged" /> event.</summary>
	// Token: 0x02000594 RID: 1428
	[global::__DynamicallyInvokable]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class ProgressChangedEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.ProgressChangedEventArgs" /> class.</summary>
		/// <param name="progressPercentage">The percentage of an asynchronous task that has been completed.</param>
		/// <param name="userState">A unique user state.</param>
		// Token: 0x06003508 RID: 13576 RVA: 0x000E7264 File Offset: 0x000E5464
		[global::__DynamicallyInvokable]
		public ProgressChangedEventArgs(int progressPercentage, object userState)
		{
			this.progressPercentage = progressPercentage;
			this.userState = userState;
		}

		/// <summary>Gets the asynchronous task progress percentage.</summary>
		/// <returns>A percentage value indicating the asynchronous task progress.</returns>
		// Token: 0x17000CF4 RID: 3316
		// (get) Token: 0x06003509 RID: 13577 RVA: 0x000E727A File Offset: 0x000E547A
		[SRDescription("Async_ProgressChangedEventArgs_ProgressPercentage")]
		[global::__DynamicallyInvokable]
		public int ProgressPercentage
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.progressPercentage;
			}
		}

		/// <summary>Gets a unique user state.</summary>
		/// <returns>A unique <see cref="T:System.Object" /> indicating the user state.</returns>
		// Token: 0x17000CF5 RID: 3317
		// (get) Token: 0x0600350A RID: 13578 RVA: 0x000E7282 File Offset: 0x000E5482
		[SRDescription("Async_ProgressChangedEventArgs_UserState")]
		[global::__DynamicallyInvokable]
		public object UserState
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.userState;
			}
		}

		// Token: 0x04002A20 RID: 10784
		private readonly int progressPercentage;

		// Token: 0x04002A21 RID: 10785
		private readonly object userState;
	}
}
