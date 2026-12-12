using System;
using System.Collections;
using System.Collections.Specialized;
using System.Configuration.Provider;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Web.DataAccess;
using System.Web.Hosting;

namespace System.Web.Util
{
	// Token: 0x0200021D RID: 541
	internal static class SecUtility
	{
		// Token: 0x06001A00 RID: 6656 RVA: 0x00051314 File Offset: 0x0004F514
		internal static string GetDefaultAppName()
		{
			string text2;
			try
			{
				string text = HostingEnvironment.ApplicationVirtualPath;
				if (string.IsNullOrEmpty(text))
				{
					text = Process.GetCurrentProcess().MainModule.ModuleName;
					int num = text.IndexOf('.');
					if (num != -1)
					{
						text = text.Remove(num);
					}
				}
				if (string.IsNullOrEmpty(text))
				{
					text2 = "/";
				}
				else
				{
					text2 = text;
				}
			}
			catch
			{
				text2 = "/";
			}
			return text2;
		}

		// Token: 0x06001A01 RID: 6657 RVA: 0x00051384 File Offset: 0x0004F584
		internal static string GetConnectionString(NameValueCollection config)
		{
			string text = config["connectionString"];
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			string text2 = config["connectionStringName"];
			if (string.IsNullOrEmpty(text2))
			{
				throw new ProviderException(SR.GetString("Connection_name_not_specified"));
			}
			text = SqlConnectionHelper.GetConnectionString(text2, true, true);
			if (string.IsNullOrEmpty(text))
			{
				throw new ProviderException(SR.GetString("Connection_string_not_found", new object[] { text2 }));
			}
			return text;
		}

		// Token: 0x06001A02 RID: 6658 RVA: 0x000513F7 File Offset: 0x0004F5F7
		internal static bool ValidatePasswordParameter(ref string param, int maxSize)
		{
			return param != null && param.Length >= 1 && (maxSize <= 0 || param.Length <= maxSize);
		}

		// Token: 0x06001A03 RID: 6659 RVA: 0x0005141C File Offset: 0x0004F61C
		internal static bool ValidateParameter(ref string param, bool checkForNull, bool checkIfEmpty, bool checkForCommas, int maxSize)
		{
			if (param == null)
			{
				return !checkForNull;
			}
			param = param.Trim();
			return (!checkIfEmpty || param.Length >= 1) && (maxSize <= 0 || param.Length <= maxSize) && (!checkForCommas || !param.Contains(","));
		}

		// Token: 0x06001A04 RID: 6660 RVA: 0x0005146C File Offset: 0x0004F66C
		internal static void CheckPasswordParameter(ref string param, int maxSize, string paramName)
		{
			if (param == null)
			{
				throw new ArgumentNullException(paramName);
			}
			if (param.Length < 1)
			{
				throw new ArgumentException(SR.GetString("Parameter_can_not_be_empty", new object[] { paramName }), paramName);
			}
			if (maxSize > 0 && param.Length > maxSize)
			{
				throw new ArgumentException(SR.GetString("Parameter_too_long", new object[]
				{
					paramName,
					maxSize.ToString(CultureInfo.InvariantCulture)
				}), paramName);
			}
		}

		// Token: 0x06001A05 RID: 6661 RVA: 0x000514E4 File Offset: 0x0004F6E4
		internal static void CheckParameter(ref string param, bool checkForNull, bool checkIfEmpty, bool checkForCommas, int maxSize, string paramName)
		{
			if (param == null)
			{
				if (checkForNull)
				{
					throw new ArgumentNullException(paramName);
				}
				return;
			}
			else
			{
				param = param.Trim();
				if (checkIfEmpty && param.Length < 1)
				{
					throw new ArgumentException(SR.GetString("Parameter_can_not_be_empty", new object[] { paramName }), paramName);
				}
				if (maxSize > 0 && param.Length > maxSize)
				{
					throw new ArgumentException(SR.GetString("Parameter_too_long", new object[]
					{
						paramName,
						maxSize.ToString(CultureInfo.InvariantCulture)
					}), paramName);
				}
				if (checkForCommas && param.Contains(","))
				{
					throw new ArgumentException(SR.GetString("Parameter_can_not_contain_comma", new object[] { paramName }), paramName);
				}
				return;
			}
		}

		// Token: 0x06001A06 RID: 6662 RVA: 0x000515A0 File Offset: 0x0004F7A0
		internal static void CheckArrayParameter(ref string[] param, bool checkForNull, bool checkIfEmpty, bool checkForCommas, int maxSize, string paramName)
		{
			if (param == null)
			{
				throw new ArgumentNullException(paramName);
			}
			if (param.Length < 1)
			{
				throw new ArgumentException(SR.GetString("Parameter_array_empty", new object[] { paramName }), paramName);
			}
			Hashtable hashtable = new Hashtable(param.Length);
			for (int i = param.Length - 1; i >= 0; i--)
			{
				SecUtility.CheckParameter(ref param[i], checkForNull, checkIfEmpty, checkForCommas, maxSize, paramName + "[ " + i.ToString(CultureInfo.InvariantCulture) + " ]");
				if (hashtable.Contains(param[i]))
				{
					throw new ArgumentException(SR.GetString("Parameter_duplicate_array_element", new object[] { paramName }), paramName);
				}
				hashtable.Add(param[i], param[i]);
			}
		}

		// Token: 0x06001A07 RID: 6663 RVA: 0x00051660 File Offset: 0x0004F860
		internal static bool GetBooleanValue(NameValueCollection config, string valueName, bool defaultValue)
		{
			string text = config[valueName];
			if (text == null)
			{
				return defaultValue;
			}
			bool flag;
			if (bool.TryParse(text, out flag))
			{
				return flag;
			}
			throw new ProviderException(SR.GetString("Value_must_be_boolean", new object[] { valueName }));
		}

		// Token: 0x06001A08 RID: 6664 RVA: 0x000516A0 File Offset: 0x0004F8A0
		internal static int GetIntValue(NameValueCollection config, string valueName, int defaultValue, bool zeroAllowed, int maxValueAllowed)
		{
			string text = config[valueName];
			if (text == null)
			{
				return defaultValue;
			}
			int num;
			if (!int.TryParse(text, out num))
			{
				if (zeroAllowed)
				{
					throw new ProviderException(SR.GetString("Value_must_be_non_negative_integer", new object[] { valueName }));
				}
				throw new ProviderException(SR.GetString("Value_must_be_positive_integer", new object[] { valueName }));
			}
			else
			{
				if (zeroAllowed && num < 0)
				{
					throw new ProviderException(SR.GetString("Value_must_be_non_negative_integer", new object[] { valueName }));
				}
				if (!zeroAllowed && num <= 0)
				{
					throw new ProviderException(SR.GetString("Value_must_be_positive_integer", new object[] { valueName }));
				}
				if (maxValueAllowed > 0 && num > maxValueAllowed)
				{
					throw new ProviderException(SR.GetString("Value_too_big", new object[]
					{
						valueName,
						maxValueAllowed.ToString(CultureInfo.InvariantCulture)
					}));
				}
				return num;
			}
		}

		// Token: 0x06001A09 RID: 6665 RVA: 0x00051774 File Offset: 0x0004F974
		internal static TimeUnit GetTimeoutUnit(NameValueCollection config, string valueName, TimeUnit defaultValue)
		{
			string text = config[valueName];
			TimeUnit timeUnit;
			if (text == null || !Enum.TryParse<TimeUnit>(text, out timeUnit))
			{
				return defaultValue;
			}
			return timeUnit;
		}

		// Token: 0x06001A0A RID: 6666 RVA: 0x0005179C File Offset: 0x0004F99C
		internal static int? GetNullableIntValue(NameValueCollection config, string valueName)
		{
			string text = config[valueName];
			int num;
			if (text == null || !int.TryParse(text, out num))
			{
				return null;
			}
			return new int?(num);
		}

		// Token: 0x06001A0B RID: 6667 RVA: 0x000517D0 File Offset: 0x0004F9D0
		internal static void CheckSchemaVersion(ProviderBase provider, SqlConnection connection, string[] features, string version, ref int schemaVersionCheck)
		{
			if (connection == null)
			{
				throw new ArgumentNullException("connection");
			}
			if (features == null)
			{
				throw new ArgumentNullException("features");
			}
			if (version == null)
			{
				throw new ArgumentNullException("version");
			}
			if (schemaVersionCheck == -1)
			{
				throw new ProviderException(SR.GetString("Provider_Schema_Version_Not_Match", new object[]
				{
					provider.ToString(),
					version
				}));
			}
			if (schemaVersionCheck == 0)
			{
				lock (provider)
				{
					if (schemaVersionCheck == -1)
					{
						throw new ProviderException(SR.GetString("Provider_Schema_Version_Not_Match", new object[]
						{
							provider.ToString(),
							version
						}));
					}
					if (schemaVersionCheck == 0)
					{
						foreach (string text in features)
						{
							SqlCommand sqlCommand = new SqlCommand("dbo.aspnet_CheckSchemaVersion", connection);
							sqlCommand.CommandType = CommandType.StoredProcedure;
							SqlParameter sqlParameter = new SqlParameter("@Feature", text);
							sqlCommand.Parameters.Add(sqlParameter);
							sqlParameter = new SqlParameter("@CompatibleSchemaVersion", version);
							sqlCommand.Parameters.Add(sqlParameter);
							sqlParameter = new SqlParameter("@ReturnValue", SqlDbType.Int);
							sqlParameter.Direction = ParameterDirection.ReturnValue;
							sqlCommand.Parameters.Add(sqlParameter);
							sqlCommand.ExecuteNonQuery();
							int num = ((sqlParameter.Value != null) ? ((int)sqlParameter.Value) : (-1));
							if (num != 0)
							{
								schemaVersionCheck = -1;
								throw new ProviderException(SR.GetString("Provider_Schema_Version_Not_Match", new object[]
								{
									provider.ToString(),
									version
								}));
							}
						}
						schemaVersionCheck = 1;
					}
				}
			}
		}
	}
}
