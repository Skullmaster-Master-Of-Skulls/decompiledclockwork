using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity.ObjectBuilder
{
	/// <summary>
	/// An implementation of <see cref="T:Microsoft.Practices.ObjectBuilder2.IConstructorSelectorPolicy" /> that selects
	/// the given constructor and creates the appropriate resolvers to call it with
	/// the specified parameters.
	/// </summary>
	// Token: 0x02000098 RID: 152
	public class SpecifiedConstructorSelectorPolicy : IConstructorSelectorPolicy, IBuilderPolicy
	{
		/// <summary>
		/// Create an instance of <see cref="T:Microsoft.Practices.Unity.ObjectBuilder.SpecifiedConstructorSelectorPolicy" /> that
		/// will return the given constructor, being passed the given injection values
		/// as parameters.
		/// </summary>
		/// <param name="ctor">The constructor to call.</param>
		/// <param name="parameterValues">Set of <see cref="T:Microsoft.Practices.Unity.InjectionParameterValue" /> objects
		/// that describes how to obtain the values for the constructor parameters.</param>
		// Token: 0x060002BA RID: 698 RVA: 0x00008A0A File Offset: 0x00006C0A
		[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "ctor", Justification = "Parameter name is meaningful enough in context (ctor is in common use)")]
		public SpecifiedConstructorSelectorPolicy(ConstructorInfo ctor, InjectionParameterValue[] parameterValues)
		{
			this.ctor = ctor;
			this.ctorReflector = new MethodReflectionHelper(ctor);
			this.parameterValues = parameterValues;
		}

		/// <summary>
		/// Choose the constructor to call for the given type.
		/// </summary>
		/// <param name="context">Current build context</param>
		/// <param name="resolverPolicyDestination">The <see cref="T:Microsoft.Practices.ObjectBuilder2.IPolicyList" /> to add any
		/// generated resolver objects into.</param>
		/// <returns>The chosen constructor.</returns>
		// Token: 0x060002BB RID: 699 RVA: 0x00008A2C File Offset: 0x00006C2C
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation done by Guard class")]
		public SelectedConstructor SelectConstructor(IBuilderContext context, IPolicyList resolverPolicyDestination)
		{
			Guard.ArgumentNotNull(context, "context");
			Type type = context.BuildKey.Type;
			ReflectionHelper reflectionHelper = new ReflectionHelper(this.ctor.DeclaringType);
			SelectedConstructor selectedConstructor;
			if (!this.ctorReflector.MethodHasOpenGenericParameters && !reflectionHelper.IsOpenGeneric)
			{
				selectedConstructor = new SelectedConstructor(this.ctor);
			}
			else
			{
				Type[] closedParameterTypes = this.ctorReflector.GetClosedParameterTypes(type.GenericTypeArguments);
				selectedConstructor = new SelectedConstructor(type.GetConstructor(closedParameterTypes));
			}
			SpecifiedMemberSelectorHelper.AddParameterResolvers(type, resolverPolicyDestination, this.parameterValues, selectedConstructor);
			return selectedConstructor;
		}

		// Token: 0x04000098 RID: 152
		private readonly ConstructorInfo ctor;

		// Token: 0x04000099 RID: 153
		private readonly MethodReflectionHelper ctorReflector;

		// Token: 0x0400009A RID: 154
		private readonly InjectionParameterValue[] parameterValues;
	}
}
