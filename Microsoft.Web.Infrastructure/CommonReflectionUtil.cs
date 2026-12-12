using System;
using System.Reflection;
using System.Reflection.Emit;
using System.Security;
using System.Security.Permissions;

namespace Microsoft.Web.Infrastructure
{
	// Token: 0x02000002 RID: 2
	[SecurityCritical]
	internal static class CommonReflectionUtil
	{
		// Token: 0x06000002 RID: 2 RVA: 0x000020E2 File Offset: 0x000002E2
		public static void Assert(bool b)
		{
			if (!b)
			{
				throw new PlatformNotSupportedException();
			}
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020F0 File Offset: 0x000002F0
		public static ConstructorInfo FindConstructor(Type type, bool isStatic, Type[] argumentTypes)
		{
			ConstructorInfo constructor = type.GetConstructor(CommonReflectionUtil.GetBindingFlags(isStatic), null, argumentTypes, null);
			CommonReflectionUtil.Assert(constructor != null);
			return constructor;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000211C File Offset: 0x0000031C
		public static FieldInfo FindField(Type containingType, string fieldName, bool isStatic, Type fieldType)
		{
			FieldInfo field = containingType.GetField(fieldName, CommonReflectionUtil.GetBindingFlags(isStatic));
			CommonReflectionUtil.Assert(field.FieldType == fieldType);
			return field;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000214C File Offset: 0x0000034C
		public static MethodInfo FindMethod(Type containingType, string methodName, bool isStatic, Type[] argumentTypes, Type returnType)
		{
			MethodInfo method = containingType.GetMethod(methodName, CommonReflectionUtil.GetBindingFlags(isStatic), null, argumentTypes, null);
			CommonReflectionUtil.Assert(method.ReturnType == returnType);
			return method;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x0000217D File Offset: 0x0000037D
		private static BindingFlags GetBindingFlags(bool isStatic)
		{
			return (isStatic ? BindingFlags.Static : BindingFlags.Instance) | BindingFlags.NonPublic | BindingFlags.Public;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000218C File Offset: 0x0000038C
		public static T MakeDelegate<T>(MethodInfo method) where T : class
		{
			return CommonReflectionUtil.MakeDelegate<T>(null, method);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002195 File Offset: 0x00000395
		public static T MakeDelegate<T>(object target, MethodInfo method) where T : class
		{
			return CommonReflectionUtil.MakeDelegate(typeof(T), target, method) as T;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000021B2 File Offset: 0x000003B2
		[ReflectionPermission(SecurityAction.Assert, MemberAccess = true)]
		public static Delegate MakeDelegate(Type delegateType, object target, MethodInfo method)
		{
			return Delegate.CreateDelegate(delegateType, target, method);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000021BC File Offset: 0x000003BC
		[ReflectionPermission(SecurityAction.Assert, MemberAccess = true)]
		public static object ReadField(FieldInfo fieldInfo, object target)
		{
			return fieldInfo.GetValue(target);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000021C5 File Offset: 0x000003C5
		[ReflectionPermission(SecurityAction.Assert, MemberAccess = true)]
		public static void WriteField(FieldInfo fieldInfo, object target, object value)
		{
			fieldInfo.SetValue(target, value);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000021D0 File Offset: 0x000003D0
		[ReflectionPermission(SecurityAction.Assert, MemberAccess = true)]
		public static Func<TInstance, TDelegate> MakeFastCreateDelegate<TInstance, TDelegate>(MethodInfo methodInfo) where TInstance : class where TDelegate : class
		{
			string text = "FastCreateDelegate_" + methodInfo.Name;
			Type typeFromHandle = typeof(TDelegate);
			Type[] array = new Type[] { typeof(TInstance) };
			bool flag = true;
			DynamicMethod dynamicMethod = new DynamicMethod(text, typeFromHandle, array, flag);
			ConstructorInfo constructor = typeof(TDelegate).GetConstructor(new Type[]
			{
				typeof(object),
				typeof(IntPtr)
			});
			ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
			ilgenerator.Emit(OpCodes.Ldarg_0);
			ilgenerator.Emit(OpCodes.Dup);
			ilgenerator.Emit(OpCodes.Ldvirtftn, methodInfo);
			ilgenerator.Emit(OpCodes.Newobj, constructor);
			ilgenerator.Emit(OpCodes.Ret);
			return (Func<TInstance, TDelegate>)dynamicMethod.CreateDelegate(typeof(Func<TInstance, TDelegate>));
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000022B0 File Offset: 0x000004B0
		[ReflectionPermission(SecurityAction.Assert, MemberAccess = true)]
		public static TDelegate BindMethodToDelegate<TDelegate>(MethodInfo methodInfo) where TDelegate : class
		{
			Type[] array;
			Type type;
			CommonReflectionUtil.ExtractDelegateSignature(typeof(TDelegate), out array, out type);
			string text = "BindMethodToDelegate_" + methodInfo.Name;
			Type type2 = type;
			Type[] array2 = array;
			bool flag = true;
			DynamicMethod dynamicMethod = new DynamicMethod(text, type2, array2, flag);
			ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
			for (int i = 0; i < array.Length; i++)
			{
				ilgenerator.Emit(OpCodes.Ldarg, (short)i);
			}
			ilgenerator.Emit(OpCodes.Callvirt, methodInfo);
			ilgenerator.Emit(OpCodes.Ret);
			return dynamicMethod.CreateDelegate(typeof(TDelegate)) as TDelegate;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002354 File Offset: 0x00000554
		[ReflectionPermission(SecurityAction.Assert, MemberAccess = true)]
		public static TDelegate MakeFastNewObject<TDelegate>(Type type) where TDelegate : class
		{
			Type[] array;
			Type type2;
			CommonReflectionUtil.ExtractDelegateSignature(typeof(TDelegate), out array, out type2);
			bool flag = false;
			Type[] array2 = array;
			ConstructorInfo constructorInfo = CommonReflectionUtil.FindConstructor(type, flag, array2);
			string text = "MakeFastNewObject_" + type.Name;
			Type type3 = type2;
			Type[] array3 = array;
			bool flag2 = true;
			DynamicMethod dynamicMethod = new DynamicMethod(text, type3, array3, flag2);
			ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
			for (int i = 0; i < array.Length; i++)
			{
				ilgenerator.Emit(OpCodes.Ldarg, (short)i);
			}
			ilgenerator.Emit(OpCodes.Newobj, constructorInfo);
			ilgenerator.Emit(OpCodes.Ret);
			return dynamicMethod.CreateDelegate(typeof(TDelegate)) as TDelegate;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002410 File Offset: 0x00000610
		private static void ExtractDelegateSignature(Type delegateType, out Type[] argumentTypes, out Type returnType)
		{
			MethodInfo method = delegateType.GetMethod("Invoke", BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
			argumentTypes = Array.ConvertAll<ParameterInfo, Type>(method.GetParameters(), (ParameterInfo pInfo) => pInfo.ParameterType);
			returnType = method.ReturnType;
		}
	}
}
