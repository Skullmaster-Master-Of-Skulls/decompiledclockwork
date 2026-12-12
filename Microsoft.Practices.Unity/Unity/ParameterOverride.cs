using System;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// A <see cref="T:Microsoft.Practices.Unity.ResolverOverride" /> class that lets you
	/// override a named parameter passed to a constructor.
	/// </summary>
	// Token: 0x02000031 RID: 49
	public class ParameterOverride : ResolverOverride
	{
		/// <summary>
		/// Construct a new <see cref="T:Microsoft.Practices.Unity.ParameterOverride" /> object that will
		/// override the given named constructor parameter, and pass the given
		/// value.
		/// </summary>
		/// <param name="parameterName">Name of the constructor parameter.</param>
		/// <param name="parameterValue">Value to pass for the constructor.</param>
		// Token: 0x060000B5 RID: 181 RVA: 0x0000377D File Offset: 0x0000197D
		public ParameterOverride(string parameterName, object parameterValue)
		{
			this.parameterName = parameterName;
			this.parameterValue = InjectionParameterValue.ToParameter(parameterValue);
		}

		/// <summary>
		/// Return a <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" /> that can be used to give a value
		/// for the given desired dependency.
		/// </summary>
		/// <param name="context">Current build context.</param>
		/// <param name="dependencyType">Type of dependency desired.</param>
		/// <returns>a <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" /> object if this override applies, null if not.</returns>
		// Token: 0x060000B6 RID: 182 RVA: 0x00003798 File Offset: 0x00001998
		public override IDependencyResolverPolicy GetResolver(IBuilderContext context, Type dependencyType)
		{
			Guard.ArgumentNotNull(context, "context");
			ConstructorArgumentResolveOperation constructorArgumentResolveOperation = context.CurrentOperation as ConstructorArgumentResolveOperation;
			if (constructorArgumentResolveOperation != null && constructorArgumentResolveOperation.ParameterName == this.parameterName)
			{
				return this.parameterValue.GetResolverPolicy(dependencyType);
			}
			return null;
		}

		// Token: 0x04000022 RID: 34
		private readonly string parameterName;

		// Token: 0x04000023 RID: 35
		private readonly InjectionParameterValue parameterValue;
	}
}
