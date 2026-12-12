using System;
using System.Collections.Specialized;

namespace NLog.Internal
{
	/// <summary>
	/// Interface for the wrapper around System.Configuration.ConfigurationManager.
	/// </summary>
	// Token: 0x02000078 RID: 120
	public interface IConfigurationManager
	{
		/// <summary>
		/// Gets the wrapper around ConfigurationManager.AppSettings.
		/// </summary>
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600040A RID: 1034
		NameValueCollection AppSettings { get; }
	}
}
