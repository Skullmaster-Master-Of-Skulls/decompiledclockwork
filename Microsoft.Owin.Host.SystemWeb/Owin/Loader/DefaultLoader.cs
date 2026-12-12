using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using SharedResourceNamespace;

namespace Owin.Loader
{
	/// <summary>
	/// Locates the startup class based on the following convention:
	/// AssemblyName.Startup, with a method named Configuration
	/// </summary>
	// Token: 0x02000003 RID: 3
	internal class DefaultLoader
	{
		/// <summary>
		///
		/// </summary>
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000002D0
		public DefaultLoader()
			: this(null, null, null)
		{
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020DB File Offset: 0x000002DB
		public DefaultLoader(IEnumerable<Assembly> referencedAssemblies)
			: this(null, null, referencedAssemblies)
		{
		}

		/// <summary>
		/// Allows for a fallback loader to be specified.
		/// </summary>
		/// <param name="next"></param>
		// Token: 0x06000003 RID: 3 RVA: 0x000020E6 File Offset: 0x000002E6
		public DefaultLoader(Func<string, IList<string>, Action<IAppBuilder>> next)
			: this(next, null, null)
		{
		}

		/// <summary>
		/// Allows for a fallback loader and a Dependency Injection activator to be specified.
		/// </summary>
		/// <param name="next"></param>
		/// <param name="activator"></param>
		// Token: 0x06000004 RID: 4 RVA: 0x000020F1 File Offset: 0x000002F1
		public DefaultLoader(Func<string, IList<string>, Action<IAppBuilder>> next, Func<Type, object> activator)
			: this(next, activator, null)
		{
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="next"></param>
		/// <param name="activator"></param>
		/// <param name="referencedAssemblies"></param>
		// Token: 0x06000005 RID: 5 RVA: 0x000020FC File Offset: 0x000002FC
		public DefaultLoader(Func<string, IList<string>, Action<IAppBuilder>> next, Func<Type, object> activator, IEnumerable<Assembly> referencedAssemblies)
		{
			this._next = next ?? NullLoader.Instance;
			this._activator = activator ?? new Func<Type, object>(Activator.CreateInstance);
			this._referencedAssemblies = referencedAssemblies ?? new DefaultLoader.AssemblyDirScanner();
		}

		/// <summary>
		/// Executes the loader, searching for the entry point by name.
		/// </summary>
		/// <param name="startupName">The name of the assembly and type entry point</param>
		/// <param name="errorDetails"></param>
		/// <returns></returns>
		// Token: 0x06000006 RID: 6 RVA: 0x0000213B File Offset: 0x0000033B
		public Action<IAppBuilder> Load(string startupName, IList<string> errorDetails)
		{
			return this.LoadImplementation(startupName, errorDetails) ?? this._next(startupName, errorDetails);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000021C8 File Offset: 0x000003C8
		private Action<IAppBuilder> LoadImplementation(string startupName, IList<string> errorDetails)
		{
			Tuple<Type, string> tuple = null;
			startupName = startupName ?? string.Empty;
			if (!startupName.Contains(','))
			{
				tuple = this.GetDefaultConfiguration(startupName, errorDetails);
			}
			if (tuple == null && !string.IsNullOrWhiteSpace(startupName))
			{
				tuple = this.GetTypeAndMethodNameForConfigurationString(startupName, errorDetails);
			}
			if (tuple == null)
			{
				return null;
			}
			Type type = tuple.Item1;
			string text = ((!string.IsNullOrWhiteSpace(tuple.Item2)) ? tuple.Item2 : "Configuration");
			Action<IAppBuilder> startup = this.MakeDelegate(type, text, errorDetails);
			if (startup == null)
			{
				return null;
			}
			return delegate(IAppBuilder builder)
			{
				if (builder == null)
				{
					throw new ArgumentNullException("builder");
				}
				object obj;
				if (!builder.Properties.TryGetValue("host.AppName", out obj) || string.IsNullOrWhiteSpace(Convert.ToString(obj, CultureInfo.InvariantCulture)))
				{
					builder.Properties["host.AppName"] = type.FullName;
				}
				startup(builder);
			};
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002268 File Offset: 0x00000468
		private Tuple<Type, string> GetTypeAndMethodNameForConfigurationString(string configuration, IList<string> errors)
		{
			Tuple<string, Assembly> tuple = this.HuntForAssembly(configuration, errors);
			if (tuple == null)
			{
				return null;
			}
			string item = tuple.Item1;
			Assembly item2 = tuple.Item2;
			foreach (string text in DefaultLoader.DotByDot(item).Take<string>(2))
			{
				Type type = item2.GetType(text, false);
				if (!(type == null))
				{
					string text2 = ((text == item) ? null : item.Substring(text.Length + 1));
					return new Tuple<Type, string>(type, text2);
				}
				errors.Add(string.Format(CultureInfo.CurrentCulture, LoaderResources.ClassNotFoundInAssembly, new object[] { configuration, text, item2.FullName }));
			}
			return null;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002350 File Offset: 0x00000550
		private Tuple<Type, string> GetDefaultConfiguration(string friendlyName, IList<string> errors)
		{
			friendlyName = friendlyName ?? string.Empty;
			bool flag = false;
			Tuple<Type, string> tuple = this.SearchForStartupAttribute(friendlyName, errors, ref flag);
			if (tuple == null && !flag && string.IsNullOrEmpty(friendlyName))
			{
				tuple = this.SearchForStartupConvention(errors);
			}
			return tuple;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000023A8 File Offset: 0x000005A8
		private Tuple<Type, string> SearchForStartupAttribute(string friendlyName, IList<string> errors, ref bool conflict)
		{
			friendlyName = friendlyName ?? string.Empty;
			bool flag = false;
			Tuple<Type, string> tuple = null;
			Assembly assembly = null;
			foreach (Assembly assembly2 in this._referencedAssemblies)
			{
				object[] customAttributes;
				try
				{
					customAttributes = assembly2.GetCustomAttributes(false);
				}
				catch (CustomAttributeFormatException)
				{
					continue;
				}
				foreach (object obj in customAttributes.Where<object>((object attribute) => attribute.GetType().Name.Equals("OwinStartupAttribute", StringComparison.Ordinal)))
				{
					Type type = obj.GetType();
					flag = true;
					PropertyInfo property = type.GetProperty("StartupType", typeof(Type));
					if (property == null)
					{
						errors.Add(string.Format(CultureInfo.CurrentCulture, LoaderResources.StartupTypePropertyMissing, new object[] { type.AssemblyQualifiedName, assembly2.FullName }));
					}
					else
					{
						Type type2 = property.GetValue(obj, null) as Type;
						if (type2 == null)
						{
							errors.Add(string.Format(CultureInfo.CurrentCulture, LoaderResources.StartupTypePropertyEmpty, new object[] { assembly2.FullName }));
						}
						else
						{
							string text = string.Empty;
							PropertyInfo property2 = type.GetProperty("FriendlyName", typeof(string));
							if (property2 != null)
							{
								text = (property2.GetValue(obj, null) as string) ?? string.Empty;
							}
							if (!string.Equals(friendlyName, text, StringComparison.OrdinalIgnoreCase))
							{
								errors.Add(string.Format(CultureInfo.CurrentCulture, LoaderResources.FriendlyNameMismatch, new object[] { text, friendlyName, assembly2.FullName }));
							}
							else
							{
								string text2 = string.Empty;
								PropertyInfo property3 = type.GetProperty("MethodName", typeof(string));
								if (property3 != null)
								{
									text2 = (property3.GetValue(obj, null) as string) ?? string.Empty;
								}
								if (tuple != null)
								{
									conflict = true;
									errors.Add(string.Format(CultureInfo.CurrentCulture, LoaderResources.Exception_AttributeNameConflict, new object[]
									{
										assembly.GetName().Name,
										tuple.Item1,
										assembly2.GetName().Name,
										type2,
										friendlyName
									}));
								}
								else
								{
									tuple = new Tuple<Type, string>(type2, text2);
									assembly = assembly2;
								}
							}
						}
					}
				}
			}
			if (!flag)
			{
				errors.Add(LoaderResources.NoOwinStartupAttribute);
			}
			if (conflict)
			{
				return null;
			}
			return tuple;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000026B4 File Offset: 0x000008B4
		private Tuple<Type, string> SearchForStartupConvention(IList<string> errors)
		{
			Type type = null;
			bool flag = false;
			foreach (Assembly assembly in this._referencedAssemblies)
			{
				DefaultLoader.CheckForStartupType("Startup", assembly, ref type, ref flag, errors);
				DefaultLoader.CheckForStartupType(assembly.GetName().Name + ".Startup", assembly, ref type, ref flag, errors);
			}
			if (type == null)
			{
				errors.Add(LoaderResources.NoAssemblyWithStartupClass);
				return null;
			}
			if (flag)
			{
				return null;
			}
			if (!type.GetMethods().Any<MethodInfo>((MethodInfo methodInfo) => methodInfo.Name.Equals("Configuration")))
			{
				errors.Add(string.Format(CultureInfo.CurrentCulture, LoaderResources.MethodNotFoundInClass, new object[] { "Configuration", type.AssemblyQualifiedName }));
				return null;
			}
			return new Tuple<Type, string>(type, "Configuration");
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000027B4 File Offset: 0x000009B4
		private static void CheckForStartupType(string startupName, Assembly assembly, ref Type matchedType, ref bool conflict, IList<string> errors)
		{
			Type type = assembly.GetType(startupName, false);
			if (type != null)
			{
				if (matchedType != null)
				{
					conflict = true;
					errors.Add(string.Format(CultureInfo.CurrentCulture, LoaderResources.Exception_StartupTypeConflict, new object[] { matchedType.AssemblyQualifiedName, type.AssemblyQualifiedName }));
					return;
				}
				matchedType = type;
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002818 File Offset: 0x00000A18
		private Tuple<string, Assembly> HuntForAssembly(string configuration, IList<string> errors)
		{
			if (configuration == null)
			{
				throw new ArgumentNullException("configuration");
			}
			int num = configuration.IndexOf(',');
			if (num < 0)
			{
				foreach (Assembly assembly in this._referencedAssemblies)
				{
					foreach (string text in DefaultLoader.DotByDot(configuration).Take<string>(2))
					{
						if (assembly.GetType(text, false) != null)
						{
							return Tuple.Create<string, Assembly>(configuration, assembly);
						}
					}
				}
				errors.Add(string.Format(CultureInfo.CurrentCulture, LoaderResources.TypeOrMethodNotFound, new object[] { configuration }));
				return null;
			}
			string text2 = DefaultLoader.DotByDot(configuration.Substring(0, num)).FirstOrDefault<string>();
			string text3 = configuration.Substring(num + 1).Trim();
			Assembly assembly2 = DefaultLoader.TryAssemblyLoad(text3);
			if (assembly2 == null)
			{
				errors.Add(string.Format(CultureInfo.CurrentCulture, LoaderResources.AssemblyNotFound, new object[] { configuration, text3 }));
				return null;
			}
			return Tuple.Create<string, Assembly>(text2, assembly2);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x0000296C File Offset: 0x00000B6C
		private static Assembly TryAssemblyLoad(string assemblyName)
		{
			Assembly assembly;
			try
			{
				assembly = Assembly.Load(assemblyName);
			}
			catch (FileNotFoundException)
			{
				assembly = null;
			}
			catch (FileLoadException)
			{
				assembly = null;
			}
			return assembly;
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="text"></param>
		/// <returns></returns>
		// Token: 0x0600000F RID: 15 RVA: 0x00002AEC File Offset: 0x00000CEC
		public static IEnumerable<string> DotByDot(string text)
		{
			if (text != null)
			{
				text = text.Trim(new char[] { '.' });
				for (int length = text.Length; length > 0; length = text.LastIndexOf('.', length - 1, length - 1))
				{
					yield return text.Substring(0, length);
				}
			}
			yield break;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002C28 File Offset: 0x00000E28
		private Action<IAppBuilder> MakeDelegate(Type type, string methodName, IList<string> errors)
		{
			MethodInfo methodInfo2 = null;
			MethodInfo[] methods = type.GetMethods();
			for (int i = 0; i < methods.Length; i++)
			{
				MethodInfo methodInfo = methods[i];
				if (methodInfo.Name.Equals(methodName))
				{
					Action<IAppBuilder> action;
					if (DefaultLoader.Matches(methodInfo, false, new Type[] { typeof(IAppBuilder) }))
					{
						object instance2 = (methodInfo.IsStatic ? null : this._activator(type));
						action = delegate(IAppBuilder builder)
						{
							methodInfo.Invoke(instance2, new IAppBuilder[] { builder });
						};
					}
					else if (DefaultLoader.Matches(methodInfo, true, new Type[] { typeof(IDictionary<string, object>) }))
					{
						object instance3 = (methodInfo.IsStatic ? null : this._activator(type));
						action = delegate(IAppBuilder builder)
						{
							builder.Use(new Func<object, object>((object _) => methodInfo.Invoke(instance3, new object[] { builder.Properties })), new object[0]);
						};
					}
					else
					{
						if (!DefaultLoader.Matches(methodInfo, true, new Type[0]))
						{
							methodInfo2 = methodInfo2 ?? methodInfo;
							goto IL_0178;
						}
						object instance = (methodInfo.IsStatic ? null : this._activator(type));
						action = delegate(IAppBuilder builder)
						{
							builder.Use(new Func<object, object>((object _) => methodInfo.Invoke(instance, new object[0])), new object[0]);
						};
					}
					return action;
				}
				IL_0178:;
			}
			if (methodInfo2 == null)
			{
				errors.Add(string.Format(CultureInfo.CurrentCulture, LoaderResources.MethodNotFoundInClass, new object[] { methodName, type.AssemblyQualifiedName }));
			}
			else
			{
				errors.Add(string.Format(CultureInfo.CurrentCulture, LoaderResources.UnexpectedMethodSignature, new object[] { methodName, type.AssemblyQualifiedName }));
			}
			return null;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002E3C File Offset: 0x0000103C
		private static bool Matches(MethodInfo methodInfo, bool hasReturnValue, params Type[] parameterTypes)
		{
			bool flag = methodInfo.ReturnType != typeof(void);
			if (hasReturnValue != flag)
			{
				return false;
			}
			ParameterInfo[] parameters = methodInfo.GetParameters();
			if (parameters.Length != parameterTypes.Length)
			{
				return false;
			}
			return parameters.Zip<ParameterInfo, Type, bool>(parameterTypes, (ParameterInfo pi, Type t) => pi.ParameterType == t).All<bool>((bool b) => b);
		}

		// Token: 0x04000008 RID: 8
		private readonly Func<string, IList<string>, Action<IAppBuilder>> _next;

		// Token: 0x04000009 RID: 9
		private readonly Func<Type, object> _activator;

		// Token: 0x0400000A RID: 10
		private readonly IEnumerable<Assembly> _referencedAssemblies;

		// Token: 0x02000004 RID: 4
		private class AssemblyDirScanner : IEnumerable<Assembly>, IEnumerable
		{
			// Token: 0x06000016 RID: 22 RVA: 0x000031B4 File Offset: 0x000013B4
			public IEnumerator<Assembly> GetEnumerator()
			{
				AppDomainSetup info = AppDomain.CurrentDomain.SetupInformation;
				IEnumerable<string> searchPaths = new string[0];
				if (info.PrivateBinPathProbe == null || string.IsNullOrWhiteSpace(info.PrivateBinPath))
				{
					searchPaths = searchPaths.Concat<string>(new string[] { string.Empty });
				}
				if (!string.IsNullOrWhiteSpace(info.PrivateBinPath))
				{
					searchPaths = searchPaths.Concat<string>(info.PrivateBinPath.Split(new char[] { ';' }));
				}
				foreach (string searchPath in searchPaths)
				{
					string assembliesPath = Path.Combine(info.ApplicationBase, searchPath);
					if (Directory.Exists(assembliesPath))
					{
						IEnumerable<string> files = Directory.GetFiles(assembliesPath, "*.dll").Concat<string>(Directory.GetFiles(assembliesPath, "*.exe"));
						foreach (string file in files)
						{
							Assembly assembly = null;
							try
							{
								assembly = Assembly.Load(AssemblyName.GetAssemblyName(file));
							}
							catch (BadImageFormatException)
							{
								continue;
							}
							yield return assembly;
						}
					}
				}
				yield break;
			}

			// Token: 0x06000017 RID: 23 RVA: 0x000031D0 File Offset: 0x000013D0
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.GetEnumerator();
			}
		}
	}
}
