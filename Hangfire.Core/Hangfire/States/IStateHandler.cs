using System;
using Hangfire.Storage;

namespace Hangfire.States
{
	/// <summary>
	/// Provides a mechanism for performing custom actions when applying or
	/// unapplying the state of a background job by <see cref="T:Hangfire.States.StateMachine" />.
	/// </summary>
	// Token: 0x02000065 RID: 101
	public interface IStateHandler
	{
		/// <summary>
		/// Gets the name of a state, for which custom actions will be
		/// performed.
		/// </summary>
		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000354 RID: 852
		string StateName { get; }

		/// <summary>
		/// Performs additional actions when applying a state whose name is
		/// equal to the <see cref="P:Hangfire.States.IStateHandler.StateName" /> property.
		/// </summary>
		/// <param name="context">The context of a state applying process.</param>
		/// <param name="transaction">The current transaction of a state applying process.</param>
		// Token: 0x06000355 RID: 853
		void Apply(ApplyStateContext context, IWriteOnlyTransaction transaction);

		/// <summary>
		/// Performs additional actions when unapplying a state whose name
		/// is equal to the <see cref="P:Hangfire.States.IStateHandler.StateName" /> property.
		/// </summary>
		/// <param name="context">The context of a state applying process.</param>
		/// <param name="transaction">The current transaction of a state applying process.</param>
		// Token: 0x06000356 RID: 854
		void Unapply(ApplyStateContext context, IWriteOnlyTransaction transaction);
	}
}
