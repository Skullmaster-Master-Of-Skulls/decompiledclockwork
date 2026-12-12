using System;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// Data structure that stores the set of <see cref="T:Microsoft.Practices.ObjectBuilder2.IRequiresRecovery" />
	/// objects and executes them when requested.
	/// </summary>
	// Token: 0x0200003C RID: 60
	[SuppressMessage("Microsoft.Naming", "CA1711:IdentifiersShouldNotHaveIncorrectSuffix", Justification = "The name ends in stack becuase the semantics are a stack, and we want that to be obvious to users")]
	public interface IRecoveryStack
	{
		/// <summary>
		/// Add a new <see cref="T:Microsoft.Practices.ObjectBuilder2.IRequiresRecovery" /> object to this
		/// list.
		/// </summary>
		/// <param name="recovery">Object to add.</param>
		// Token: 0x060000F5 RID: 245
		void Add(IRequiresRecovery recovery);

		/// <summary>
		/// Return the number of recovery objects currently in the stack.
		/// </summary>
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000F6 RID: 246
		int Count { get; }

		/// <summary>
		/// Execute the <see cref="M:Microsoft.Practices.ObjectBuilder2.IRequiresRecovery.Recover" /> method
		/// of everything in the recovery list. Recoveries will execute
		/// in the opposite order of add - it's a stack.
		/// </summary>
		// Token: 0x060000F7 RID: 247
		void ExecuteRecovery();
	}
}
