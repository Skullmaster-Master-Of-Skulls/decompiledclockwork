using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Emit;
using System.Security;
using System.Security.Permissions;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Generates proxy methods for external callers to call internal methods
	/// All lambda_methods are considered external. When these methods need
	/// to access internal resources, a proxy must be used. Otherwise the call
	/// will fail for partial trust scenario.
	/// </summary>
	// Token: 0x02000061 RID: 97
	internal class DynamicProxyMethodGenerator
	{
		/// <summary>
		/// Builds an expression to best call the specified <paramref name="method" />.
		/// </summary>
		/// <param name="method">The original method or constructor</param>
		/// <param name="arguments">The arguments with which to call the method.</param>
		/// <returns>An expression to call the argument method or constructor</returns>
		// Token: 0x0600032D RID: 813 RVA: 0x0000E24C File Offset: 0x0000C44C
		internal Expression GetCallWrapper(MethodBase method, params Expression[] arguments)
		{
			if (!this.ThisAssemblyCanCreateHostedDynamicMethodsWithSkipVisibility())
			{
				return DynamicProxyMethodGenerator.WrapOriginalMethodWithExpression(method, arguments);
			}
			return DynamicProxyMethodGenerator.GetDynamicMethodCallWrapper(method, arguments);
		}

		/// <summary>
		/// Determines whether this assembly has enough permissions to create
		/// <see cref="T:System.Reflection.Emit.DynamicMethod" />s that can be hosted within this assembly
		/// and also skip visibility checks (access modifier checks) in order to call potentially
		/// internal user types (e.g., anonymous types).
		/// </summary>
		/// <returns>True if this assembly has enough permissions. Otherwise, false.</returns>
		// Token: 0x0600032E RID: 814 RVA: 0x0000E265 File Offset: 0x0000C465
		protected virtual bool ThisAssemblyCanCreateHostedDynamicMethodsWithSkipVisibility()
		{
			return typeof(DynamicProxyMethodGenerator).Assembly.IsFullyTrusted;
		}

		/// <summary>
		/// Build a externally visible <see cref="T:System.Reflection.Emit.DynamicMethod" /> to call the argument method.
		/// </summary>
		/// <param name="method">The original method or constructor</param>
		/// <param name="arguments">The arguments with which to call the method.</param>
		/// <returns>An expression to call the argument method or constructor</returns>
		// Token: 0x0600032F RID: 815 RVA: 0x0000E284 File Offset: 0x0000C484
		[SecuritySafeCritical]
		private static Expression GetDynamicMethodCallWrapper(MethodBase method, params Expression[] arguments)
		{
			if (method.DeclaringType == null || method.DeclaringType.Assembly != typeof(DynamicProxyMethodGenerator).Assembly)
			{
				return DynamicProxyMethodGenerator.WrapOriginalMethodWithExpression(method, arguments);
			}
			string text = "_dynamic_" + method.ReflectedType.Name + "_" + method.Name;
			MethodInfo methodInfo = null;
			lock (DynamicProxyMethodGenerator.dynamicProxyMethods)
			{
				DynamicProxyMethodGenerator.dynamicProxyMethods.TryGetValue(method, out methodInfo);
			}
			if (methodInfo != null)
			{
				return Expression.Call(methodInfo, arguments);
			}
			Type[] array = (from p in method.GetParameters()
				select p.ParameterType).ToArray<Type>();
			MethodInfo methodInfo2 = method as MethodInfo;
			DynamicMethod dynamicMethod = DynamicProxyMethodGenerator.CreateDynamicMethod(text, (methodInfo2 == null) ? method.ReflectedType : methodInfo2.ReturnType, array);
			ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
			for (int i = 0; i < array.Length; i++)
			{
				switch (i)
				{
				case 0:
					ilgenerator.Emit(OpCodes.Ldarg_0);
					break;
				case 1:
					ilgenerator.Emit(OpCodes.Ldarg_1);
					break;
				case 2:
					ilgenerator.Emit(OpCodes.Ldarg_2);
					break;
				case 3:
					ilgenerator.Emit(OpCodes.Ldarg_3);
					break;
				default:
					ilgenerator.Emit(OpCodes.Ldarg, i);
					break;
				}
			}
			if (methodInfo2 == null)
			{
				ilgenerator.Emit(OpCodes.Newobj, (ConstructorInfo)method);
			}
			else
			{
				ilgenerator.EmitCall(OpCodes.Call, methodInfo2, null);
			}
			ilgenerator.Emit(OpCodes.Ret);
			lock (DynamicProxyMethodGenerator.dynamicProxyMethods)
			{
				if (!DynamicProxyMethodGenerator.dynamicProxyMethods.ContainsKey(method))
				{
					DynamicProxyMethodGenerator.dynamicProxyMethods.Add(method, dynamicMethod);
				}
			}
			return Expression.Call(dynamicMethod, arguments);
		}

		/// <summary>
		/// Create a new dynamic method
		/// </summary>
		/// <param name="name">the name</param>
		/// <param name="returnType">the return type</param>
		/// <param name="parameterTypes">the parameter types</param>
		/// <returns>a new instance of dynamic method</returns>
		// Token: 0x06000330 RID: 816 RVA: 0x0000E494 File Offset: 0x0000C694
		[SecurityCritical]
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		private static DynamicMethod CreateDynamicMethod(string name, Type returnType, Type[] parameterTypes)
		{
			return new DynamicMethod(name, returnType, parameterTypes, typeof(DynamicProxyMethodGenerator).Module, true);
		}

		/// <summary>
		/// Wraps the specified <see cref="T:System.Reflection.MethodBase" /> in an expression that invokes it.
		/// </summary>
		/// <param name="method">The method to wrap in an expression.</param>
		/// <param name="arguments">The arguments with which to invoke the <paramref name="method" />.</param>
		/// <returns>An expression which invokes the <paramref name="method" /> with the specified <paramref name="arguments" />.</returns>
		// Token: 0x06000331 RID: 817 RVA: 0x0000E4B0 File Offset: 0x0000C6B0
		private static Expression WrapOriginalMethodWithExpression(MethodBase method, Expression[] arguments)
		{
			MethodInfo methodInfo = method as MethodInfo;
			if (methodInfo != null)
			{
				return Expression.Call(methodInfo, arguments);
			}
			return Expression.New((ConstructorInfo)method, arguments);
		}

		/// <summary>
		/// Dynamically generated proxy methods for external callers (lambda_method are external callers)
		/// </summary>
		// Token: 0x04000288 RID: 648
		private static Dictionary<MethodBase, MethodInfo> dynamicProxyMethods = new Dictionary<MethodBase, MethodInfo>(EqualityComparer<MethodBase>.Default);
	}
}
