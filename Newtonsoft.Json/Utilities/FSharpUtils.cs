using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200004E RID: 78
	internal static class FSharpUtils
	{
		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x00015BAF File Offset: 0x00013DAF
		// (set) Token: 0x060004F5 RID: 1269 RVA: 0x00015BB6 File Offset: 0x00013DB6
		public static Assembly FSharpCoreAssembly { get; private set; }

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x00015BBE File Offset: 0x00013DBE
		// (set) Token: 0x060004F7 RID: 1271 RVA: 0x00015BC5 File Offset: 0x00013DC5
		public static MethodCall<object, object> IsUnion { get; private set; }

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060004F8 RID: 1272 RVA: 0x00015BCD File Offset: 0x00013DCD
		// (set) Token: 0x060004F9 RID: 1273 RVA: 0x00015BD4 File Offset: 0x00013DD4
		public static MethodCall<object, object> GetUnionCases { get; private set; }

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060004FA RID: 1274 RVA: 0x00015BDC File Offset: 0x00013DDC
		// (set) Token: 0x060004FB RID: 1275 RVA: 0x00015BE3 File Offset: 0x00013DE3
		public static MethodCall<object, object> PreComputeUnionTagReader { get; private set; }

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060004FC RID: 1276 RVA: 0x00015BEB File Offset: 0x00013DEB
		// (set) Token: 0x060004FD RID: 1277 RVA: 0x00015BF2 File Offset: 0x00013DF2
		public static MethodCall<object, object> PreComputeUnionReader { get; private set; }

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060004FE RID: 1278 RVA: 0x00015BFA File Offset: 0x00013DFA
		// (set) Token: 0x060004FF RID: 1279 RVA: 0x00015C01 File Offset: 0x00013E01
		public static MethodCall<object, object> PreComputeUnionConstructor { get; private set; }

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000500 RID: 1280 RVA: 0x00015C09 File Offset: 0x00013E09
		// (set) Token: 0x06000501 RID: 1281 RVA: 0x00015C10 File Offset: 0x00013E10
		public static Func<object, object> GetUnionCaseInfoDeclaringType { get; private set; }

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000502 RID: 1282 RVA: 0x00015C18 File Offset: 0x00013E18
		// (set) Token: 0x06000503 RID: 1283 RVA: 0x00015C1F File Offset: 0x00013E1F
		public static Func<object, object> GetUnionCaseInfoName { get; private set; }

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000504 RID: 1284 RVA: 0x00015C27 File Offset: 0x00013E27
		// (set) Token: 0x06000505 RID: 1285 RVA: 0x00015C2E File Offset: 0x00013E2E
		public static Func<object, object> GetUnionCaseInfoTag { get; private set; }

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000506 RID: 1286 RVA: 0x00015C36 File Offset: 0x00013E36
		// (set) Token: 0x06000507 RID: 1287 RVA: 0x00015C3D File Offset: 0x00013E3D
		public static MethodCall<object, object> GetUnionCaseInfoFields { get; private set; }

		// Token: 0x06000508 RID: 1288 RVA: 0x00015C48 File Offset: 0x00013E48
		public static void EnsureInitialized(Assembly fsharpCoreAssembly)
		{
			if (!FSharpUtils._initialized)
			{
				object @lock = FSharpUtils.Lock;
				lock (@lock)
				{
					if (!FSharpUtils._initialized)
					{
						FSharpUtils.FSharpCoreAssembly = fsharpCoreAssembly;
						Type type = fsharpCoreAssembly.GetType("Microsoft.FSharp.Reflection.FSharpType");
						MethodInfo methodWithNonPublicFallback = FSharpUtils.GetMethodWithNonPublicFallback(type, "IsUnion", BindingFlags.Static | BindingFlags.Public);
						FSharpUtils.IsUnion = JsonTypeReflector.ReflectionDelegateFactory.CreateMethodCall<object>(methodWithNonPublicFallback);
						MethodInfo methodWithNonPublicFallback2 = FSharpUtils.GetMethodWithNonPublicFallback(type, "GetUnionCases", BindingFlags.Static | BindingFlags.Public);
						FSharpUtils.GetUnionCases = JsonTypeReflector.ReflectionDelegateFactory.CreateMethodCall<object>(methodWithNonPublicFallback2);
						Type type2 = fsharpCoreAssembly.GetType("Microsoft.FSharp.Reflection.FSharpValue");
						FSharpUtils.PreComputeUnionTagReader = FSharpUtils.CreateFSharpFuncCall(type2, "PreComputeUnionTagReader");
						FSharpUtils.PreComputeUnionReader = FSharpUtils.CreateFSharpFuncCall(type2, "PreComputeUnionReader");
						FSharpUtils.PreComputeUnionConstructor = FSharpUtils.CreateFSharpFuncCall(type2, "PreComputeUnionConstructor");
						Type type3 = fsharpCoreAssembly.GetType("Microsoft.FSharp.Reflection.UnionCaseInfo");
						FSharpUtils.GetUnionCaseInfoName = JsonTypeReflector.ReflectionDelegateFactory.CreateGet<object>(type3.GetProperty("Name"));
						FSharpUtils.GetUnionCaseInfoTag = JsonTypeReflector.ReflectionDelegateFactory.CreateGet<object>(type3.GetProperty("Tag"));
						FSharpUtils.GetUnionCaseInfoDeclaringType = JsonTypeReflector.ReflectionDelegateFactory.CreateGet<object>(type3.GetProperty("DeclaringType"));
						FSharpUtils.GetUnionCaseInfoFields = JsonTypeReflector.ReflectionDelegateFactory.CreateMethodCall<object>(type3.GetMethod("GetFields"));
						FSharpUtils._ofSeq = fsharpCoreAssembly.GetType("Microsoft.FSharp.Collections.ListModule").GetMethod("OfSeq");
						FSharpUtils._mapType = fsharpCoreAssembly.GetType("Microsoft.FSharp.Collections.FSharpMap`2");
						Thread.MemoryBarrier();
						FSharpUtils._initialized = true;
					}
				}
			}
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00015DD8 File Offset: 0x00013FD8
		private static MethodInfo GetMethodWithNonPublicFallback(Type type, string methodName, BindingFlags bindingFlags)
		{
			MethodInfo methodInfo = type.GetMethod(methodName, bindingFlags);
			if (methodInfo == null && (bindingFlags & BindingFlags.NonPublic) != BindingFlags.NonPublic)
			{
				methodInfo = type.GetMethod(methodName, bindingFlags | BindingFlags.NonPublic);
			}
			return methodInfo;
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x00015E0C File Offset: 0x0001400C
		private static MethodCall<object, object> CreateFSharpFuncCall(Type type, string methodName)
		{
			MethodInfo methodWithNonPublicFallback = FSharpUtils.GetMethodWithNonPublicFallback(type, methodName, BindingFlags.Static | BindingFlags.Public);
			MethodInfo method = methodWithNonPublicFallback.ReturnType.GetMethod("Invoke", BindingFlags.Instance | BindingFlags.Public);
			MethodCall<object, object> call = JsonTypeReflector.ReflectionDelegateFactory.CreateMethodCall<object>(methodWithNonPublicFallback);
			MethodCall<object, object> invoke = JsonTypeReflector.ReflectionDelegateFactory.CreateMethodCall<object>(method);
			return (object target, object[] args) => new FSharpFunction(call(target, args), invoke);
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x00015E68 File Offset: 0x00014068
		public static ObjectConstructor<object> CreateSeq(Type t)
		{
			MethodInfo methodInfo = FSharpUtils._ofSeq.MakeGenericMethod(new Type[] { t });
			return JsonTypeReflector.ReflectionDelegateFactory.CreateParameterizedConstructor(methodInfo);
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x00015E95 File Offset: 0x00014095
		public static ObjectConstructor<object> CreateMap(Type keyType, Type valueType)
		{
			return (ObjectConstructor<object>)typeof(FSharpUtils).GetMethod("BuildMapCreator").MakeGenericMethod(new Type[] { keyType, valueType }).Invoke(null, null);
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x00015ECC File Offset: 0x000140CC
		public static ObjectConstructor<object> BuildMapCreator<TKey, TValue>()
		{
			ConstructorInfo constructor = FSharpUtils._mapType.MakeGenericType(new Type[]
			{
				typeof(TKey),
				typeof(TValue)
			}).GetConstructor(new Type[] { typeof(IEnumerable<Tuple<TKey, TValue>>) });
			ObjectConstructor<object> ctorDelegate = JsonTypeReflector.ReflectionDelegateFactory.CreateParameterizedConstructor(constructor);
			return delegate(object[] args)
			{
				IEnumerable<Tuple<TKey, TValue>> enumerable = ((IEnumerable<KeyValuePair<TKey, TValue>>)args[0]).Select<KeyValuePair<TKey, TValue>, Tuple<TKey, TValue>>((KeyValuePair<TKey, TValue> kv) => new Tuple<TKey, TValue>(kv.Key, kv.Value));
				return ctorDelegate(new object[] { enumerable });
			};
		}

		// Token: 0x040001B9 RID: 441
		private static readonly object Lock = new object();

		// Token: 0x040001BA RID: 442
		private static bool _initialized;

		// Token: 0x040001BB RID: 443
		private static MethodInfo _ofSeq;

		// Token: 0x040001BC RID: 444
		private static Type _mapType;

		// Token: 0x040001C7 RID: 455
		public const string FSharpSetTypeName = "FSharpSet`1";

		// Token: 0x040001C8 RID: 456
		public const string FSharpListTypeName = "FSharpList`1";

		// Token: 0x040001C9 RID: 457
		public const string FSharpMapTypeName = "FSharpMap`2";
	}
}
