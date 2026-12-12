using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// Represents a chain of responsibility for builder strategies.
	/// </summary>
	// Token: 0x02000073 RID: 115
	[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "See IStrategyChain")]
	public class StrategyChain : IStrategyChain, IEnumerable<IBuilderStrategy>, IEnumerable
	{
		/// <summary>
		/// Initialize a new instance of the <see cref="T:Microsoft.Practices.ObjectBuilder2.StrategyChain" /> class.
		/// </summary>
		// Token: 0x060001E0 RID: 480 RVA: 0x00006EB7 File Offset: 0x000050B7
		public StrategyChain()
		{
		}

		/// <summary>
		/// Initialize a new instance of the <see cref="T:Microsoft.Practices.ObjectBuilder2.StrategyChain" /> class with a collection of strategies.
		/// </summary>
		/// <param name="strategies">A collection of strategies to initialize the chain.</param>
		// Token: 0x060001E1 RID: 481 RVA: 0x00006ECA File Offset: 0x000050CA
		public StrategyChain(IEnumerable strategies)
		{
			this.AddRange(strategies);
		}

		/// <summary>
		/// Adds a strategy to the chain.
		/// </summary>
		/// <param name="strategy">The strategy to add to the chain.</param>
		// Token: 0x060001E2 RID: 482 RVA: 0x00006EE4 File Offset: 0x000050E4
		public void Add(IBuilderStrategy strategy)
		{
			this.strategies.Add(strategy);
		}

		/// <summary>
		/// Adds strategies to the chain.
		/// </summary>
		/// <param name="strategyEnumerable">The strategies to add to the chain.</param>
		// Token: 0x060001E3 RID: 483 RVA: 0x00006EF4 File Offset: 0x000050F4
		public void AddRange(IEnumerable strategyEnumerable)
		{
			Guard.ArgumentNotNull(strategyEnumerable, "strategyEnumerable");
			foreach (object obj in strategyEnumerable)
			{
				IBuilderStrategy builderStrategy = (IBuilderStrategy)obj;
				this.Add(builderStrategy);
			}
		}

		/// <summary>
		/// Reverse the order of the strategy chain.
		/// </summary>
		/// <returns>The reversed strategy chain.</returns>
		// Token: 0x060001E4 RID: 484 RVA: 0x00006F54 File Offset: 0x00005154
		public IStrategyChain Reverse()
		{
			List<IBuilderStrategy> list = new List<IBuilderStrategy>(this.strategies);
			list.Reverse();
			return new StrategyChain(list);
		}

		/// <summary>
		/// Execute this strategy chain against the given context to build up.
		/// </summary>
		/// <param name="context">Context for the build processes.</param>
		/// <returns>The build up object</returns>
		// Token: 0x060001E5 RID: 485 RVA: 0x00006F7C File Offset: 0x0000517C
		public object ExecuteBuildUp(IBuilderContext context)
		{
			Guard.ArgumentNotNull(context, "context");
			int i = 0;
			object existing;
			try
			{
				while (i < this.strategies.Count && !context.BuildComplete)
				{
					this.strategies[i].PreBuildUp(context);
					i++;
				}
				if (context.BuildComplete)
				{
					i--;
				}
				for (i--; i >= 0; i--)
				{
					this.strategies[i].PostBuildUp(context);
				}
				existing = context.Existing;
			}
			catch (Exception)
			{
				context.RecoveryStack.ExecuteRecovery();
				throw;
			}
			return existing;
		}

		/// <summary>
		/// Execute this strategy chain against the given context,
		/// calling the TearDown methods on the strategies.
		/// </summary>
		/// <param name="context">Context for the teardown process.</param>
		// Token: 0x060001E6 RID: 486 RVA: 0x00007018 File Offset: 0x00005218
		public void ExecuteTearDown(IBuilderContext context)
		{
			Guard.ArgumentNotNull(context, "context");
			int i = 0;
			try
			{
				while (i < this.strategies.Count)
				{
					if (context.BuildComplete)
					{
						i--;
						break;
					}
					this.strategies[i].PreTearDown(context);
					i++;
				}
				for (i--; i >= 0; i--)
				{
					this.strategies[i].PostTearDown(context);
				}
			}
			catch (Exception)
			{
				context.RecoveryStack.ExecuteRecovery();
				throw;
			}
		}

		/// <summary>
		/// Returns an enumerator that iterates through the collection.
		/// </summary>
		///
		/// <returns>
		/// A <see cref="T:System.Collections.Generic.IEnumerator`1"></see> that can be used to iterate through the collection.
		/// </returns>
		// Token: 0x060001E7 RID: 487 RVA: 0x000070A8 File Offset: 0x000052A8
		IEnumerator<IBuilderStrategy> IEnumerable<IBuilderStrategy>.GetEnumerator()
		{
			return this.strategies.GetEnumerator();
		}

		/// <summary>
		/// Returns an enumerator that iterates through a collection.
		/// </summary>
		///
		/// <returns>
		/// An <see cref="T:System.Collections.IEnumerator"></see> object that can be used to iterate through the collection.
		/// </returns>
		// Token: 0x060001E8 RID: 488 RVA: 0x000070BA File Offset: 0x000052BA
		public IEnumerator GetEnumerator()
		{
			return this.strategies.GetEnumerator();
		}

		// Token: 0x04000070 RID: 112
		private readonly List<IBuilderStrategy> strategies = new List<IBuilderStrategy>();
	}
}
