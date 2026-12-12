using System;
using System.Configuration;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using Microsoft.WindowsAzure;

namespace Microsoft.Azure
{
	// Token: 0x02000004 RID: 4
	internal class AzureApplicationSettings
	{
		// Token: 0x0600000C RID: 12 RVA: 0x000021D4 File Offset: 0x000003D4
		internal AzureApplicationSettings()
		{
			Assembly serviceRuntimeAssembly = this.GetServiceRuntimeAssembly();
			if (serviceRuntimeAssembly != null)
			{
				Type type = serviceRuntimeAssembly.GetType("Microsoft.WindowsAzure.ServiceRuntime.RoleEnvironment", false);
				this._roleEnvironmentExceptionType = serviceRuntimeAssembly.GetType("Microsoft.WindowsAzure.ServiceRuntime.RoleEnvironmentException", false);
				if (type != null)
				{
					PropertyInfo property = type.GetProperty("IsAvailable");
					bool flag;
					try
					{
						flag = property != null && (bool)property.GetValue(null, new object[0]);
						string text = string.Format(CultureInfo.InvariantCulture, "Loaded \"{0}\"", new object[] { serviceRuntimeAssembly.FullName });
						if (flag)
						{
							AzureApplicationSettings.WriteTraceLine(text);
						}
					}
					catch (TargetInvocationException ex)
					{
						if (!(ex.InnerException is TypeInitializationException))
						{
							throw;
						}
						flag = false;
					}
					if (flag)
					{
						this._getServiceSettingMethod = type.GetMethod("GetConfigurationSettingValue", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod);
					}
				}
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000022CC File Offset: 0x000004CC
		private bool IsMissingSettingException(Exception e)
		{
			if (e == null)
			{
				return false;
			}
			Type type = e.GetType();
			return type == this._roleEnvironmentExceptionType || type.IsSubclassOf(this._roleEnvironmentExceptionType);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000022FC File Offset: 0x000004FC
		internal string GetSetting(string name, bool outputResultsToTrace, bool throwIfNotFoundInRuntime)
		{
			string text = AzureApplicationSettings.GetValue("ServiceRuntime", name, new Func<string, string>(this.GetServiceRuntimeSetting), outputResultsToTrace);
			if (text == null)
			{
				if (throwIfNotFoundInRuntime)
				{
					throw new SettingsPropertyNotFoundException(string.Format(CultureInfo.InvariantCulture, Resources.ErrorSettingNotFoundInRuntimeString, new object[] { name }));
				}
				text = AzureApplicationSettings.GetValue("ConfigurationManager", name, (string n) => ConfigurationManager.AppSettings[n], outputResultsToTrace);
			}
			return text;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002378 File Offset: 0x00000578
		internal string GetSetting(string name, bool outputResultsToTrace)
		{
			string text = AzureApplicationSettings.GetValue("ServiceRuntime", name, new Func<string, string>(this.GetServiceRuntimeSetting), outputResultsToTrace);
			if (text == null)
			{
				text = AzureApplicationSettings.GetValue("ConfigurationManager", name, (string n) => ConfigurationManager.AppSettings[n], outputResultsToTrace);
			}
			return text;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000023D0 File Offset: 0x000005D0
		internal string GetSetting(string name)
		{
			string text = AzureApplicationSettings.GetValue("ServiceRuntime", name, new Func<string, string>(this.GetServiceRuntimeSetting), true);
			if (text == null)
			{
				text = AzureApplicationSettings.GetValue("ConfigurationManager", name, (string n) => ConfigurationManager.AppSettings[n], true);
			}
			return text;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002428 File Offset: 0x00000628
		private static string GetValue(string providerName, string settingName, Func<string, string> getValue, bool outputResultsToTrace)
		{
			string text = getValue(settingName);
			if (outputResultsToTrace)
			{
				string text2;
				if (text != null)
				{
					text2 = "PASS";
				}
				else
				{
					text2 = "FAIL";
				}
				text2 = string.Format(CultureInfo.InvariantCulture, "Getting \"{0}\" from {1}: {2}.", new object[] { settingName, providerName, text2 });
				try
				{
					AzureApplicationSettings.WriteTraceLine(text2);
				}
				catch (Exception)
				{
				}
			}
			return text;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002490 File Offset: 0x00000690
		private string GetServiceRuntimeSetting(string name)
		{
			string text = null;
			if (this._getServiceSettingMethod != null)
			{
				try
				{
					text = (string)this._getServiceSettingMethod.Invoke(null, new object[] { name });
				}
				catch (TargetInvocationException ex)
				{
					if (!this.IsMissingSettingException(ex.InnerException))
					{
						throw;
					}
				}
			}
			return text;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000024F0 File Offset: 0x000006F0
		private Assembly GetServiceRuntimeAssembly()
		{
			Assembly assembly = null;
			string[] array = this.knownAssemblyNames;
			for (int i = 0; i < array.Length; i++)
			{
				string assemblyPath = NativeMethods.GetAssemblyPath(array[i]);
				try
				{
					if (!string.IsNullOrEmpty(assemblyPath))
					{
						assembly = Assembly.LoadFrom(assemblyPath);
					}
				}
				catch (Exception ex)
				{
					if (!(ex is FileNotFoundException) && !(ex is FileLoadException) && !(ex is BadImageFormatException))
					{
						throw;
					}
				}
			}
			return assembly;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002560 File Offset: 0x00000760
		private static void WriteTraceLine(string message)
		{
			Trace.WriteLine(message);
		}

		// Token: 0x04000005 RID: 5
		private const string RoleEnvironmentTypeName = "Microsoft.WindowsAzure.ServiceRuntime.RoleEnvironment";

		// Token: 0x04000006 RID: 6
		private const string RoleEnvironmentExceptionTypeName = "Microsoft.WindowsAzure.ServiceRuntime.RoleEnvironmentException";

		// Token: 0x04000007 RID: 7
		private const string IsAvailablePropertyName = "IsAvailable";

		// Token: 0x04000008 RID: 8
		private const string GetSettingValueMethodName = "GetConfigurationSettingValue";

		// Token: 0x04000009 RID: 9
		private readonly string[] knownAssemblyNames = new string[] { "Microsoft.WindowsAzure.ServiceRuntime, Culture=neutral, PublicKeyToken=31bf3856ad364e35, ProcessorArchitecture=MSIL" };

		// Token: 0x0400000A RID: 10
		private Type _roleEnvironmentExceptionType;

		// Token: 0x0400000B RID: 11
		private MethodInfo _getServiceSettingMethod;
	}
}
