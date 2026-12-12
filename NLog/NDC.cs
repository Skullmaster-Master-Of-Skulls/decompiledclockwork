using System;

namespace NLog
{
	/// <summary>
	/// Nested Diagnostics Context - for log4net compatibility.
	/// </summary>
	// Token: 0x0200013E RID: 318
	[Obsolete("Use NestedDiagnosticsContext")]
	public static class NDC
	{
		/// <summary>
		/// Gets the top NDC message but doesn't remove it.
		/// </summary>
		/// <returns>The top message. .</returns>
		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000B33 RID: 2867 RVA: 0x00019B6C File Offset: 0x00017D6C
		public static string TopMessage
		{
			get
			{
				return NestedDiagnosticsContext.TopMessage;
			}
		}

		/// <summary>
		/// Gets the top NDC object but doesn't remove it.
		/// </summary>
		/// <returns>The object from the top of the NDC stack, if defined; otherwise <c>null</c>.</returns>
		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000B34 RID: 2868 RVA: 0x00019B73 File Offset: 0x00017D73
		public static object TopObject
		{
			get
			{
				return NestedDiagnosticsContext.TopObject;
			}
		}

		/// <summary>
		/// Pushes the specified text on current thread NDC.
		/// </summary>
		/// <param name="text">The text to be pushed.</param>
		/// <returns>An instance of the object that implements IDisposable that returns the stack to the previous level when IDisposable.Dispose() is called. To be used with C# using() statement.</returns>
		// Token: 0x06000B35 RID: 2869 RVA: 0x00019B7A File Offset: 0x00017D7A
		public static IDisposable Push(string text)
		{
			return NestedDiagnosticsContext.Push(text);
		}

		/// <summary>
		/// Pops the top message off the NDC stack.
		/// </summary>
		/// <returns>The top message which is no longer on the stack.</returns>
		// Token: 0x06000B36 RID: 2870 RVA: 0x00019B82 File Offset: 0x00017D82
		public static string Pop()
		{
			return NestedDiagnosticsContext.Pop();
		}

		/// <summary>
		/// Pops the top object off the NDC stack. The object is removed from the stack.
		/// </summary>
		/// <returns>The top object from the NDC stack, if defined; otherwise <c>null</c>.</returns>
		// Token: 0x06000B37 RID: 2871 RVA: 0x00019B89 File Offset: 0x00017D89
		public static object PopObject()
		{
			return NestedDiagnosticsContext.PopObject();
		}

		/// <summary>
		/// Clears current thread NDC stack.
		/// </summary>
		// Token: 0x06000B38 RID: 2872 RVA: 0x00019B90 File Offset: 0x00017D90
		public static void Clear()
		{
			NestedDiagnosticsContext.Clear();
		}

		/// <summary>
		/// Gets all messages on the stack.
		/// </summary>
		/// <returns>Array of strings on the stack.</returns>
		// Token: 0x06000B39 RID: 2873 RVA: 0x00019B97 File Offset: 0x00017D97
		public static string[] GetAllMessages()
		{
			return NestedDiagnosticsContext.GetAllMessages();
		}

		/// <summary>
		/// Gets all objects on the NDC stack. The objects are not removed from the stack.
		/// </summary>
		/// <returns>Array of objects on the stack.</returns>
		// Token: 0x06000B3A RID: 2874 RVA: 0x00019B9E File Offset: 0x00017D9E
		public static object[] GetAllObjects()
		{
			return NestedDiagnosticsContext.GetAllObjects();
		}
	}
}
