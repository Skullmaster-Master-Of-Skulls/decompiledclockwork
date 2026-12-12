using System;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.ObjectBuilder;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// A class that stores a name and type, and generates a 
	/// resolver object that resolves the parameter via the
	/// container.
	/// </summary>
	// Token: 0x0200009D RID: 157
	public class ResolvedParameter : TypedInjectionValue
	{
		/// <summary>
		/// Construct a new <see cref="T:Microsoft.Practices.Unity.ResolvedParameter" /> that
		/// resolves to the given type.
		/// </summary>
		/// <param name="parameterType">Type of this parameter.</param>
		// Token: 0x060002CA RID: 714 RVA: 0x000092D1 File Offset: 0x000074D1
		public ResolvedParameter(Type parameterType)
			: this(parameterType, null)
		{
		}

		/// <summary>
		/// Construct a new <see cref="T:Microsoft.Practices.Unity.ResolvedParameter" /> that
		/// resolves the given type and name.
		/// </summary>
		/// <param name="parameterType">Type of this parameter.</param>
		/// <param name="name">Name to use when resolving parameter.</param>
		// Token: 0x060002CB RID: 715 RVA: 0x000092DB File Offset: 0x000074DB
		public ResolvedParameter(Type parameterType, string name)
			: base(parameterType)
		{
			this.name = name;
		}

		/// <summary>
		/// Return a <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" /> instance that will
		/// return this types value for the parameter.
		/// </summary>
		/// <param name="typeToBuild">Type that contains the member that needs this parameter. Used
		/// to resolve open generic parameters.</param>
		/// <returns>The <see cref="T:Microsoft.Practices.ObjectBuilder2.IDependencyResolverPolicy" />.</returns>
		// Token: 0x060002CC RID: 716 RVA: 0x000092EC File Offset: 0x000074EC
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation done via Guard class")]
		public override IDependencyResolverPolicy GetResolverPolicy(Type typeToBuild)
		{
			Guard.ArgumentNotNull(typeToBuild, "typeToBuild");
			ReflectionHelper reflectionHelper = new ReflectionHelper(this.ParameterType);
			if (reflectionHelper.IsGenericArray)
			{
				return this.CreateGenericArrayResolverPolicy(typeToBuild, reflectionHelper);
			}
			if (reflectionHelper.IsOpenGeneric || reflectionHelper.Type.IsGenericParameter)
			{
				return this.CreateGenericResolverPolicy(typeToBuild, reflectionHelper);
			}
			return this.CreateResolverPolicy(reflectionHelper.Type);
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0000934B File Offset: 0x0000754B
		private IDependencyResolverPolicy CreateResolverPolicy(Type typeToResolve)
		{
			return new NamedTypeDependencyResolverPolicy(typeToResolve, this.name);
		}

		// Token: 0x060002CE RID: 718 RVA: 0x00009359 File Offset: 0x00007559
		private IDependencyResolverPolicy CreateGenericResolverPolicy(Type typeToBuild, ReflectionHelper parameterReflector)
		{
			return new NamedTypeDependencyResolverPolicy(parameterReflector.GetClosedParameterType(typeToBuild.GenericTypeArguments), this.name);
		}

		// Token: 0x060002CF RID: 719 RVA: 0x00009374 File Offset: 0x00007574
		private IDependencyResolverPolicy CreateGenericArrayResolverPolicy(Type typeToBuild, ReflectionHelper parameterReflector)
		{
			Type closedParameterType = parameterReflector.GetClosedParameterType(typeToBuild.GenericTypeArguments);
			return new NamedTypeDependencyResolverPolicy(closedParameterType, this.name);
		}

		// Token: 0x0400009F RID: 159
		private readonly string name;
	}
}
