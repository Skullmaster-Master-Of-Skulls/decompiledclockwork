using System;
using System.ComponentModel;

namespace System.Diagnostics
{
	/// <summary>Provides extension methods for the <see cref="T:System.Diagnostics.StackFrame" /> class, which represents a function call on the call stack for the current thread.</summary>
	// Token: 0x020004BA RID: 1210
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class StackFrameExtensions
	{
		/// <summary>Indicates whether the native image is available for the specified stack frame.</summary>
		/// <param name="stackFrame">A stack frame.</param>
		/// <returns>
		///   <see langword="true" /> if a native image is available for this stack frame; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002D38 RID: 11576 RVA: 0x000CBCA4 File Offset: 0x000C9EA4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static bool HasNativeImage(this StackFrame stackFrame)
		{
			return stackFrame.GetNativeImageBase() != IntPtr.Zero;
		}

		/// <summary>Indicates whether information about the method in which the specified frame is executing is available.</summary>
		/// <param name="stackFrame">A stack frame.</param>
		/// <returns>
		///   <see langword="true" /> if information about the method in which the current frame is executing is available; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002D39 RID: 11577 RVA: 0x000CBCB6 File Offset: 0x000C9EB6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static bool HasMethod(this StackFrame stackFrame)
		{
			return stackFrame.GetMethod() != null;
		}

		/// <summary>Indicates whether an offset from the start of the IL code for the method that is executing is available.</summary>
		/// <param name="stackFrame">A stack frame.</param>
		/// <returns>
		///   <see langword="true" /> if the offset is available; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002D3A RID: 11578 RVA: 0x000CBCC4 File Offset: 0x000C9EC4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static bool HasILOffset(this StackFrame stackFrame)
		{
			return stackFrame.GetILOffset() != -1;
		}

		/// <summary>Indicates whether the file that contains the code that the specified stack frame is executing is available.</summary>
		/// <param name="stackFrame">A stack frame.</param>
		/// <returns>
		///   <see langword="true" /> if the code that the specified stack frame is executing is available; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002D3B RID: 11579 RVA: 0x000CBCD2 File Offset: 0x000C9ED2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static bool HasSource(this StackFrame stackFrame)
		{
			return stackFrame.GetFileName() != null;
		}

		/// <summary>Gets an interface pointer to the start of the native code for the method that is being executed.</summary>
		/// <param name="stackFrame">A stack frame.</param>
		/// <returns>An interface pointer to the start of the native code for the method that is being executed or <see cref="F:System.IntPtr.Zero" /> if you're targeting the .NET Framework.</returns>
		// Token: 0x06002D3C RID: 11580 RVA: 0x000CBCDD File Offset: 0x000C9EDD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static IntPtr GetNativeIP(this StackFrame stackFrame)
		{
			return IntPtr.Zero;
		}

		/// <summary>Returns a pointer to the base address of the native image that this stack frame is executing.</summary>
		/// <param name="stackFrame">A stack frame.</param>
		/// <returns>A pointer to the base address of the native image or <see cref="F:System.IntPtr.Zero" /> if you're targeting the .NET Framework.</returns>
		// Token: 0x06002D3D RID: 11581 RVA: 0x000CBCE4 File Offset: 0x000C9EE4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static IntPtr GetNativeImageBase(this StackFrame stackFrame)
		{
			return IntPtr.Zero;
		}
	}
}
