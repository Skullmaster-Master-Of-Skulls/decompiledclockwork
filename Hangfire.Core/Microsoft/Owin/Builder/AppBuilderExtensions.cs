using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Owin;

namespace Microsoft.Owin.Builder
{
	// Token: 0x0200016D RID: 365
	internal static class AppBuilderExtensions
	{
		// Token: 0x06000A35 RID: 2613 RVA: 0x00020AD0 File Offset: 0x0001ECD0
		public static Func<IDictionary<string, object>, Task> Build(this IAppBuilder builder)
		{
			return builder.Build<Func<IDictionary<string, object>, Task>>();
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x00020AD8 File Offset: 0x0001ECD8
		public static TApp Build<TApp>(this IAppBuilder builder)
		{
			if (builder == null)
			{
				throw new ArgumentNullException("builder");
			}
			return (TApp)((object)builder.Build(typeof(TApp)));
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x00020B00 File Offset: 0x0001ED00
		public static void AddSignatureConversion(this IAppBuilder builder, Delegate conversion)
		{
			if (builder == null)
			{
				throw new ArgumentNullException("builder");
			}
			object obj;
			if (builder.Properties.TryGetValue("builder.AddSignatureConversion", out obj))
			{
				Action<Delegate> action = obj as Action<Delegate>;
				if (action != null)
				{
					action(conversion);
					return;
				}
			}
			throw new MissingMethodException(builder.GetType().FullName, "AddSignatureConversion");
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x00020B64 File Offset: 0x0001ED64
		public static void AddSignatureConversion<T1, T2>(this IAppBuilder builder, Func<T1, T2> conversion)
		{
			builder.AddSignatureConversion(conversion);
		}
	}
}
