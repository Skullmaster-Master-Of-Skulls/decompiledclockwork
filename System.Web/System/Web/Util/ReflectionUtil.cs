using System;
using System.Reflection;
using System.Reflection.Emit;
using System.Security.Permissions;

namespace System.Web.Util
{
	// Token: 0x020001D3 RID: 467
	[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
	internal static class ReflectionUtil
	{
		// Token: 0x0600177C RID: 6012 RVA: 0x000497F8 File Offset: 0x000479F8
		public static void Reset<T>(T obj) where T : class
		{
			ReflectionUtil.ResetUtil<T>.ResetFn(obj);
		}

		// Token: 0x02000937 RID: 2359
		private static class ResetUtil<T> where T : class
		{
			// Token: 0x06006956 RID: 26966 RVA: 0x00176E50 File Offset: 0x00175050
			private static Action<T> CreateResetFn()
			{
				Type typeFromHandle = typeof(T);
				DynamicMethod dynamicMethod = ReflectionUtil.ResetUtil<T>.CreateDynamicMethodWithAssert();
				ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
				FieldInfo[] fields = typeFromHandle.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				foreach (FieldInfo fieldInfo in fields)
				{
					if (!fieldInfo.IsInitOnly && !fieldInfo.IsDefined(typeof(DoNotResetAttribute)))
					{
						ilgenerator.Emit(OpCodes.Ldarg_0);
						ilgenerator.Emit(OpCodes.Ldflda, fieldInfo);
						ilgenerator.Emit(OpCodes.Initobj, fieldInfo.FieldType);
					}
				}
				ilgenerator.Emit(OpCodes.Ret);
				return (Action<T>)dynamicMethod.CreateDelegate(typeof(Action<T>));
			}

			// Token: 0x06006957 RID: 26967 RVA: 0x00176F04 File Offset: 0x00175104
			[ReflectionPermission(SecurityAction.Assert, MemberAccess = true)]
			private static DynamicMethod CreateDynamicMethodWithAssert()
			{
				Type typeFromHandle = typeof(T);
				return new DynamicMethod("Reset-" + typeFromHandle.Name, typeof(void), new Type[] { typeFromHandle }, typeFromHandle, true);
			}

			// Token: 0x04003795 RID: 14229
			internal static readonly Action<T> ResetFn = ReflectionUtil.ResetUtil<T>.CreateResetFn();
		}
	}
}
