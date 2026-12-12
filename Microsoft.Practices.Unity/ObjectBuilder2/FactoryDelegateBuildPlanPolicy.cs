using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Practices.Unity;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000062 RID: 98
	internal class FactoryDelegateBuildPlanPolicy : IBuildPlanPolicy, IBuilderPolicy
	{
		// Token: 0x060001AB RID: 427 RVA: 0x0000634C File Offset: 0x0000454C
		public FactoryDelegateBuildPlanPolicy(Func<IUnityContainer, Type, string, object> factory)
		{
			this.factory = factory;
		}

		/// <summary>
		/// Creates an instance of this build plan's type, or fills
		/// in the existing type if passed in.
		/// </summary>
		/// <param name="context">Context used to build up the object.</param>
		// Token: 0x060001AC RID: 428 RVA: 0x0000635C File Offset: 0x0000455C
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation done by Guard class")]
		public void BuildUp(IBuilderContext context)
		{
			Guard.ArgumentNotNull(context, "context");
			if (context.Existing == null)
			{
				IUnityContainer unityContainer = context.NewBuildUp<IUnityContainer>();
				context.Existing = this.factory(unityContainer, context.BuildKey.Type, context.BuildKey.Name);
				DynamicMethodConstructorStrategy.SetPerBuildSingleton(context);
			}
		}

		// Token: 0x04000064 RID: 100
		private readonly Func<IUnityContainer, Type, string, object> factory;
	}
}
