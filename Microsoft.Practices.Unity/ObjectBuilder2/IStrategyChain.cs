using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// Represents a chain of responsibility for builder strategies.
	/// </summary>
	// Token: 0x0200006F RID: 111
	[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "This class is only IEnumerable for testing support. Renaming it to StrategyCollection implies more than it really should.")]
	public interface IStrategyChain : IEnumerable<IBuilderStrategy>, IEnumerable
	{
		/// <summary>
		/// Reverse the order of the strategy chain.
		/// </summary>
		/// <returns>The reversed strategy chain.</returns>
		// Token: 0x060001CD RID: 461
		IStrategyChain Reverse();

		/// <summary>
		/// Execute this strategy chain against the given context,
		/// calling the Buildup methods on the strategies.
		/// </summary>
		/// <param name="context">Context for the build process.</param>
		/// <returns>The build up object</returns>
		// Token: 0x060001CE RID: 462
		[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "BuildUp", Justification = "Backwards compatibility with ObjectBuilder")]
		object ExecuteBuildUp(IBuilderContext context);

		/// <summary>
		/// Execute this strategy chain against the given context,
		/// calling the TearDown methods on the strategies.
		/// </summary>
		/// <param name="context">Context for the teardown process.</param>
		// Token: 0x060001CF RID: 463
		[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "TearDown", Justification = "Backwards compatibility with ObjectBuilder")]
		void ExecuteTearDown(IBuilderContext context);
	}
}
