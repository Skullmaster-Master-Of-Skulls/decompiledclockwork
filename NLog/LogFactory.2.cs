using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace NLog
{
	/// <summary>
	/// Specialized LogFactory that can return instances of custom logger types.
	/// </summary>
	/// <typeparam name="T">The type of the logger to be returned. Must inherit from <see cref="T:NLog.Logger" />.</typeparam>
	// Token: 0x02000121 RID: 289
	public class LogFactory<T> : LogFactory where T : Logger
	{
		/// <summary>
		/// Gets the logger with type <typeparamref name="T" />.
		/// </summary>
		/// <param name="name">The logger name.</param>
		/// <returns>An instance of <typeparamref name="T" />.</returns>
		// Token: 0x0600085E RID: 2142 RVA: 0x000136A7 File Offset: 0x000118A7
		public new T GetLogger(string name)
		{
			return (T)((object)base.GetLogger(name, typeof(T)));
		}

		/// <summary>
		/// Gets a custom logger with the name of the current class and type <typeparamref name="T" />.
		/// </summary>
		/// <returns>An instance of <typeparamref name="T" />.</returns>
		/// <remarks>This is a slow-running method. 
		/// Make sure you're not doing this in a loop.</remarks>
		// Token: 0x0600085F RID: 2143 RVA: 0x000136C0 File Offset: 0x000118C0
		[MethodImpl(MethodImplOptions.NoInlining)]
		public new T GetCurrentClassLogger()
		{
			StackFrame stackFrame = new StackFrame(1, false);
			return this.GetLogger(stackFrame.GetMethod().DeclaringType.FullName);
		}
	}
}
