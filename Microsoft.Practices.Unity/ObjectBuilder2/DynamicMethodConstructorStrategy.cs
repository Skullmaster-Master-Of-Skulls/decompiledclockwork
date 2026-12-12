using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using Microsoft.Practices.Unity;
using Microsoft.Practices.Unity.Properties;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// A <see cref="T:Microsoft.Practices.ObjectBuilder2.BuilderStrategy" /> that emits IL to call constructors
	/// as part of creating a build plan.
	/// </summary>
	// Token: 0x02000055 RID: 85
	public class DynamicMethodConstructorStrategy : BuilderStrategy
	{
		/// <summary>
		/// Called during the chain of responsibility for a build operation.
		/// </summary>
		/// <remarks>Existing object is an instance of <see cref="T:Microsoft.Practices.ObjectBuilder2.DynamicBuildPlanGenerationContext" />.</remarks>
		/// <param name="context">The context for the operation.</param>
		// Token: 0x0600015B RID: 347 RVA: 0x0000487C File Offset: 0x00002A7C
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation is done by Guard class")]
		public override void PreBuildUp(IBuilderContext context)
		{
			Guard.ArgumentNotNull(context, "context");
			DynamicBuildPlanGenerationContext dynamicBuildPlanGenerationContext = (DynamicBuildPlanGenerationContext)context.Existing;
			DynamicMethodConstructorStrategy.GuardTypeIsNonPrimitive(context);
			dynamicBuildPlanGenerationContext.AddToBuildPlan(Expression.IfThen(Expression.Equal(dynamicBuildPlanGenerationContext.GetExistingObjectExpression(), Expression.Constant(null)), this.CreateInstanceBuildupExpression(dynamicBuildPlanGenerationContext, context)));
			dynamicBuildPlanGenerationContext.AddToBuildPlan(Expression.Call(null, DynamicMethodConstructorStrategy.SetPerBuildSingletonMethod, new Expression[] { dynamicBuildPlanGenerationContext.ContextParameter }));
		}

		// Token: 0x0600015C RID: 348 RVA: 0x000048EC File Offset: 0x00002AEC
		internal Expression CreateInstanceBuildupExpression(DynamicBuildPlanGenerationContext buildContext, IBuilderContext context)
		{
			TypeInfo typeInfo = context.BuildKey.Type.GetTypeInfo();
			if (typeInfo.IsInterface)
			{
				return DynamicMethodConstructorStrategy.CreateThrowWithContext(buildContext, DynamicMethodConstructorStrategy.ThrowForAttemptingToConstructInterfaceMethod);
			}
			if (typeInfo.IsAbstract)
			{
				return DynamicMethodConstructorStrategy.CreateThrowWithContext(buildContext, DynamicMethodConstructorStrategy.ThrowForAttemptingToConstructAbstractClassMethod);
			}
			if (typeInfo.IsSubclassOf(typeof(Delegate)))
			{
				return DynamicMethodConstructorStrategy.CreateThrowWithContext(buildContext, DynamicMethodConstructorStrategy.ThrowForAttemptingToConstructDelegateMethod);
			}
			IPolicyList policyList;
			IConstructorSelectorPolicy constructorSelectorPolicy = context.Policies.Get<IConstructorSelectorPolicy>(context.BuildKey, out policyList);
			SelectedConstructor selectedConstructor = constructorSelectorPolicy.SelectConstructor(context, policyList);
			if (selectedConstructor == null)
			{
				return DynamicMethodConstructorStrategy.CreateThrowWithContext(buildContext, DynamicMethodConstructorStrategy.ThrowForNullExistingObjectMethod);
			}
			string text = DynamicMethodConstructorStrategy.CreateSignatureString(selectedConstructor.Constructor);
			if (DynamicMethodConstructorStrategy.IsInvalidConstructor(selectedConstructor))
			{
				return DynamicMethodConstructorStrategy.CreateThrowForNullExistingObjectWithInvalidConstructor(buildContext, text);
			}
			return Expression.Block(this.CreateNewBuildupSequence(buildContext, selectedConstructor, text));
		}

		// Token: 0x0600015D RID: 349 RVA: 0x000049B6 File Offset: 0x00002BB6
		private static bool IsInvalidConstructor(SelectedConstructor selectedConstructor)
		{
			return selectedConstructor.Constructor.GetParameters().Any<ParameterInfo>((ParameterInfo pi) => pi.ParameterType.IsByRef);
		}

		// Token: 0x0600015E RID: 350 RVA: 0x000049E8 File Offset: 0x00002BE8
		private static Expression CreateThrowWithContext(DynamicBuildPlanGenerationContext buildContext, MethodInfo throwMethod)
		{
			return Expression.Call(null, throwMethod, new Expression[] { buildContext.ContextParameter });
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00004A0D File Offset: 0x00002C0D
		private static Expression CreateThrowForNullExistingObjectWithInvalidConstructor(DynamicBuildPlanGenerationContext buildContext, string signature)
		{
			return Expression.Call(null, DynamicMethodConstructorStrategy.ThrowForNullExistingObjectWithInvalidConstructorMethod, buildContext.ContextParameter, Expression.Constant(signature, typeof(string)));
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00004BEC File Offset: 0x00002DEC
		private IEnumerable<Expression> CreateNewBuildupSequence(DynamicBuildPlanGenerationContext buildContext, SelectedConstructor selectedConstructor, string signature)
		{
			IEnumerable<Expression> parameterExpressions = this.BuildConstructionParameterExpressions(buildContext, selectedConstructor, signature);
			Expression.Variable(selectedConstructor.Constructor.DeclaringType, "newItem");
			yield return Expression.Call(null, DynamicMethodConstructorStrategy.SetCurrentOperationToInvokingConstructorMethod, Expression.Constant(signature), buildContext.ContextParameter);
			yield return Expression.Assign(buildContext.GetExistingObjectExpression(), Expression.Convert(Expression.New(selectedConstructor.Constructor, parameterExpressions), typeof(object)));
			yield return buildContext.GetClearCurrentOperationExpression();
			yield break;
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00004E58 File Offset: 0x00003058
		private IEnumerable<Expression> BuildConstructionParameterExpressions(DynamicBuildPlanGenerationContext buildContext, SelectedConstructor selectedConstructor, string constructorSignature)
		{
			int i = 0;
			ParameterInfo[] constructionParameters = selectedConstructor.Constructor.GetParameters();
			foreach (IDependencyResolverPolicy parameterResolver in selectedConstructor.GetParameterResolvers())
			{
				yield return buildContext.CreateParameterExpression(parameterResolver, constructionParameters[i].ParameterType, Expression.Call(null, DynamicMethodConstructorStrategy.SetCurrentOperationToResolvingParameterMethod, Expression.Constant(constructionParameters[i].Name, typeof(string)), Expression.Constant(constructorSignature), buildContext.ContextParameter));
				i++;
			}
			yield break;
		}

		/// <summary>
		/// A helper method used by the generated IL to set up a PerResolveLifetimeManager lifetime manager
		/// if the current object is such.
		/// </summary>
		/// <param name="context">Current build context.</param>
		// Token: 0x06000162 RID: 354 RVA: 0x00004E8C File Offset: 0x0000308C
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation done by Guard class.")]
		public static void SetPerBuildSingleton(IBuilderContext context)
		{
			Guard.ArgumentNotNull(context, "context");
			ILifetimePolicy lifetimePolicy = context.Policies.Get<ILifetimePolicy>(context.BuildKey);
			if (lifetimePolicy is PerResolveLifetimeManager)
			{
				PerResolveLifetimeManager perResolveLifetimeManager = new PerResolveLifetimeManager(context.Existing);
				context.Policies.Set(perResolveLifetimeManager, context.BuildKey);
			}
		}

		/// <summary>
		/// Build up the string that will represent the constructor signature
		/// in any exception message.
		/// </summary>
		/// <param name="constructor"></param>
		/// <returns></returns>
		// Token: 0x06000163 RID: 355 RVA: 0x00004EDC File Offset: 0x000030DC
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation done by Guard class")]
		[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "Strategy should only ever expect constructor method")]
		public static string CreateSignatureString(ConstructorInfo constructor)
		{
			Guard.ArgumentNotNull(constructor, "constructor");
			string fullName = constructor.DeclaringType.FullName;
			ParameterInfo[] parameters = constructor.GetParameters();
			string[] array = new string[parameters.Length];
			for (int i = 0; i < parameters.Length; i++)
			{
				array[i] = string.Format(CultureInfo.CurrentCulture, "{0} {1}", new object[]
				{
					parameters[i].ParameterType.FullName,
					parameters[i].Name
				});
			}
			return string.Format(CultureInfo.CurrentCulture, "{0}({1})", new object[]
			{
				fullName,
				string.Join(", ", array)
			});
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00004F84 File Offset: 0x00003184
		private static void GuardTypeIsNonPrimitive(IBuilderContext context)
		{
			Type type = context.BuildKey.Type;
			if (!type.GetTypeInfo().IsInterface && type == typeof(string))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.TypeIsNotConstructable, new object[] { type.GetTypeInfo().Name }));
			}
		}

		/// <summary>
		/// A helper method used by the generated IL to store the current operation in the build context.
		/// </summary>
		// Token: 0x06000165 RID: 357 RVA: 0x00004FE2 File Offset: 0x000031E2
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation done by Guard class.")]
		public static void SetCurrentOperationToResolvingParameter(string parameterName, string constructorSignature, IBuilderContext context)
		{
			Guard.ArgumentNotNull(context, "context");
			context.CurrentOperation = new ConstructorArgumentResolveOperation(context.BuildKey.Type, constructorSignature, parameterName);
		}

		/// <summary>
		/// A helper method used by the generated IL to store the current operation in the build context.
		/// </summary>
		// Token: 0x06000166 RID: 358 RVA: 0x00005007 File Offset: 0x00003207
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation done by Guard class.")]
		public static void SetCurrentOperationToInvokingConstructor(string constructorSignature, IBuilderContext context)
		{
			Guard.ArgumentNotNull(context, "context");
			context.CurrentOperation = new InvokingConstructorOperation(context.BuildKey.Type, constructorSignature);
		}

		/// <summary>
		/// A helper method used by the generated IL to throw an exception if
		/// no existing object is present, but the user is attempting to build
		/// an interface (usually due to the lack of a type mapping).
		/// </summary>
		/// <param name="context">The <see cref="T:Microsoft.Practices.ObjectBuilder2.IBuilderContext" /> currently being
		/// used for the build of this object.</param>
		// Token: 0x06000167 RID: 359 RVA: 0x0000502C File Offset: 0x0000322C
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation done by Guard class.")]
		public static void ThrowForAttemptingToConstructInterface(IBuilderContext context)
		{
			Guard.ArgumentNotNull(context, "context");
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.CannotConstructInterface, new object[]
			{
				context.BuildKey.Type,
				context.BuildKey
			}));
		}

		/// <summary>
		/// A helper method used by the generated IL to throw an exception if
		/// no existing object is present, but the user is attempting to build
		/// an abstract class (usually due to the lack of a type mapping).
		/// </summary>
		/// <param name="context">The <see cref="T:Microsoft.Practices.ObjectBuilder2.IBuilderContext" /> currently being
		/// used for the build of this object.</param>
		// Token: 0x06000168 RID: 360 RVA: 0x00005078 File Offset: 0x00003278
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation done by Guard class.")]
		public static void ThrowForAttemptingToConstructAbstractClass(IBuilderContext context)
		{
			Guard.ArgumentNotNull(context, "context");
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.CannotConstructAbstractClass, new object[]
			{
				context.BuildKey.Type,
				context.BuildKey
			}));
		}

		/// <summary>
		/// A helper method used by the generated IL to throw an exception if
		/// no existing object is present, but the user is attempting to build
		/// an delegate other than Func{T} or Func{IEnumerable{T}}.
		/// </summary>
		/// <param name="context">The <see cref="T:Microsoft.Practices.ObjectBuilder2.IBuilderContext" /> currently being
		/// used for the build of this object.</param>
		// Token: 0x06000169 RID: 361 RVA: 0x000050C4 File Offset: 0x000032C4
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation done by Guard class.")]
		public static void ThrowForAttemptingToConstructDelegate(IBuilderContext context)
		{
			Guard.ArgumentNotNull(context, "context");
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.CannotConstructDelegate, new object[]
			{
				context.BuildKey.Type,
				context.BuildKey
			}));
		}

		/// <summary>
		/// A helper method used by the generated IL to throw an exception if
		/// a dependency cannot be resolved.
		/// </summary>
		/// <param name="context">The <see cref="T:Microsoft.Practices.ObjectBuilder2.IBuilderContext" /> currently being
		/// used for the build of this object.</param>
		// Token: 0x0600016A RID: 362 RVA: 0x00005110 File Offset: 0x00003310
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation done by Guard class")]
		public static void ThrowForNullExistingObject(IBuilderContext context)
		{
			Guard.ArgumentNotNull(context, "context");
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.NoConstructorFound, new object[] { context.BuildKey.Type.GetTypeInfo().Name }));
		}

		/// <summary>
		/// A helper method used by the generated IL to throw an exception if
		/// a dependency cannot be resolved because of an invalid constructor.
		/// </summary>
		/// <param name="context">The <see cref="T:Microsoft.Practices.ObjectBuilder2.IBuilderContext" /> currently being
		/// used for the build of this object.</param>
		/// <param name="signature">The signature of the invalid constructor.</param>
		// Token: 0x0600016B RID: 363 RVA: 0x0000515C File Offset: 0x0000335C
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation done by Guard class")]
		public static void ThrowForNullExistingObjectWithInvalidConstructor(IBuilderContext context, string signature)
		{
			Guard.ArgumentNotNull(context, "context");
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.SelectedConstructorHasRefParameters, new object[]
			{
				context.BuildKey.Type.GetTypeInfo().Name,
				signature
			}));
		}

		// Token: 0x04000048 RID: 72
		private static readonly MethodInfo ThrowForNullExistingObjectMethod = StaticReflection.GetMethodInfo(() => DynamicMethodConstructorStrategy.ThrowForNullExistingObject(null));

		// Token: 0x04000049 RID: 73
		private static readonly MethodInfo ThrowForNullExistingObjectWithInvalidConstructorMethod = StaticReflection.GetMethodInfo(() => DynamicMethodConstructorStrategy.ThrowForNullExistingObjectWithInvalidConstructor(null, null));

		// Token: 0x0400004A RID: 74
		private static readonly MethodInfo ThrowForAttemptingToConstructInterfaceMethod = StaticReflection.GetMethodInfo(() => DynamicMethodConstructorStrategy.ThrowForAttemptingToConstructInterface(null));

		// Token: 0x0400004B RID: 75
		private static readonly MethodInfo ThrowForAttemptingToConstructAbstractClassMethod = StaticReflection.GetMethodInfo(() => DynamicMethodConstructorStrategy.ThrowForAttemptingToConstructAbstractClass(null));

		// Token: 0x0400004C RID: 76
		private static readonly MethodInfo ThrowForAttemptingToConstructDelegateMethod = StaticReflection.GetMethodInfo(() => DynamicMethodConstructorStrategy.ThrowForAttemptingToConstructDelegate(null));

		// Token: 0x0400004D RID: 77
		private static readonly MethodInfo SetCurrentOperationToResolvingParameterMethod = StaticReflection.GetMethodInfo(() => DynamicMethodConstructorStrategy.SetCurrentOperationToResolvingParameter(null, null, null));

		// Token: 0x0400004E RID: 78
		private static readonly MethodInfo SetCurrentOperationToInvokingConstructorMethod = StaticReflection.GetMethodInfo(() => DynamicMethodConstructorStrategy.SetCurrentOperationToInvokingConstructor(null, null));

		// Token: 0x0400004F RID: 79
		private static readonly MethodInfo SetPerBuildSingletonMethod = StaticReflection.GetMethodInfo(() => DynamicMethodConstructorStrategy.SetPerBuildSingleton(null));
	}
}
