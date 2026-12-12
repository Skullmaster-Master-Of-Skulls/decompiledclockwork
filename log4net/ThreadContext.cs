using System;
using log4net.Util;

namespace log4net
{
	/// <summary>
	/// The log4net Thread Context.
	/// </summary>
	/// <remarks>
	/// <para>
	/// The <c>ThreadContext</c> provides a location for thread specific debugging 
	/// information to be stored.
	/// The <c>ThreadContext</c> properties override any <see cref="T:log4net.GlobalContext" />
	/// properties with the same name.
	/// </para>
	/// <para>
	/// The thread context has a properties map and a stack.
	/// The properties and stack can 
	/// be included in the output of log messages. The <see cref="T:log4net.Layout.PatternLayout" />
	/// supports selecting and outputting these properties.
	/// </para>
	/// <para>
	/// The Thread Context provides a diagnostic context for the current thread. 
	/// This is an instrument for distinguishing interleaved log
	/// output from different sources. Log output is typically interleaved
	/// when a server handles multiple clients near-simultaneously.
	/// </para>
	/// <para>
	/// The Thread Context is managed on a per thread basis.
	/// </para>
	/// </remarks>
	/// <example>Example of using the thread context properties to store a username.
	/// <code lang="C#">
	/// ThreadContext.Properties["user"] = userName;
	/// log.Info("This log message has a ThreadContext Property called 'user'");
	/// </code>
	/// </example>
	/// <example>Example of how to push a message into the context stack
	/// <code lang="C#">
	/// using(ThreadContext.Stacks["NDC"].Push("my context message"))
	/// {
	/// 	log.Info("This log message has a ThreadContext Stack message that includes 'my context message'");
	///
	/// } // at the end of the using block the message is automatically popped 
	/// </code>
	/// </example>
	/// <threadsafety static="true" instance="true" />
	/// <author>Nicko Cadell</author>
	// Token: 0x02000127 RID: 295
	public sealed class ThreadContext
	{
		/// <summary>
		/// Private Constructor. 
		/// </summary>
		/// <remarks>
		/// <para>
		/// Uses a private access modifier to prevent instantiation of this class.
		/// </para>
		/// </remarks>
		// Token: 0x060008AE RID: 2222 RVA: 0x0001A3BB File Offset: 0x000185BB
		private ThreadContext()
		{
		}

		/// <summary>
		/// The thread properties map
		/// </summary>
		/// <value>
		/// The thread properties map
		/// </value>
		/// <remarks>
		/// <para>
		/// The <c>ThreadContext</c> properties override any <see cref="T:log4net.GlobalContext" />
		/// properties with the same name.
		/// </para>
		/// </remarks>
		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060008AF RID: 2223 RVA: 0x0001A3C3 File Offset: 0x000185C3
		public static ThreadContextProperties Properties
		{
			get
			{
				return ThreadContext.s_properties;
			}
		}

		/// <summary>
		/// The thread stacks
		/// </summary>
		/// <value>
		/// stack map
		/// </value>
		/// <remarks>
		/// <para>
		/// The thread local stacks.
		/// </para>
		/// </remarks>
		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x060008B0 RID: 2224 RVA: 0x0001A3CA File Offset: 0x000185CA
		public static ThreadContextStacks Stacks
		{
			get
			{
				return ThreadContext.s_stacks;
			}
		}

		/// <summary>
		/// The thread context properties instance
		/// </summary>
		// Token: 0x0400031B RID: 795
		private static readonly ThreadContextProperties s_properties = new ThreadContextProperties();

		/// <summary>
		/// The thread context stacks instance
		/// </summary>
		// Token: 0x0400031C RID: 796
		private static readonly ThreadContextStacks s_stacks = new ThreadContextStacks(ThreadContext.s_properties);
	}
}
