using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Practices.Unity;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// Extension methods to provide convenience overloads over the
	/// <see cref="T:Microsoft.Practices.ObjectBuilder2.IBuilderContext" /> interface.
	/// </summary>
	// Token: 0x0200003B RID: 59
	public static class BuilderContextExtensions
	{
		/// <summary>
		/// Start a recursive build up operation to retrieve the default
		/// value for the given <typeparamref name="TResult" /> type.
		/// </summary>
		/// <typeparam name="TResult">Type of object to build.</typeparam>
		/// <param name="context">Parent context.</param>
		/// <returns>Resulting object.</returns>
		// Token: 0x060000F2 RID: 242 RVA: 0x00003BB9 File Offset: 0x00001DB9
		[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "BuildUp", Justification = "BuildUp is correct.")]
		public static TResult NewBuildUp<TResult>(this IBuilderContext context)
		{
			return context.NewBuildUp<TResult>(null);
		}

		/// <summary>
		/// Start a recursive build up operation to retrieve the named
		/// implementation for the given <typeparamref name="TResult" /> type.
		/// </summary>
		/// <typeparam name="TResult">Type to resolve.</typeparam>
		/// <param name="context">Parent context.</param>
		/// <param name="name">Name to resolve with.</param>
		/// <returns>The resulting object.</returns>
		// Token: 0x060000F3 RID: 243 RVA: 0x00003BC2 File Offset: 0x00001DC2
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Checked with Guard class")]
		[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "BuildUp", Justification = "BuildUp is correct.")]
		public static TResult NewBuildUp<TResult>(this IBuilderContext context, string name)
		{
			Guard.ArgumentNotNull(context, "context");
			return (TResult)((object)context.NewBuildUp(NamedTypeBuildKey.Make<TResult>(name)));
		}

		/// <summary>
		/// Add a set of <see cref="T:Microsoft.Practices.Unity.ResolverOverride" />s to the context, specified as a 
		/// variable argument list.
		/// </summary>
		/// <param name="context">Context to add overrides to.</param>
		/// <param name="overrides">The overrides.</param>
		// Token: 0x060000F4 RID: 244 RVA: 0x00003BE0 File Offset: 0x00001DE0
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Checked with Guard class")]
		public static void AddResolverOverrides(this IBuilderContext context, params ResolverOverride[] overrides)
		{
			Guard.ArgumentNotNull(context, "context");
			context.AddResolverOverrides(overrides);
		}
	}
}
