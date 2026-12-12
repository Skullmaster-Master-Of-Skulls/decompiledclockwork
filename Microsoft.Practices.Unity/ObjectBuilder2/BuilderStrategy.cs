using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// Represents a strategy in the chain of responsibility.
	/// Strategies are required to support both BuildUp and TearDown.
	/// </summary>
	// Token: 0x02000025 RID: 37
	public abstract class BuilderStrategy : IBuilderStrategy
	{
		/// <summary>
		/// Called during the chain of responsibility for a build operation. The
		/// PreBuildUp method is called when the chain is being executed in the
		/// forward direction.
		/// </summary>
		/// <param name="context">Context of the build operation.</param>
		// Token: 0x06000086 RID: 134 RVA: 0x00003160 File Offset: 0x00001360
		public virtual void PreBuildUp(IBuilderContext context)
		{
		}

		/// <summary>
		/// Called during the chain of responsibility for a build operation. The
		/// PostBuildUp method is called when the chain has finished the PreBuildUp
		/// phase and executes in reverse order from the PreBuildUp calls.
		/// </summary>
		/// <param name="context">Context of the build operation.</param>
		// Token: 0x06000087 RID: 135 RVA: 0x00003162 File Offset: 0x00001362
		public virtual void PostBuildUp(IBuilderContext context)
		{
		}

		/// <summary>
		/// Called during the chain of responsibility for a teardown operation. The
		/// PreTearDown method is called when the chain is being executed in the
		/// forward direction.
		/// </summary>
		/// <param name="context">Context of the teardown operation.</param>
		// Token: 0x06000088 RID: 136 RVA: 0x00003164 File Offset: 0x00001364
		public virtual void PreTearDown(IBuilderContext context)
		{
		}

		/// <summary>
		/// Called during the chain of responsibility for a teardown operation. The
		/// PostTearDown method is called when the chain has finished the PreTearDown
		/// phase and executes in reverse order from the PreTearDown calls.
		/// </summary>
		/// <param name="context">Context of the teardown operation.</param>
		// Token: 0x06000089 RID: 137 RVA: 0x00003166 File Offset: 0x00001366
		public virtual void PostTearDown(IBuilderContext context)
		{
		}
	}
}
