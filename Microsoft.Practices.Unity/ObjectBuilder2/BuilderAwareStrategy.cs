using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// Implementation of <see cref="T:Microsoft.Practices.ObjectBuilder2.IBuilderStrategy" /> which will notify an object about
	/// the completion of a BuildUp operation, or start of a TearDown operation.
	/// </summary>
	/// <remarks>
	/// This strategy checks the object that is passing through the builder chain to see if it
	/// implements IBuilderAware and if it does, it will call <see cref="M:Microsoft.Practices.ObjectBuilder2.IBuilderAware.OnBuiltUp(Microsoft.Practices.ObjectBuilder2.NamedTypeBuildKey)" />
	/// and <see cref="M:Microsoft.Practices.ObjectBuilder2.IBuilderAware.OnTearingDown" />. This strategy is meant to be used from the
	/// <see cref="F:Microsoft.Practices.ObjectBuilder2.BuilderStage.PostInitialization" /> stage.
	/// </remarks>
	// Token: 0x02000045 RID: 69
	public class BuilderAwareStrategy : BuilderStrategy
	{
		/// <summary>
		/// Called during the chain of responsibility for a build operation. The
		/// PreBuildUp method is called when the chain is being executed in the
		/// forward direction.
		/// </summary>
		/// <param name="context">Context of the build operation.</param>
		// Token: 0x06000134 RID: 308 RVA: 0x00004334 File Offset: 0x00002534
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation is done by Guard class")]
		public override void PreBuildUp(IBuilderContext context)
		{
			Guard.ArgumentNotNull(context, "context");
			IBuilderAware builderAware = context.Existing as IBuilderAware;
			if (builderAware != null)
			{
				builderAware.OnBuiltUp(context.BuildKey);
			}
		}

		/// <summary>
		/// Called during the chain of responsibility for a teardown operation. The
		/// PreTearDown method is called when the chain is being executed in the
		/// forward direction.
		/// </summary>
		/// <param name="context">Context of the teardown operation.</param>
		// Token: 0x06000135 RID: 309 RVA: 0x00004368 File Offset: 0x00002568
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation is done by Guard class")]
		public override void PreTearDown(IBuilderContext context)
		{
			Guard.ArgumentNotNull(context, "context");
			IBuilderAware builderAware = context.Existing as IBuilderAware;
			if (builderAware != null)
			{
				builderAware.OnTearingDown();
			}
		}
	}
}
