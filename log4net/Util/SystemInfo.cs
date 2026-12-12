using System;
using System.Collections;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Security;
using System.Threading;

namespace log4net.Util
{
	/// <summary>
	/// Utility class for system specific information.
	/// </summary>
	/// <remarks>
	/// <para>
	/// Utility class of static methods for system specific information.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	/// <author>Alexey Solofnenko</author>
	// Token: 0x02000116 RID: 278
	public sealed class SystemInfo
	{
		/// <summary>
		/// Private constructor to prevent instances.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Only static methods are exposed from this type.
		/// </para>
		/// </remarks>
		// Token: 0x06000819 RID: 2073 RVA: 0x0001905B File Offset: 0x0001725B
		private SystemInfo()
		{
		}

		/// <summary>
		/// Initialize default values for private static fields.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Only static methods are exposed from this type.
		/// </para>
		/// </remarks>
		// Token: 0x0600081A RID: 2074 RVA: 0x00019064 File Offset: 0x00017264
		static SystemInfo()
		{
			string text = "(null)";
			string text2 = "NOT AVAILABLE";
			string appSetting = SystemInfo.GetAppSetting("log4net.NullText");
			if (appSetting != null && appSetting.Length > 0)
			{
				LogLog.Debug(SystemInfo.declaringType, "Initializing NullText value to [" + appSetting + "].");
				text = appSetting;
			}
			string appSetting2 = SystemInfo.GetAppSetting("log4net.NotAvailableText");
			if (appSetting2 != null && appSetting2.Length > 0)
			{
				LogLog.Debug(SystemInfo.declaringType, "Initializing NotAvailableText value to [" + appSetting2 + "].");
				text2 = appSetting2;
			}
			SystemInfo.s_notAvailableText = text2;
			SystemInfo.s_nullText = text;
		}

		/// <summary>
		/// Gets the system dependent line terminator.
		/// </summary>
		/// <value>
		/// The system dependent line terminator.
		/// </value>
		/// <remarks>
		/// <para>
		/// Gets the system dependent line terminator.
		/// </para>
		/// </remarks>
		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x0600081B RID: 2075 RVA: 0x00019113 File Offset: 0x00017313
		public static string NewLine
		{
			get
			{
				return Environment.NewLine;
			}
		}

		/// <summary>
		/// Gets the base directory for this <see cref="T:System.AppDomain" />.
		/// </summary>
		/// <value>The base directory path for the current <see cref="T:System.AppDomain" />.</value>
		/// <remarks>
		/// <para>
		/// Gets the base directory for this <see cref="T:System.AppDomain" />.
		/// </para>
		/// <para>
		/// The value returned may be either a local file path or a URI.
		/// </para>
		/// </remarks>
		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x0600081C RID: 2076 RVA: 0x0001911A File Offset: 0x0001731A
		public static string ApplicationBaseDirectory
		{
			get
			{
				return AppDomain.CurrentDomain.BaseDirectory;
			}
		}

		/// <summary>
		/// Gets the path to the configuration file for the current <see cref="T:System.AppDomain" />.
		/// </summary>
		/// <value>The path to the configuration file for the current <see cref="T:System.AppDomain" />.</value>
		/// <remarks>
		/// <para>
		/// The .NET Compact Framework 1.0 does not have a concept of a configuration
		/// file. For this runtime, we use the entry assembly location as the root for
		/// the configuration file name.
		/// </para>
		/// <para>
		/// The value returned may be either a local file path or a URI.
		/// </para>
		/// </remarks>
		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x0600081D RID: 2077 RVA: 0x00019126 File Offset: 0x00017326
		public static string ConfigurationFileLocation
		{
			get
			{
				return AppDomain.CurrentDomain.SetupInformation.ConfigurationFile;
			}
		}

		/// <summary>
		/// Gets the path to the file that first executed in the current <see cref="T:System.AppDomain" />.
		/// </summary>
		/// <value>The path to the entry assembly.</value>
		/// <remarks>
		/// <para>
		/// Gets the path to the file that first executed in the current <see cref="T:System.AppDomain" />.
		/// </para>
		/// </remarks>
		// Token: 0x170001BA RID: 442
		// (get) Token: 0x0600081E RID: 2078 RVA: 0x00019137 File Offset: 0x00017337
		public static string EntryAssemblyLocation
		{
			get
			{
				return Assembly.GetEntryAssembly().Location;
			}
		}

		/// <summary>
		/// Gets the ID of the current thread.
		/// </summary>
		/// <value>The ID of the current thread.</value>
		/// <remarks>
		/// <para>
		/// On the .NET framework, the <c>AppDomain.GetCurrentThreadId</c> method
		/// is used to obtain the thread ID for the current thread. This is the 
		/// operating system ID for the thread.
		/// </para>
		/// <para>
		/// On the .NET Compact Framework 1.0 it is not possible to get the 
		/// operating system thread ID for the current thread. The native method 
		/// <c>GetCurrentThreadId</c> is implemented inline in a header file
		/// and cannot be called.
		/// </para>
		/// <para>
		/// On the .NET Framework 2.0 the <c>Thread.ManagedThreadId</c> is used as this
		/// gives a stable id unrelated to the operating system thread ID which may 
		/// change if the runtime is using fibers.
		/// </para>
		/// </remarks>
		// Token: 0x170001BB RID: 443
		// (get) Token: 0x0600081F RID: 2079 RVA: 0x00019143 File Offset: 0x00017343
		public static int CurrentThreadId
		{
			get
			{
				return Thread.CurrentThread.ManagedThreadId;
			}
		}

		/// <summary>
		/// Get the host name or machine name for the current machine
		/// </summary>
		/// <value>
		/// The hostname or machine name
		/// </value>
		/// <remarks>
		/// <para>
		/// Get the host name or machine name for the current machine
		/// </para>
		/// <para>
		/// The host name (<see cref="M:System.Net.Dns.GetHostName" />) or
		/// the machine name (<c>Environment.MachineName</c>) for
		/// the current machine, or if neither of these are available
		/// then <c>NOT AVAILABLE</c> is returned.
		/// </para>
		/// </remarks>
		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000820 RID: 2080 RVA: 0x00019150 File Offset: 0x00017350
		public static string HostName
		{
			get
			{
				if (SystemInfo.s_hostName == null)
				{
					try
					{
						SystemInfo.s_hostName = Dns.GetHostName();
					}
					catch (SocketException)
					{
						LogLog.Debug(SystemInfo.declaringType, "Socket exception occurred while getting the dns hostname. Error Ignored.");
					}
					catch (SecurityException)
					{
						LogLog.Debug(SystemInfo.declaringType, "Security exception occurred while getting the dns hostname. Error Ignored.");
					}
					catch (Exception ex)
					{
						LogLog.Debug(SystemInfo.declaringType, "Some other exception occurred while getting the dns hostname. Error Ignored.", ex);
					}
					if (SystemInfo.s_hostName != null)
					{
						if (SystemInfo.s_hostName.Length != 0)
						{
							goto IL_0072;
						}
					}
					try
					{
						SystemInfo.s_hostName = Environment.MachineName;
					}
					catch (InvalidOperationException)
					{
					}
					catch (SecurityException)
					{
					}
					IL_0072:
					if (SystemInfo.s_hostName == null || SystemInfo.s_hostName.Length == 0)
					{
						SystemInfo.s_hostName = SystemInfo.s_notAvailableText;
						LogLog.Debug(SystemInfo.declaringType, "Could not determine the hostname. Error Ignored. Empty host name will be used");
					}
				}
				return SystemInfo.s_hostName;
			}
		}

		/// <summary>
		/// Get this application's friendly name
		/// </summary>
		/// <value>
		/// The friendly name of this application as a string
		/// </value>
		/// <remarks>
		/// <para>
		/// If available the name of the application is retrieved from
		/// the <c>AppDomain</c> using <c>AppDomain.CurrentDomain.FriendlyName</c>.
		/// </para>
		/// <para>
		/// Otherwise the file name of the entry assembly is used.
		/// </para>
		/// </remarks>
		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000821 RID: 2081 RVA: 0x00019240 File Offset: 0x00017440
		public static string ApplicationFriendlyName
		{
			get
			{
				if (SystemInfo.s_appFriendlyName == null)
				{
					try
					{
						SystemInfo.s_appFriendlyName = AppDomain.CurrentDomain.FriendlyName;
					}
					catch (SecurityException)
					{
						LogLog.Debug(SystemInfo.declaringType, "Security exception while trying to get current domain friendly name. Error Ignored.");
					}
					if (SystemInfo.s_appFriendlyName != null)
					{
						if (SystemInfo.s_appFriendlyName.Length != 0)
						{
							goto IL_0053;
						}
					}
					try
					{
						string entryAssemblyLocation = SystemInfo.EntryAssemblyLocation;
						SystemInfo.s_appFriendlyName = Path.GetFileName(entryAssemblyLocation);
					}
					catch (SecurityException)
					{
					}
					IL_0053:
					if (SystemInfo.s_appFriendlyName == null || SystemInfo.s_appFriendlyName.Length == 0)
					{
						SystemInfo.s_appFriendlyName = SystemInfo.s_notAvailableText;
					}
				}
				return SystemInfo.s_appFriendlyName;
			}
		}

		/// <summary>
		/// Get the start time for the current process.
		/// </summary>
		/// <remarks>
		/// <para>
		/// This is the time at which the log4net library was loaded into the
		/// AppDomain. Due to reports of a hang in the call to <c>System.Diagnostics.Process.StartTime</c>
		/// this is not the start time for the current process.
		/// </para>
		/// <para>
		/// The log4net library should be loaded by an application early during its
		/// startup, therefore this start time should be a good approximation for
		/// the actual start time.
		/// </para>
		/// <para>
		/// Note that AppDomains may be loaded and unloaded within the
		/// same process without the process terminating, however this start time
		/// will be set per AppDomain.
		/// </para>
		/// </remarks>
		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000822 RID: 2082 RVA: 0x000192E0 File Offset: 0x000174E0
		[Obsolete("Use ProcessStartTimeUtc and convert to local time if needed.")]
		public static DateTime ProcessStartTime
		{
			get
			{
				return SystemInfo.s_processStartTimeUtc.ToLocalTime();
			}
		}

		/// <summary>
		/// Get the UTC start time for the current process.
		/// </summary>
		/// <remarks>
		/// <para>
		/// This is the UTC time at which the log4net library was loaded into the
		/// AppDomain. Due to reports of a hang in the call to <c>System.Diagnostics.Process.StartTime</c>
		/// this is not the start time for the current process.
		/// </para>
		/// <para>
		/// The log4net library should be loaded by an application early during its
		/// startup, therefore this start time should be a good approximation for
		/// the actual start time.
		/// </para>
		/// <para>
		/// Note that AppDomains may be loaded and unloaded within the
		/// same process without the process terminating, however this start time
		/// will be set per AppDomain.
		/// </para>
		/// </remarks>
		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000823 RID: 2083 RVA: 0x000192EC File Offset: 0x000174EC
		public static DateTime ProcessStartTimeUtc
		{
			get
			{
				return SystemInfo.s_processStartTimeUtc;
			}
		}

		/// <summary>
		/// Text to output when a <c>null</c> is encountered.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Use this value to indicate a <c>null</c> has been encountered while
		/// outputting a string representation of an item.
		/// </para>
		/// <para>
		/// The default value is <c>(null)</c>. This value can be overridden by specifying
		/// a value for the <c>log4net.NullText</c> appSetting in the application's
		/// .config file.
		/// </para>
		/// </remarks>
		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000824 RID: 2084 RVA: 0x000192F3 File Offset: 0x000174F3
		// (set) Token: 0x06000825 RID: 2085 RVA: 0x000192FA File Offset: 0x000174FA
		public static string NullText
		{
			get
			{
				return SystemInfo.s_nullText;
			}
			set
			{
				SystemInfo.s_nullText = value;
			}
		}

		/// <summary>
		/// Text to output when an unsupported feature is requested.
		/// </summary>
		/// <remarks>
		/// <para>
		/// Use this value when an unsupported feature is requested.
		/// </para>
		/// <para>
		/// The default value is <c>NOT AVAILABLE</c>. This value can be overridden by specifying
		/// a value for the <c>log4net.NotAvailableText</c> appSetting in the application's
		/// .config file.
		/// </para>
		/// </remarks>
		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000826 RID: 2086 RVA: 0x00019302 File Offset: 0x00017502
		// (set) Token: 0x06000827 RID: 2087 RVA: 0x00019309 File Offset: 0x00017509
		public static string NotAvailableText
		{
			get
			{
				return SystemInfo.s_notAvailableText;
			}
			set
			{
				SystemInfo.s_notAvailableText = value;
			}
		}

		/// <summary>
		/// Gets the assembly location path for the specified assembly.
		/// </summary>
		/// <param name="myAssembly">The assembly to get the location for.</param>
		/// <returns>The location of the assembly.</returns>
		/// <remarks>
		/// <para>
		/// This method does not guarantee to return the correct path
		/// to the assembly. If only tries to give an indication as to
		/// where the assembly was loaded from.
		/// </para>
		/// </remarks>
		// Token: 0x06000828 RID: 2088 RVA: 0x00019314 File Offset: 0x00017514
		public static string AssemblyLocationInfo(Assembly myAssembly)
		{
			if (myAssembly.GlobalAssemblyCache)
			{
				return "Global Assembly Cache";
			}
			string text;
			try
			{
				if (myAssembly.IsDynamic)
				{
					text = "Dynamic Assembly";
				}
				else
				{
					text = myAssembly.Location;
				}
			}
			catch (NotSupportedException)
			{
				text = "Dynamic Assembly";
			}
			catch (TargetInvocationException ex)
			{
				text = "Location Detect Failed (" + ex.Message + ")";
			}
			catch (ArgumentException ex2)
			{
				text = "Location Detect Failed (" + ex2.Message + ")";
			}
			catch (SecurityException)
			{
				text = "Location Permission Denied";
			}
			return text;
		}

		/// <summary>
		/// Gets the fully qualified name of the <see cref="T:System.Type" />, including 
		/// the name of the assembly from which the <see cref="T:System.Type" /> was 
		/// loaded.
		/// </summary>
		/// <param name="type">The <see cref="T:System.Type" /> to get the fully qualified name for.</param>
		/// <returns>The fully qualified name for the <see cref="T:System.Type" />.</returns>
		/// <remarks>
		/// <para>
		/// This is equivalent to the <c>Type.AssemblyQualifiedName</c> property,
		/// but this method works on the .NET Compact Framework 1.0 as well as
		/// the full .NET runtime.
		/// </para>
		/// </remarks>
		// Token: 0x06000829 RID: 2089 RVA: 0x000193C4 File Offset: 0x000175C4
		public static string AssemblyQualifiedName(Type type)
		{
			return type.FullName + ", " + type.Assembly.FullName;
		}

		/// <summary>
		/// Gets the short name of the <see cref="T:System.Reflection.Assembly" />.
		/// </summary>
		/// <param name="myAssembly">The <see cref="T:System.Reflection.Assembly" /> to get the name for.</param>
		/// <returns>The short name of the <see cref="T:System.Reflection.Assembly" />.</returns>
		/// <remarks>
		/// <para>
		/// The short name of the assembly is the <see cref="P:System.Reflection.Assembly.FullName" /> 
		/// without the version, culture, or public key. i.e. it is just the 
		/// assembly's file name without the extension.
		/// </para>
		/// <para>
		/// Use this rather than <c>Assembly.GetName().Name</c> because that
		/// is not available on the Compact Framework.
		/// </para>
		/// <para>
		/// Because of a FileIOPermission security demand we cannot do
		/// the obvious Assembly.GetName().Name. We are allowed to get
		/// the <see cref="P:System.Reflection.Assembly.FullName" /> of the assembly so we 
		/// start from there and strip out just the assembly name.
		/// </para>
		/// </remarks>
		// Token: 0x0600082A RID: 2090 RVA: 0x000193E4 File Offset: 0x000175E4
		public static string AssemblyShortName(Assembly myAssembly)
		{
			string text = myAssembly.FullName;
			int num = text.IndexOf(',');
			if (num > 0)
			{
				text = text.Substring(0, num);
			}
			return text.Trim();
		}

		/// <summary>
		/// Gets the file name portion of the <see cref="T:System.Reflection.Assembly" />, including the extension.
		/// </summary>
		/// <param name="myAssembly">The <see cref="T:System.Reflection.Assembly" /> to get the file name for.</param>
		/// <returns>The file name of the assembly.</returns>
		/// <remarks>
		/// <para>
		/// Gets the file name portion of the <see cref="T:System.Reflection.Assembly" />, including the extension.
		/// </para>
		/// </remarks>
		// Token: 0x0600082B RID: 2091 RVA: 0x00019414 File Offset: 0x00017614
		public static string AssemblyFileName(Assembly myAssembly)
		{
			return Path.GetFileName(myAssembly.Location);
		}

		/// <summary>
		/// Loads the type specified in the type string.
		/// </summary>
		/// <param name="relativeType">A sibling type to use to load the type.</param>
		/// <param name="typeName">The name of the type to load.</param>
		/// <param name="throwOnError">Flag set to <c>true</c> to throw an exception if the type cannot be loaded.</param>
		/// <param name="ignoreCase"><c>true</c> to ignore the case of the type name; otherwise, <c>false</c></param>
		/// <returns>The type loaded or <c>null</c> if it could not be loaded.</returns>
		/// <remarks>
		/// <para>
		/// If the type name is fully qualified, i.e. if contains an assembly name in 
		/// the type name, the type will be loaded from the system using 
		/// <see cref="M:Type.GetType(string,bool)" />.
		/// </para>
		/// <para>
		/// If the type name is not fully qualified, it will be loaded from the assembly
		/// containing the specified relative type. If the type is not found in the assembly 
		/// then all the loaded assemblies will be searched for the type.
		/// </para>
		/// </remarks>
		// Token: 0x0600082C RID: 2092 RVA: 0x00019421 File Offset: 0x00017621
		public static Type GetTypeFromString(Type relativeType, string typeName, bool throwOnError, bool ignoreCase)
		{
			return SystemInfo.GetTypeFromString(relativeType.Assembly, typeName, throwOnError, ignoreCase);
		}

		/// <summary>
		/// Loads the type specified in the type string.
		/// </summary>
		/// <param name="typeName">The name of the type to load.</param>
		/// <param name="throwOnError">Flag set to <c>true</c> to throw an exception if the type cannot be loaded.</param>
		/// <param name="ignoreCase"><c>true</c> to ignore the case of the type name; otherwise, <c>false</c></param>
		/// <returns>The type loaded or <c>null</c> if it could not be loaded.</returns>		
		/// <remarks>
		/// <para>
		/// If the type name is fully qualified, i.e. if contains an assembly name in 
		/// the type name, the type will be loaded from the system using 
		/// <see cref="M:Type.GetType(string,bool)" />.
		/// </para>
		/// <para>
		/// If the type name is not fully qualified it will be loaded from the
		/// assembly that is directly calling this method. If the type is not found 
		/// in the assembly then all the loaded assemblies will be searched for the type.
		/// </para>
		/// </remarks>
		// Token: 0x0600082D RID: 2093 RVA: 0x00019431 File Offset: 0x00017631
		public static Type GetTypeFromString(string typeName, bool throwOnError, bool ignoreCase)
		{
			return SystemInfo.GetTypeFromString(Assembly.GetCallingAssembly(), typeName, throwOnError, ignoreCase);
		}

		/// <summary>
		/// Loads the type specified in the type string.
		/// </summary>
		/// <param name="relativeAssembly">An assembly to load the type from.</param>
		/// <param name="typeName">The name of the type to load.</param>
		/// <param name="throwOnError">Flag set to <c>true</c> to throw an exception if the type cannot be loaded.</param>
		/// <param name="ignoreCase"><c>true</c> to ignore the case of the type name; otherwise, <c>false</c></param>
		/// <returns>The type loaded or <c>null</c> if it could not be loaded.</returns>
		/// <remarks>
		/// <para>
		/// If the type name is fully qualified, i.e. if contains an assembly name in 
		/// the type name, the type will be loaded from the system using 
		/// <see cref="M:Type.GetType(string,bool)" />.
		/// </para>
		/// <para>
		/// If the type name is not fully qualified it will be loaded from the specified
		/// assembly. If the type is not found in the assembly then all the loaded assemblies 
		/// will be searched for the type.
		/// </para>
		/// </remarks>
		// Token: 0x0600082E RID: 2094 RVA: 0x00019440 File Offset: 0x00017640
		public static Type GetTypeFromString(Assembly relativeAssembly, string typeName, bool throwOnError, bool ignoreCase)
		{
			if (typeName.IndexOf(',') != -1)
			{
				return Type.GetType(typeName, throwOnError, ignoreCase);
			}
			Type type = relativeAssembly.GetType(typeName, false, ignoreCase);
			if (type != null)
			{
				return type;
			}
			Assembly[] array = null;
			try
			{
				array = AppDomain.CurrentDomain.GetAssemblies();
			}
			catch (SecurityException)
			{
			}
			if (array != null)
			{
				Type type2 = null;
				foreach (Assembly assembly in array)
				{
					Type type3 = assembly.GetType(typeName, false, ignoreCase);
					if (type3 != null)
					{
						LogLog.Debug(SystemInfo.declaringType, string.Concat(new string[] { "Loaded type [", typeName, "] from assembly [", assembly.FullName, "] by searching loaded assemblies." }));
						if (!assembly.GlobalAssemblyCache)
						{
							return type3;
						}
						type2 = type3;
					}
				}
				if (type2 != null)
				{
					return type2;
				}
			}
			if (throwOnError)
			{
				throw new TypeLoadException(string.Concat(new string[] { "Could not load type [", typeName, "]. Tried assembly [", relativeAssembly.FullName, "] and all loaded assemblies" }));
			}
			return null;
		}

		/// <summary>
		/// Generate a new guid
		/// </summary>
		/// <returns>A new Guid</returns>
		/// <remarks>
		/// <para>
		/// Generate a new guid
		/// </para>
		/// </remarks>
		// Token: 0x0600082F RID: 2095 RVA: 0x0001957C File Offset: 0x0001777C
		public static Guid NewGuid()
		{
			return Guid.NewGuid();
		}

		/// <summary>
		/// Create an <see cref="T:System.ArgumentOutOfRangeException" />
		/// </summary>
		/// <param name="parameterName">The name of the parameter that caused the exception</param>
		/// <param name="actualValue">The value of the argument that causes this exception</param>
		/// <param name="message">The message that describes the error</param>
		/// <returns>the ArgumentOutOfRangeException object</returns>
		/// <remarks>
		/// <para>
		/// Create a new instance of the <see cref="T:System.ArgumentOutOfRangeException" /> class 
		/// with a specified error message, the parameter name, and the value 
		/// of the argument.
		/// </para>
		/// <para>
		/// The Compact Framework does not support the 3 parameter constructor for the
		/// <see cref="T:System.ArgumentOutOfRangeException" /> type. This method provides an
		/// implementation that works for all platforms.
		/// </para>
		/// </remarks>
		// Token: 0x06000830 RID: 2096 RVA: 0x00019583 File Offset: 0x00017783
		public static ArgumentOutOfRangeException CreateArgumentOutOfRangeException(string parameterName, object actualValue, string message)
		{
			return new ArgumentOutOfRangeException(parameterName, actualValue, message);
		}

		/// <summary>
		/// Parse a string into an <see cref="T:System.Int32" /> value
		/// </summary>
		/// <param name="s">the string to parse</param>
		/// <param name="val">out param where the parsed value is placed</param>
		/// <returns><c>true</c> if the string was able to be parsed into an integer</returns>
		/// <remarks>
		/// <para>
		/// Attempts to parse the string into an integer. If the string cannot
		/// be parsed then this method returns <c>false</c>. The method does not throw an exception.
		/// </para>
		/// </remarks>
		// Token: 0x06000831 RID: 2097 RVA: 0x00019590 File Offset: 0x00017790
		public static bool TryParse(string s, out int val)
		{
			val = 0;
			try
			{
				double num;
				if (double.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out num))
				{
					val = Convert.ToInt32(num);
					return true;
				}
			}
			catch
			{
			}
			return false;
		}

		/// <summary>
		/// Parse a string into an <see cref="T:System.Int64" /> value
		/// </summary>
		/// <param name="s">the string to parse</param>
		/// <param name="val">out param where the parsed value is placed</param>
		/// <returns><c>true</c> if the string was able to be parsed into an integer</returns>
		/// <remarks>
		/// <para>
		/// Attempts to parse the string into an integer. If the string cannot
		/// be parsed then this method returns <c>false</c>. The method does not throw an exception.
		/// </para>
		/// </remarks>
		// Token: 0x06000832 RID: 2098 RVA: 0x000195D4 File Offset: 0x000177D4
		public static bool TryParse(string s, out long val)
		{
			val = 0L;
			try
			{
				double num;
				if (double.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out num))
				{
					val = Convert.ToInt64(num);
					return true;
				}
			}
			catch
			{
			}
			return false;
		}

		/// <summary>
		/// Parse a string into an <see cref="T:System.Int16" /> value
		/// </summary>
		/// <param name="s">the string to parse</param>
		/// <param name="val">out param where the parsed value is placed</param>
		/// <returns><c>true</c> if the string was able to be parsed into an integer</returns>
		/// <remarks>
		/// <para>
		/// Attempts to parse the string into an integer. If the string cannot
		/// be parsed then this method returns <c>false</c>. The method does not throw an exception.
		/// </para>
		/// </remarks>
		// Token: 0x06000833 RID: 2099 RVA: 0x0001961C File Offset: 0x0001781C
		public static bool TryParse(string s, out short val)
		{
			val = 0;
			try
			{
				double num;
				if (double.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out num))
				{
					val = Convert.ToInt16(num);
					return true;
				}
			}
			catch
			{
			}
			return false;
		}

		/// <summary>
		/// Lookup an application setting
		/// </summary>
		/// <param name="key">the application settings key to lookup</param>
		/// <returns>the value for the key, or <c>null</c></returns>
		/// <remarks>
		/// <para>
		/// Configuration APIs are not supported under the Compact Framework
		/// </para>
		/// </remarks>
		// Token: 0x06000834 RID: 2100 RVA: 0x00019660 File Offset: 0x00017860
		public static string GetAppSetting(string key)
		{
			try
			{
				return ConfigurationManager.AppSettings[key];
			}
			catch (Exception ex)
			{
				LogLog.Error(SystemInfo.declaringType, "Exception while reading ConfigurationSettings. Check your .config file is well formed XML.", ex);
			}
			return null;
		}

		/// <summary>
		/// Convert a path into a fully qualified local file path.
		/// </summary>
		/// <param name="path">The path to convert.</param>
		/// <returns>The fully qualified path.</returns>
		/// <remarks>
		/// <para>
		/// Converts the path specified to a fully
		/// qualified path. If the path is relative it is
		/// taken as relative from the application base 
		/// directory.
		/// </para>
		/// <para>
		/// The path specified must be a local file path, a URI is not supported.
		/// </para>
		/// </remarks>
		// Token: 0x06000835 RID: 2101 RVA: 0x000196A4 File Offset: 0x000178A4
		public static string ConvertToFullPath(string path)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			string text = "";
			try
			{
				string applicationBaseDirectory = SystemInfo.ApplicationBaseDirectory;
				if (applicationBaseDirectory != null)
				{
					Uri uri = new Uri(applicationBaseDirectory);
					if (uri.IsFile)
					{
						text = uri.LocalPath;
					}
				}
			}
			catch
			{
			}
			if (text != null && text.Length > 0)
			{
				return Path.GetFullPath(Path.Combine(text, path));
			}
			return Path.GetFullPath(path);
		}

		/// <summary>
		/// Creates a new case-insensitive instance of the <see cref="T:System.Collections.Hashtable" /> class with the default initial capacity. 
		/// </summary>
		/// <returns>A new case-insensitive instance of the <see cref="T:System.Collections.Hashtable" /> class with the default initial capacity</returns>
		/// <remarks>
		/// <para>
		/// The new Hashtable instance uses the default load factor, the CaseInsensitiveHashCodeProvider, and the CaseInsensitiveComparer.
		/// </para>
		/// </remarks>
		// Token: 0x06000836 RID: 2102 RVA: 0x00019718 File Offset: 0x00017918
		public static Hashtable CreateCaseInsensitiveHashtable()
		{
			return new Hashtable(StringComparer.OrdinalIgnoreCase);
		}

		/// <summary>
		/// Tests two strings for equality, the ignoring case.
		/// </summary>
		/// <remarks>
		/// If the platform permits, culture information is ignored completely (ordinal comparison).
		/// The aim of this method is to provide a fast comparison that deals with <c>null</c> and ignores different casing.
		/// It is not supposed to deal with various, culture-specific habits.
		/// Use it to compare against pure ASCII constants, like keywords etc.
		/// </remarks>
		/// <param name="a">The one string.</param>
		/// <param name="b">The other string.</param>
		/// <returns><c>true</c> if the strings are equal, <c>false</c> otherwise.</returns>
		// Token: 0x06000837 RID: 2103 RVA: 0x00019724 File Offset: 0x00017924
		public static bool EqualsIgnoringCase(string a, string b)
		{
			return string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x040002F1 RID: 753
		private const string DEFAULT_NULL_TEXT = "(null)";

		// Token: 0x040002F2 RID: 754
		private const string DEFAULT_NOT_AVAILABLE_TEXT = "NOT AVAILABLE";

		/// <summary>
		/// Gets an empty array of types.
		/// </summary>
		/// <remarks>
		/// <para>
		/// The <c>Type.EmptyTypes</c> field is not available on
		/// the .NET Compact Framework 1.0.
		/// </para>
		/// </remarks>
		// Token: 0x040002F3 RID: 755
		public static readonly Type[] EmptyTypes = new Type[0];

		/// <summary>
		/// The fully qualified type of the SystemInfo class.
		/// </summary>
		/// <remarks>
		/// Used by the internal logger to record the Type of the
		/// log message.
		/// </remarks>
		// Token: 0x040002F4 RID: 756
		private static readonly Type declaringType = typeof(SystemInfo);

		/// <summary>
		/// Cache the host name for the current machine
		/// </summary>
		// Token: 0x040002F5 RID: 757
		private static string s_hostName;

		/// <summary>
		/// Cache the application friendly name
		/// </summary>
		// Token: 0x040002F6 RID: 758
		private static string s_appFriendlyName;

		/// <summary>
		/// Text to output when a <c>null</c> is encountered.
		/// </summary>
		// Token: 0x040002F7 RID: 759
		private static string s_nullText;

		/// <summary>
		/// Text to output when an unsupported feature is requested.
		/// </summary>
		// Token: 0x040002F8 RID: 760
		private static string s_notAvailableText;

		/// <summary>
		/// Start time for the current process.
		/// </summary>
		// Token: 0x040002F9 RID: 761
		private static DateTime s_processStartTimeUtc = DateTime.UtcNow;
	}
}
