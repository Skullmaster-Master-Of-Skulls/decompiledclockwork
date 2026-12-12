using System;
using log4net.Util;

namespace log4net
{
	/// <summary>
	/// The log4net Global Context.
	/// </summary>
	/// <remarks>
	/// <para>
	/// The <c>GlobalContext</c> provides a location for global debugging 
	/// information to be stored.
	/// </para>
	/// <para>
	/// The global context has a properties map and these properties can 
	/// be included in the output of log messages. The <see cref="T:log4net.Layout.PatternLayout" />
	/// supports selecting and outputing these properties.
	/// </para>
	/// <para>
	/// By default the <c>log4net:HostName</c> property is set to the name of 
	/// the current machine.
	/// </para>
	/// </remarks>
	/// <example>
	/// <code lang="C#">
	/// GlobalContext.Properties["hostname"] = Environment.MachineName;
	/// </code>
	/// </example>
	/// <threadsafety static="true" instance="true" />
	/// <author>Nicko Cadell</author>
	// Token: 0x02000121 RID: 289
	public sealed class GlobalContext
	{
		/// <summary>
		/// Private Constructor. 
		/// </summary>
		/// <remarks>
		/// Uses a private access modifier to prevent instantiation of this class.
		/// </remarks>
		// Token: 0x0600086D RID: 2157 RVA: 0x00019FBE File Offset: 0x000181BE
		private GlobalContext()
		{
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x00019FC6 File Offset: 0x000181C6
		static GlobalContext()
		{
			GlobalContext.Properties["log4net:HostName"] = SystemInfo.HostName;
		}

		/// <summary>
		/// The global properties map.
		/// </summary>
		/// <value>
		/// The global properties map.
		/// </value>
		/// <remarks>
		/// <para>
		/// The global properties map.
		/// </para>
		/// </remarks>
		// Token: 0x170001CC RID: 460
		// (get) Token: 0x0600086F RID: 2159 RVA: 0x00019FE6 File Offset: 0x000181E6
		public static GlobalContextProperties Properties
		{
			get
			{
				return GlobalContext.s_properties;
			}
		}

		/// <summary>
		/// The global context properties instance
		/// </summary>
		// Token: 0x04000313 RID: 787
		private static readonly GlobalContextProperties s_properties = new GlobalContextProperties();
	}
}
