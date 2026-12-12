using System;
using System.Diagnostics;

namespace System.ComponentModel.Design
{
	/// <summary>Provides debugging services in a design-time environment.</summary>
	// Token: 0x020001B0 RID: 432
	public interface IComponentDesignerDebugService
	{
		/// <summary>Gets or sets the indent level for debug output.</summary>
		/// <returns>The indent level for debug output.</returns>
		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000FC9 RID: 4041
		// (set) Token: 0x06000FCA RID: 4042
		int IndentLevel { get; set; }

		/// <summary>Gets a collection of trace listeners for monitoring design-time debugging output.</summary>
		/// <returns>A collection of trace listeners</returns>
		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000FCB RID: 4043
		TraceListenerCollection Listeners { get; }

		/// <summary>Asserts on a condition inside a design-time environment.</summary>
		/// <param name="condition">
		///   <see langword="true" /> to prevent <paramref name="message" /> from being displayed; otherwise, <see langword="false" />.</param>
		/// <param name="message">The message to display.</param>
		// Token: 0x06000FCC RID: 4044
		void Assert(bool condition, string message);

		/// <summary>Logs a failure message inside a design-time environment.</summary>
		/// <param name="message">The message to log.</param>
		// Token: 0x06000FCD RID: 4045
		void Fail(string message);

		/// <summary>Logs a debug message inside a design-time environment.</summary>
		/// <param name="message">The message to log.</param>
		/// <param name="category">The category of <paramref name="message" />.</param>
		// Token: 0x06000FCE RID: 4046
		void Trace(string message, string category);
	}
}
