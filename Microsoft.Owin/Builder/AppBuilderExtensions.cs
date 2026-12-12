using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Owin;

namespace Microsoft.Owin.Builder
{
	/// <summary>
	/// Extension methods for IAppBuilder.
	/// </summary>
	// Token: 0x02000043 RID: 67
	public static class AppBuilderExtensions
	{
		/// <summary>
		/// The Build is called at the point when all of the middleware should be chained
		/// together. May be called to build pipeline branches.
		/// </summary>
		/// <param name="builder"></param>
		/// <returns>The request processing entry point for this section of the pipeline.</returns>
		// Token: 0x060001F4 RID: 500 RVA: 0x00006C89 File Offset: 0x00004E89
		public static Func<IDictionary<string, object>, Task> Build(this IAppBuilder builder)
		{
			return builder.Build<Func<IDictionary<string, object>, Task>>();
		}

		/// <summary>
		/// The Build is called at the point when all of the middleware should be chained
		/// together. May be called to build pipeline branches.
		/// </summary>
		/// <typeparam name="TApp">The application signature.</typeparam>
		/// <param name="builder"></param>
		/// <returns>The request processing entry point for this section of the pipeline.</returns>
		// Token: 0x060001F5 RID: 501 RVA: 0x00006C91 File Offset: 0x00004E91
		public static TApp Build<TApp>(this IAppBuilder builder)
		{
			if (builder == null)
			{
				throw new ArgumentNullException("builder");
			}
			return (TApp)((object)builder.Build(typeof(TApp)));
		}

		/// <summary>
		/// Adds converters for adapting between disparate application signatures.
		/// </summary>
		/// <param name="builder"></param>
		/// <param name="conversion"></param>
		// Token: 0x060001F6 RID: 502 RVA: 0x00006CB8 File Offset: 0x00004EB8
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

		/// <summary>
		/// Adds converters for adapting between disparate application signatures.
		/// </summary>
		/// <typeparam name="T1"></typeparam>
		/// <typeparam name="T2"></typeparam>
		/// <param name="builder"></param>
		/// <param name="conversion"></param>
		// Token: 0x060001F7 RID: 503 RVA: 0x00006D0E File Offset: 0x00004F0E
		public static void AddSignatureConversion<T1, T2>(this IAppBuilder builder, Func<T1, T2> conversion)
		{
			builder.AddSignatureConversion(conversion);
		}
	}
}
