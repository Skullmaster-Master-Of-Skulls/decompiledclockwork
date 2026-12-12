using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	/// <summary>Provides data for the <see cref="E:System.ComponentModel.BackgroundWorker.DoWork" /> event handler.</summary>
	// Token: 0x02000547 RID: 1351
	[global::__DynamicallyInvokable]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class DoWorkEventArgs : CancelEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DoWorkEventArgs" /> class.</summary>
		/// <param name="argument">Specifies an argument for an asynchronous operation.</param>
		// Token: 0x060032C9 RID: 13001 RVA: 0x000E2289 File Offset: 0x000E0489
		[global::__DynamicallyInvokable]
		public DoWorkEventArgs(object argument)
		{
			this.argument = argument;
		}

		/// <summary>Gets a value that represents the argument of an asynchronous operation.</summary>
		/// <returns>An <see cref="T:System.Object" /> representing the argument of an asynchronous operation.</returns>
		// Token: 0x17000C69 RID: 3177
		// (get) Token: 0x060032CA RID: 13002 RVA: 0x000E2298 File Offset: 0x000E0498
		[SRDescription("BackgroundWorker_DoWorkEventArgs_Argument")]
		[global::__DynamicallyInvokable]
		public object Argument
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.argument;
			}
		}

		/// <summary>Gets or sets a value that represents the result of an asynchronous operation.</summary>
		/// <returns>An <see cref="T:System.Object" /> representing the result of an asynchronous operation.</returns>
		// Token: 0x17000C6A RID: 3178
		// (get) Token: 0x060032CB RID: 13003 RVA: 0x000E22A0 File Offset: 0x000E04A0
		// (set) Token: 0x060032CC RID: 13004 RVA: 0x000E22A8 File Offset: 0x000E04A8
		[SRDescription("BackgroundWorker_DoWorkEventArgs_Result")]
		[global::__DynamicallyInvokable]
		public object Result
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.result;
			}
			[global::__DynamicallyInvokable]
			set
			{
				this.result = value;
			}
		}

		// Token: 0x04002985 RID: 10629
		private object result;

		// Token: 0x04002986 RID: 10630
		private object argument;
	}
}
