using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;

namespace Hangfire.Common
{
	// Token: 0x020000F2 RID: 242
	internal static class ReflectedAttributeCache
	{
		// Token: 0x06000667 RID: 1639 RVA: 0x0001614C File Offset: 0x0001434C
		public static ICollection<JobFilterAttribute> GetTypeFilterAttributes(Type type)
		{
			return ReflectedAttributeCache.GetAttributes<TypeInfo, JobFilterAttribute>(ReflectedAttributeCache.TypeFilterAttributeCache, type.GetTypeInfo());
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x00016160 File Offset: 0x00014360
		public static ICollection<JobFilterAttribute> GetMethodFilterAttributes(MethodInfo methodInfo)
		{
			return ReflectedAttributeCache.GetAttributes<MethodInfo, JobFilterAttribute>(ReflectedAttributeCache.MethodFilterAttributeCache, methodInfo);
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x00016170 File Offset: 0x00014370
		private static ReadOnlyCollection<TAttribute> GetAttributes<TMemberInfo, TAttribute>(ConcurrentDictionary<TMemberInfo, ReadOnlyCollection<TAttribute>> lookup, TMemberInfo memberInfo) where TMemberInfo : MemberInfo where TAttribute : Attribute
		{
			return lookup.GetOrAdd(memberInfo, (TMemberInfo mi) => new ReadOnlyCollection<TAttribute>((TAttribute[])memberInfo.GetCustomAttributes(typeof(TAttribute), true)));
		}

		// Token: 0x04000207 RID: 519
		private static readonly ConcurrentDictionary<TypeInfo, ReadOnlyCollection<JobFilterAttribute>> TypeFilterAttributeCache = new ConcurrentDictionary<TypeInfo, ReadOnlyCollection<JobFilterAttribute>>();

		// Token: 0x04000208 RID: 520
		private static readonly ConcurrentDictionary<MethodInfo, ReadOnlyCollection<JobFilterAttribute>> MethodFilterAttributeCache = new ConcurrentDictionary<MethodInfo, ReadOnlyCollection<JobFilterAttribute>>();
	}
}
