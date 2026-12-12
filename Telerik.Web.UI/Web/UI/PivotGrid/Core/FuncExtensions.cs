using System;
using System.Reflection;

namespace Telerik.Web.UI.PivotGrid.Core
{
	/// <summary>
	/// Holds extension methods for function delegates.
	/// </summary>
	// Token: 0x02000CE0 RID: 3296
	internal static class FuncExtensions
	{
		// Token: 0x17002768 RID: 10088
		// (get) Token: 0x06007B2C RID: 31532 RVA: 0x001C46BC File Offset: 0x001C28BC
		// (set) Token: 0x06007B2D RID: 31533 RVA: 0x001C46C3 File Offset: 0x001C28C3
		public static MethodInfo ToUntypedFuncMethod { get; private set; } = typeof(FuncExtensions).GetMethod("ToUntypedFunc");

		// Token: 0x17002769 RID: 10089
		// (get) Token: 0x06007B2E RID: 31534 RVA: 0x001C46CB File Offset: 0x001C28CB
		// (set) Token: 0x06007B2F RID: 31535 RVA: 0x001C46D2 File Offset: 0x001C28D2
		public static MethodInfo ToUntypedTwoParameterFuncMethod { get; private set; } = typeof(FuncExtensions).GetMethod("ToUntypedTwoParameterFunc");

		// Token: 0x1700276A RID: 10090
		// (get) Token: 0x06007B30 RID: 31536 RVA: 0x001C46DA File Offset: 0x001C28DA
		// (set) Token: 0x06007B31 RID: 31537 RVA: 0x001C46E1 File Offset: 0x001C28E1
		public static MethodInfo ToUntypedBooleanFuncMethod { get; private set; } = typeof(FuncExtensions).GetMethod("ToUntypedBooleanFunc");

		/// <summary>
		/// Converts the given function to untyped one.
		/// </summary>
		/// <typeparam name="T">The type of the parameter of the function.</typeparam>
		/// <typeparam name="TResult">The type of the return value of the function.</typeparam>
		/// <param name="func">The function that will be converted.</param>
		/// <returns>Untyped function for the given <paramref name="func" />.</returns>
		// Token: 0x06007B32 RID: 31538 RVA: 0x001C470C File Offset: 0x001C290C
		public static Func<object, object> ToUntypedFunc<T, TResult>(Func<T, TResult> func)
		{
			return (object item) => func((T)((object)item));
		}

		/// <summary>
		/// Converts the given function to untyped one.
		/// </summary>
		/// <typeparam name="T1">The type of the first parameter of the function.</typeparam>
		/// <typeparam name="T2">The type of the second parameter of the function.</typeparam>
		/// <typeparam name="TResult">The type of the return value of the function.</typeparam>
		/// <param name="func">The function that will be converted.</param>
		/// <returns>Untyped function for the given <paramref name="func" />.</returns>
		// Token: 0x06007B33 RID: 31539 RVA: 0x001C4758 File Offset: 0x001C2958
		public static Func<object, object, object> ToUntypedTwoParameterFunc<T1, T2, TResult>(Func<T1, T2, TResult> func)
		{
			return (object t1, object t2) => func((T1)((object)t1), (T2)((object)t2));
		}

		/// <summary>
		/// Converts the given function to untyped one.
		/// </summary>
		/// <param name="func">The function.</param>
		/// <returns></returns>
		// Token: 0x06007B34 RID: 31540 RVA: 0x001C479C File Offset: 0x001C299C
		public static Func<object, bool> ToUntypedBooleanFunc<T>(Func<T, bool> func)
		{
			return (object item) => func((T)((object)item));
		}

		/// <summary>
		/// Converts the given function to an untyped one that has a strongly-typed return value.
		/// </summary>
		/// <typeparam name="T">The type of the parameter of the function.</typeparam>
		/// <typeparam name="TResult">The type of the return value of the function.</typeparam>
		/// <param name="func">The function that will be converted.</param>
		/// <returns>Untyped function with a strongly-typed return value for the given <paramref name="func" />.</returns>
		// Token: 0x06007B35 RID: 31541 RVA: 0x001C47E0 File Offset: 0x001C29E0
		public static Func<object, TResult> ToTypedResultFunc<T, TResult>(Func<T, TResult> func)
		{
			return (object item) => func((T)((object)item));
		}
	}
}
