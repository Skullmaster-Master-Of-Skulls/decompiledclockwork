using System;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.ObjectBuilder;
using Microsoft.Practices.Unity.Properties;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// A class that holds on to the given value and provides
	/// the required <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" />
	/// when the container is configured.
	/// </summary>
	// Token: 0x02000085 RID: 133
	public class InjectionParameter : TypedInjectionValue
	{
		/// <summary>
		/// Create an instance of <see cref="T:Microsoft.Practices.Unity.InjectionParameter" /> that stores
		/// the given value, using the runtime type of that value as the
		/// type of the parameter.
		/// </summary>
		/// <param name="parameterValue">Value to be injected for this parameter.</param>
		// Token: 0x0600026C RID: 620 RVA: 0x000080B1 File Offset: 0x000062B1
		public InjectionParameter(object parameterValue)
			: this(InjectionParameter.GetParameterType(parameterValue), parameterValue)
		{
		}

		// Token: 0x0600026D RID: 621 RVA: 0x000080C0 File Offset: 0x000062C0
		private static Type GetParameterType(object parameterValue)
		{
			if (parameterValue == null)
			{
				throw new ArgumentNullException("parameterValue", Resources.ExceptionNullParameterValue);
			}
			return parameterValue.GetType();
		}

		/// <summary>
		/// Create an instance of <see cref="T:Microsoft.Practices.Unity.InjectionParameter" /> that stores
		/// the given value, associated with the given type.
		/// </summary>
		/// <param name="parameterType">Type of the parameter.</param>
		/// <param name="parameterValue">Value of the parameter</param>
		// Token: 0x0600026E RID: 622 RVA: 0x000080DB File Offset: 0x000062DB
		public InjectionParameter(Type parameterType, object parameterValue)
			: base(parameterType)
		{
			this.parameterValue = parameterValue;
		}

		/// <summary>
		/// Return a <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" /> instance that will
		/// return this types value for the parameter.
		/// </summary>
		/// <param name="typeToBuild">Type that contains the member that needs this parameter. Used
		/// to resolve open generic parameters.</param>
		/// <returns>The <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" />.</returns>
		// Token: 0x0600026F RID: 623 RVA: 0x000080EB File Offset: 0x000062EB
		public override IDependencyResolverPolicy GetResolverPolicy(Type typeToBuild)
		{
			return new LiteralValueDependencyResolverPolicy(this.parameterValue);
		}

		// Token: 0x04000087 RID: 135
		private readonly object parameterValue;
	}
}
