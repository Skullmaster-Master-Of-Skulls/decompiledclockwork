using System;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000066 RID: 102
	internal static class CachedAttributeGetter<T> where T : Attribute
	{
		// Token: 0x060005D6 RID: 1494 RVA: 0x00019138 File Offset: 0x00017338
		public static T GetAttribute(object type)
		{
			return CachedAttributeGetter<T>.TypeAttributeCache.Get(type);
		}

		// Token: 0x04000200 RID: 512
		private static readonly ThreadSafeStore<object, T> TypeAttributeCache = new ThreadSafeStore<object, T>(new Func<object, T>(JsonTypeReflector.GetAttribute<T>));
	}
}
