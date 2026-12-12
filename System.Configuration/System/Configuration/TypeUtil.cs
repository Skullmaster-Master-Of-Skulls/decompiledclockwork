using System;
using System.Configuration.Internal;
using System.Reflection;
using System.Reflection.Emit;
using System.Security;
using System.Security.Permissions;
using System.Web;

namespace System.Configuration
{
	// Token: 0x0200009C RID: 156
	internal static class TypeUtil
	{
		// Token: 0x0600061C RID: 1564 RVA: 0x0001D030 File Offset: 0x0001B230
		private static Type GetLegacyType(string typeString)
		{
			Type type = null;
			try
			{
				Assembly assembly = typeof(ConfigurationException).Assembly;
				type = assembly.GetType(typeString, false);
			}
			catch
			{
			}
			return type;
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x0001D070 File Offset: 0x0001B270
		private static Type GetTypeImpl(string typeString, bool throwOnError)
		{
			Type type = null;
			Exception ex = null;
			try
			{
				type = Type.GetType(typeString, throwOnError);
			}
			catch (Exception ex2)
			{
				ex = ex2;
			}
			if (type == null)
			{
				type = TypeUtil.GetLegacyType(typeString);
				if (type == null && ex != null)
				{
					throw ex;
				}
			}
			return type;
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x0001D0C0 File Offset: 0x0001B2C0
		internal static Type GetTypeWithReflectionPermission(IInternalConfigHost host, string typeString, bool throwOnError)
		{
			Type type = null;
			Exception ex = null;
			try
			{
				type = host.GetConfigType(typeString, throwOnError);
			}
			catch (Exception ex2)
			{
				ex = ex2;
			}
			if (type == null)
			{
				type = TypeUtil.GetLegacyType(typeString);
				if (type == null && ex != null)
				{
					throw ex;
				}
			}
			return type;
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x0001D110 File Offset: 0x0001B310
		internal static Type GetTypeWithReflectionPermission(string typeString, bool throwOnError)
		{
			return TypeUtil.GetTypeImpl(typeString, throwOnError);
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x0001D119 File Offset: 0x0001B319
		internal static T CreateInstance<T>(string typeString)
		{
			return TypeUtil.CreateInstanceRestricted<T>(null, typeString);
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x0001D124 File Offset: 0x0001B324
		internal static T CreateInstanceRestricted<T>(Type callingType, string typeString)
		{
			Type typeImpl = TypeUtil.GetTypeImpl(typeString, true);
			TypeUtil.VerifyAssignableType(typeof(T), typeImpl, true);
			return (T)((object)TypeUtil.CreateInstanceRestricted(callingType, typeImpl));
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x0001D158 File Offset: 0x0001B358
		[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
		internal static object CreateInstanceWithReflectionPermission(Type type)
		{
			return Activator.CreateInstance(type, true);
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x0001D170 File Offset: 0x0001B370
		internal static object CreateInstanceRestricted(Type callingType, Type targetType)
		{
			if (TypeUtil.CallerHasMemberAccessOrAspNetPermission())
			{
				return TypeUtil.CreateInstanceWithReflectionPermission(targetType);
			}
			DynamicMethod dynamicMethod = TypeUtil.CreateDynamicMethod(callingType, typeof(object), new Type[] { typeof(Type) });
			ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
			ilgenerator.Emit(OpCodes.Ldarg_0);
			ilgenerator.Emit(OpCodes.Ldc_I4_1);
			ilgenerator.Emit(OpCodes.Call, typeof(Activator).GetMethod("CreateInstance", new Type[]
			{
				typeof(Type),
				typeof(bool)
			}));
			TypeUtil.PreventTailCall(ilgenerator);
			ilgenerator.Emit(OpCodes.Ret);
			Func<Type, object> func = (Func<Type, object>)dynamicMethod.CreateDelegate(typeof(Func<Type, object>));
			return func(targetType);
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x0001D23C File Offset: 0x0001B43C
		internal static Delegate CreateDelegateRestricted(Type callingType, Type delegateType, MethodInfo targetMethod)
		{
			if (TypeUtil.CallerHasMemberAccessOrAspNetPermission())
			{
				return Delegate.CreateDelegate(delegateType, targetMethod);
			}
			DynamicMethod dynamicMethod = TypeUtil.CreateDynamicMethod(callingType, typeof(Delegate), new Type[]
			{
				typeof(Type),
				typeof(MethodInfo)
			});
			ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
			ilgenerator.Emit(OpCodes.Ldarg_0);
			ilgenerator.Emit(OpCodes.Ldarg_1);
			ilgenerator.Emit(OpCodes.Call, typeof(Delegate).GetMethod("CreateDelegate", new Type[]
			{
				typeof(Type),
				typeof(MethodInfo)
			}));
			TypeUtil.PreventTailCall(ilgenerator);
			ilgenerator.Emit(OpCodes.Ret);
			Func<Type, MethodInfo, Delegate> func = (Func<Type, MethodInfo, Delegate>)dynamicMethod.CreateDelegate(typeof(Func<Type, MethodInfo, Delegate>));
			return func(delegateType, targetMethod);
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x0001D314 File Offset: 0x0001B514
		private static DynamicMethod CreateDynamicMethod(Type owner, Type returnType, Type[] parameterTypes)
		{
			if (owner != null)
			{
				return TypeUtil.CreateDynamicMethodWithUnrestrictedPermission(owner, returnType, parameterTypes);
			}
			return new DynamicMethod("temp-dynamic-method", returnType, parameterTypes);
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x0001D334 File Offset: 0x0001B534
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		private static DynamicMethod CreateDynamicMethodWithUnrestrictedPermission(Type owner, Type returnType, Type[] parameterTypes)
		{
			return new DynamicMethod("temp-dynamic-method", returnType, parameterTypes, owner);
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x0001D343 File Offset: 0x0001B543
		private static void PreventTailCall(ILGenerator ilGen)
		{
			ilGen.Emit(OpCodes.Volatile);
			ilGen.Emit(OpCodes.Ldsfld, typeof(string).GetField("Empty"));
			ilGen.Emit(OpCodes.Pop);
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x0001D37C File Offset: 0x0001B57C
		internal static ConstructorInfo GetConstructorWithReflectionPermission(Type type, Type baseType, bool throwOnError)
		{
			type = TypeUtil.VerifyAssignableType(baseType, type, throwOnError);
			if (type == null)
			{
				return null;
			}
			BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
			ConstructorInfo constructor = type.GetConstructor(bindingFlags, null, CallingConventions.HasThis, Type.EmptyTypes, null);
			if (constructor == null && throwOnError)
			{
				throw new TypeLoadException(SR.GetString("TypeNotPublic", new object[] { type.AssemblyQualifiedName }));
			}
			return constructor;
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x0001D3DD File Offset: 0x0001B5DD
		[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
		internal static object InvokeCtorWithReflectionPermission(ConstructorInfo ctor)
		{
			return ctor.Invoke(null);
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x0001D3E8 File Offset: 0x0001B5E8
		internal static bool IsTypeFromTrustedAssemblyWithoutAptca(Type type)
		{
			Assembly assembly = type.Assembly;
			return assembly.GlobalAssemblyCache && !TypeUtil.HasAptcaBit(assembly);
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x0001D40F File Offset: 0x0001B60F
		internal static Type VerifyAssignableType(Type baseType, Type type, bool throwOnError)
		{
			if (baseType.IsAssignableFrom(type))
			{
				return type;
			}
			if (throwOnError)
			{
				throw new TypeLoadException(SR.GetString("Config_type_doesnt_inherit_from_type", new object[] { type.FullName, baseType.FullName }));
			}
			return null;
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x0001D448 File Offset: 0x0001B648
		private static bool HasAptcaBit(Assembly assembly)
		{
			object[] customAttributes = assembly.GetCustomAttributes(typeof(AllowPartiallyTrustedCallersAttribute), false);
			return customAttributes != null && customAttributes.Length != 0;
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x0001D474 File Offset: 0x0001B674
		internal static bool IsCallerFullTrust
		{
			get
			{
				bool flag = false;
				try
				{
					if (TypeUtil.s_fullTrustPermissionSet == null)
					{
						TypeUtil.s_fullTrustPermissionSet = new PermissionSet(PermissionState.Unrestricted);
					}
					TypeUtil.s_fullTrustPermissionSet.Demand();
					flag = true;
				}
				catch
				{
				}
				return flag;
			}
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x0001D4C0 File Offset: 0x0001B6C0
		private static bool CallerHasMemberAccessOrAspNetPermission()
		{
			try
			{
				TypeUtil.s_memberAccessPermission.Demand();
				return true;
			}
			catch (SecurityException)
			{
			}
			try
			{
				TypeUtil.s_aspNetHostingPermission.Demand();
				return true;
			}
			catch (SecurityException)
			{
			}
			return false;
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x0001D510 File Offset: 0x0001B710
		internal static bool IsTypeAllowedInConfig(Type t)
		{
			if (TypeUtil.IsCallerFullTrust)
			{
				return true;
			}
			Assembly assembly = t.Assembly;
			return !assembly.GlobalAssemblyCache || TypeUtil.HasAptcaBit(assembly);
		}

		// Token: 0x0400035C RID: 860
		private static volatile PermissionSet s_fullTrustPermissionSet;

		// Token: 0x0400035D RID: 861
		private static readonly ReflectionPermission s_memberAccessPermission = new ReflectionPermission(ReflectionPermissionFlag.MemberAccess);

		// Token: 0x0400035E RID: 862
		private static readonly AspNetHostingPermission s_aspNetHostingPermission = new AspNetHostingPermission(AspNetHostingPermissionLevel.Minimal);
	}
}
