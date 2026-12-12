using System;
using System.Data.SqlClient;
using System.Globalization;

namespace System.Data.Common
{
	// Token: 0x020002EA RID: 746
	internal static class DbConnectionStringBuilderUtil
	{
		// Token: 0x06002F3B RID: 12091 RVA: 0x0012A748 File Offset: 0x00129B48
		internal static bool ConvertToBoolean(object value)
		{
			string text = value as string;
			if (text == null)
			{
				bool flag;
				try
				{
					flag = ((IConvertible)value).ToBoolean(CultureInfo.InvariantCulture);
				}
				catch (InvalidCastException ex)
				{
					throw ADP.ConvertFailed(value.GetType(), typeof(bool), ex);
				}
				return flag;
			}
			if (StringComparer.OrdinalIgnoreCase.Equals(text, "true") || StringComparer.OrdinalIgnoreCase.Equals(text, "yes"))
			{
				return true;
			}
			if (StringComparer.OrdinalIgnoreCase.Equals(text, "false") || StringComparer.OrdinalIgnoreCase.Equals(text, "no"))
			{
				return false;
			}
			string text2 = text.Trim();
			return StringComparer.OrdinalIgnoreCase.Equals(text2, "true") || StringComparer.OrdinalIgnoreCase.Equals(text2, "yes") || (!StringComparer.OrdinalIgnoreCase.Equals(text2, "false") && !StringComparer.OrdinalIgnoreCase.Equals(text2, "no") && bool.Parse(text));
		}

		// Token: 0x06002F3C RID: 12092 RVA: 0x0012A854 File Offset: 0x00129C54
		internal static bool ConvertToIntegratedSecurity(object value)
		{
			string text = value as string;
			if (text == null)
			{
				bool flag;
				try
				{
					flag = ((IConvertible)value).ToBoolean(CultureInfo.InvariantCulture);
				}
				catch (InvalidCastException ex)
				{
					throw ADP.ConvertFailed(value.GetType(), typeof(bool), ex);
				}
				return flag;
			}
			if (StringComparer.OrdinalIgnoreCase.Equals(text, "sspi") || StringComparer.OrdinalIgnoreCase.Equals(text, "true") || StringComparer.OrdinalIgnoreCase.Equals(text, "yes"))
			{
				return true;
			}
			if (StringComparer.OrdinalIgnoreCase.Equals(text, "false") || StringComparer.OrdinalIgnoreCase.Equals(text, "no"))
			{
				return false;
			}
			string text2 = text.Trim();
			return StringComparer.OrdinalIgnoreCase.Equals(text2, "sspi") || StringComparer.OrdinalIgnoreCase.Equals(text2, "true") || StringComparer.OrdinalIgnoreCase.Equals(text2, "yes") || (!StringComparer.OrdinalIgnoreCase.Equals(text2, "false") && !StringComparer.OrdinalIgnoreCase.Equals(text2, "no") && bool.Parse(text));
		}

		// Token: 0x06002F3D RID: 12093 RVA: 0x0012A984 File Offset: 0x00129D84
		internal static int ConvertToInt32(object value)
		{
			int num;
			try
			{
				num = ((IConvertible)value).ToInt32(CultureInfo.InvariantCulture);
			}
			catch (InvalidCastException ex)
			{
				throw ADP.ConvertFailed(value.GetType(), typeof(int), ex);
			}
			return num;
		}

		// Token: 0x06002F3E RID: 12094 RVA: 0x0012A9DC File Offset: 0x00129DDC
		internal static string ConvertToString(object value)
		{
			string text;
			try
			{
				text = ((IConvertible)value).ToString(CultureInfo.InvariantCulture);
			}
			catch (InvalidCastException ex)
			{
				throw ADP.ConvertFailed(value.GetType(), typeof(string), ex);
			}
			return text;
		}

		// Token: 0x06002F3F RID: 12095 RVA: 0x0012AA34 File Offset: 0x00129E34
		internal static bool TryConvertToPoolBlockingPeriod(string value, out PoolBlockingPeriod result)
		{
			if (StringComparer.OrdinalIgnoreCase.Equals(value, "Auto"))
			{
				result = PoolBlockingPeriod.Auto;
				return true;
			}
			if (StringComparer.OrdinalIgnoreCase.Equals(value, "AlwaysBlock"))
			{
				result = PoolBlockingPeriod.AlwaysBlock;
				return true;
			}
			if (StringComparer.OrdinalIgnoreCase.Equals(value, "NeverBlock"))
			{
				result = PoolBlockingPeriod.NeverBlock;
				return true;
			}
			result = PoolBlockingPeriod.Auto;
			return false;
		}

		// Token: 0x06002F40 RID: 12096 RVA: 0x0012AA8C File Offset: 0x00129E8C
		internal static bool IsValidPoolBlockingPeriodValue(PoolBlockingPeriod value)
		{
			return value == PoolBlockingPeriod.Auto || value == PoolBlockingPeriod.AlwaysBlock || value == PoolBlockingPeriod.NeverBlock;
		}

		// Token: 0x06002F41 RID: 12097 RVA: 0x0012AAA8 File Offset: 0x00129EA8
		internal static string PoolBlockingPeriodToString(PoolBlockingPeriod value)
		{
			if (value == PoolBlockingPeriod.AlwaysBlock)
			{
				return "AlwaysBlock";
			}
			if (value == PoolBlockingPeriod.NeverBlock)
			{
				return "NeverBlock";
			}
			return "Auto";
		}

		// Token: 0x06002F42 RID: 12098 RVA: 0x0012AAD0 File Offset: 0x00129ED0
		internal static PoolBlockingPeriod ConvertToPoolBlockingPeriod(string keyword, object value)
		{
			string text = value as string;
			if (text != null)
			{
				PoolBlockingPeriod poolBlockingPeriod;
				if (DbConnectionStringBuilderUtil.TryConvertToPoolBlockingPeriod(text, out poolBlockingPeriod))
				{
					return poolBlockingPeriod;
				}
				text = text.Trim();
				if (DbConnectionStringBuilderUtil.TryConvertToPoolBlockingPeriod(text, out poolBlockingPeriod))
				{
					return poolBlockingPeriod;
				}
				throw ADP.InvalidConnectionOptionValue(keyword);
			}
			else
			{
				PoolBlockingPeriod poolBlockingPeriod2;
				if (value is PoolBlockingPeriod)
				{
					poolBlockingPeriod2 = (PoolBlockingPeriod)value;
				}
				else
				{
					if (value.GetType().IsEnum)
					{
						throw ADP.ConvertFailed(value.GetType(), typeof(PoolBlockingPeriod), null);
					}
					try
					{
						poolBlockingPeriod2 = (PoolBlockingPeriod)Enum.ToObject(typeof(PoolBlockingPeriod), value);
					}
					catch (ArgumentException ex)
					{
						throw ADP.ConvertFailed(value.GetType(), typeof(PoolBlockingPeriod), ex);
					}
				}
				if (DbConnectionStringBuilderUtil.IsValidPoolBlockingPeriodValue(poolBlockingPeriod2))
				{
					return poolBlockingPeriod2;
				}
				throw ADP.InvalidEnumerationValue(typeof(ApplicationIntent), (int)poolBlockingPeriod2);
			}
		}

		// Token: 0x06002F43 RID: 12099 RVA: 0x0012ABAC File Offset: 0x00129FAC
		internal static bool TryConvertToApplicationIntent(string value, out ApplicationIntent result)
		{
			if (StringComparer.OrdinalIgnoreCase.Equals(value, "ReadOnly"))
			{
				result = ApplicationIntent.ReadOnly;
				return true;
			}
			if (StringComparer.OrdinalIgnoreCase.Equals(value, "ReadWrite"))
			{
				result = ApplicationIntent.ReadWrite;
				return true;
			}
			result = ApplicationIntent.ReadWrite;
			return false;
		}

		// Token: 0x06002F44 RID: 12100 RVA: 0x0012ABEC File Offset: 0x00129FEC
		internal static bool IsValidApplicationIntentValue(ApplicationIntent value)
		{
			return value == ApplicationIntent.ReadOnly || value == ApplicationIntent.ReadWrite;
		}

		// Token: 0x06002F45 RID: 12101 RVA: 0x0012AC04 File Offset: 0x0012A004
		internal static string ApplicationIntentToString(ApplicationIntent value)
		{
			if (value == ApplicationIntent.ReadOnly)
			{
				return "ReadOnly";
			}
			return "ReadWrite";
		}

		// Token: 0x06002F46 RID: 12102 RVA: 0x0012AC20 File Offset: 0x0012A020
		internal static ApplicationIntent ConvertToApplicationIntent(string keyword, object value)
		{
			string text = value as string;
			if (text != null)
			{
				ApplicationIntent applicationIntent;
				if (DbConnectionStringBuilderUtil.TryConvertToApplicationIntent(text, out applicationIntent))
				{
					return applicationIntent;
				}
				text = text.Trim();
				if (DbConnectionStringBuilderUtil.TryConvertToApplicationIntent(text, out applicationIntent))
				{
					return applicationIntent;
				}
				throw ADP.InvalidConnectionOptionValue(keyword);
			}
			else
			{
				ApplicationIntent applicationIntent2;
				if (value is ApplicationIntent)
				{
					applicationIntent2 = (ApplicationIntent)value;
				}
				else
				{
					if (value.GetType().IsEnum)
					{
						throw ADP.ConvertFailed(value.GetType(), typeof(ApplicationIntent), null);
					}
					try
					{
						applicationIntent2 = (ApplicationIntent)Enum.ToObject(typeof(ApplicationIntent), value);
					}
					catch (ArgumentException ex)
					{
						throw ADP.ConvertFailed(value.GetType(), typeof(ApplicationIntent), ex);
					}
				}
				if (DbConnectionStringBuilderUtil.IsValidApplicationIntentValue(applicationIntent2))
				{
					return applicationIntent2;
				}
				throw ADP.InvalidEnumerationValue(typeof(ApplicationIntent), (int)applicationIntent2);
			}
		}

		// Token: 0x06002F47 RID: 12103 RVA: 0x0012ACFC File Offset: 0x0012A0FC
		internal static bool TryConvertToAuthenticationType(string value, out SqlAuthenticationMethod result)
		{
			bool flag = false;
			if (StringComparer.InvariantCultureIgnoreCase.Equals(value, "Sql Password"))
			{
				result = SqlAuthenticationMethod.SqlPassword;
				flag = true;
			}
			else if (StringComparer.InvariantCultureIgnoreCase.Equals(value, "Active Directory Password"))
			{
				result = SqlAuthenticationMethod.ActiveDirectoryPassword;
				flag = true;
			}
			else if (StringComparer.InvariantCultureIgnoreCase.Equals(value, "Active Directory Integrated"))
			{
				result = SqlAuthenticationMethod.ActiveDirectoryIntegrated;
				flag = true;
			}
			else if (StringComparer.InvariantCultureIgnoreCase.Equals(value, "Active Directory Interactive"))
			{
				result = SqlAuthenticationMethod.ActiveDirectoryInteractive;
				flag = true;
			}
			else
			{
				result = DbConnectionStringDefaults.Authentication;
			}
			return flag;
		}

		// Token: 0x06002F48 RID: 12104 RVA: 0x0012AD78 File Offset: 0x0012A178
		internal static bool TryConvertToColumnEncryptionSetting(string value, out SqlConnectionColumnEncryptionSetting result)
		{
			bool flag = false;
			if (StringComparer.InvariantCultureIgnoreCase.Equals(value, "Enabled"))
			{
				result = SqlConnectionColumnEncryptionSetting.Enabled;
				flag = true;
			}
			else if (StringComparer.InvariantCultureIgnoreCase.Equals(value, "Disabled"))
			{
				result = SqlConnectionColumnEncryptionSetting.Disabled;
				flag = true;
			}
			else
			{
				result = DbConnectionStringDefaults.ColumnEncryptionSetting;
			}
			return flag;
		}

		// Token: 0x06002F49 RID: 12105 RVA: 0x0012ADC4 File Offset: 0x0012A1C4
		internal static bool IsValidColumnEncryptionSetting(SqlConnectionColumnEncryptionSetting value)
		{
			return value == SqlConnectionColumnEncryptionSetting.Enabled || value == SqlConnectionColumnEncryptionSetting.Disabled;
		}

		// Token: 0x06002F4A RID: 12106 RVA: 0x0012ADDC File Offset: 0x0012A1DC
		internal static string ColumnEncryptionSettingToString(SqlConnectionColumnEncryptionSetting value)
		{
			if (value == SqlConnectionColumnEncryptionSetting.Disabled)
			{
				return "Disabled";
			}
			if (value == SqlConnectionColumnEncryptionSetting.Enabled)
			{
				return "Enabled";
			}
			return null;
		}

		// Token: 0x06002F4B RID: 12107 RVA: 0x0012AE00 File Offset: 0x0012A200
		internal static bool IsValidAuthenticationTypeValue(SqlAuthenticationMethod value)
		{
			return value == SqlAuthenticationMethod.SqlPassword || value == SqlAuthenticationMethod.ActiveDirectoryPassword || value == SqlAuthenticationMethod.ActiveDirectoryIntegrated || value == SqlAuthenticationMethod.ActiveDirectoryInteractive || value == SqlAuthenticationMethod.NotSpecified;
		}

		// Token: 0x06002F4C RID: 12108 RVA: 0x0012AE24 File Offset: 0x0012A224
		internal static string AuthenticationTypeToString(SqlAuthenticationMethod value)
		{
			switch (value)
			{
			case SqlAuthenticationMethod.SqlPassword:
				return "Sql Password";
			case SqlAuthenticationMethod.ActiveDirectoryPassword:
				return "Active Directory Password";
			case SqlAuthenticationMethod.ActiveDirectoryIntegrated:
				return "Active Directory Integrated";
			case SqlAuthenticationMethod.ActiveDirectoryInteractive:
				return "Active Directory Interactive";
			default:
				return null;
			}
		}

		// Token: 0x06002F4D RID: 12109 RVA: 0x0012AE64 File Offset: 0x0012A264
		internal static SqlAuthenticationMethod ConvertToAuthenticationType(string keyword, object value)
		{
			if (value == null)
			{
				return DbConnectionStringDefaults.Authentication;
			}
			string text = value as string;
			if (text != null)
			{
				SqlAuthenticationMethod sqlAuthenticationMethod;
				if (DbConnectionStringBuilderUtil.TryConvertToAuthenticationType(text, out sqlAuthenticationMethod))
				{
					return sqlAuthenticationMethod;
				}
				text = text.Trim();
				if (DbConnectionStringBuilderUtil.TryConvertToAuthenticationType(text, out sqlAuthenticationMethod))
				{
					return sqlAuthenticationMethod;
				}
				throw ADP.InvalidConnectionOptionValue(keyword);
			}
			else
			{
				SqlAuthenticationMethod sqlAuthenticationMethod2;
				if (value is SqlAuthenticationMethod)
				{
					sqlAuthenticationMethod2 = (SqlAuthenticationMethod)value;
				}
				else
				{
					if (value.GetType().IsEnum)
					{
						throw ADP.ConvertFailed(value.GetType(), typeof(SqlAuthenticationMethod), null);
					}
					try
					{
						sqlAuthenticationMethod2 = (SqlAuthenticationMethod)Enum.ToObject(typeof(SqlAuthenticationMethod), value);
					}
					catch (ArgumentException ex)
					{
						throw ADP.ConvertFailed(value.GetType(), typeof(SqlAuthenticationMethod), ex);
					}
				}
				if (DbConnectionStringBuilderUtil.IsValidAuthenticationTypeValue(sqlAuthenticationMethod2))
				{
					return sqlAuthenticationMethod2;
				}
				throw ADP.InvalidEnumerationValue(typeof(SqlAuthenticationMethod), (int)sqlAuthenticationMethod2);
			}
		}

		// Token: 0x06002F4E RID: 12110 RVA: 0x0012AF48 File Offset: 0x0012A348
		internal static SqlConnectionColumnEncryptionSetting ConvertToColumnEncryptionSetting(string keyword, object value)
		{
			if (value == null)
			{
				return DbConnectionStringDefaults.ColumnEncryptionSetting;
			}
			string text = value as string;
			if (text != null)
			{
				SqlConnectionColumnEncryptionSetting sqlConnectionColumnEncryptionSetting;
				if (DbConnectionStringBuilderUtil.TryConvertToColumnEncryptionSetting(text, out sqlConnectionColumnEncryptionSetting))
				{
					return sqlConnectionColumnEncryptionSetting;
				}
				text = text.Trim();
				if (DbConnectionStringBuilderUtil.TryConvertToColumnEncryptionSetting(text, out sqlConnectionColumnEncryptionSetting))
				{
					return sqlConnectionColumnEncryptionSetting;
				}
				throw ADP.InvalidConnectionOptionValue(keyword);
			}
			else
			{
				SqlConnectionColumnEncryptionSetting sqlConnectionColumnEncryptionSetting2;
				if (value is SqlConnectionColumnEncryptionSetting)
				{
					sqlConnectionColumnEncryptionSetting2 = (SqlConnectionColumnEncryptionSetting)value;
				}
				else
				{
					if (value.GetType().IsEnum)
					{
						throw ADP.ConvertFailed(value.GetType(), typeof(SqlConnectionColumnEncryptionSetting), null);
					}
					try
					{
						sqlConnectionColumnEncryptionSetting2 = (SqlConnectionColumnEncryptionSetting)Enum.ToObject(typeof(SqlConnectionColumnEncryptionSetting), value);
					}
					catch (ArgumentException ex)
					{
						throw ADP.ConvertFailed(value.GetType(), typeof(SqlConnectionColumnEncryptionSetting), ex);
					}
				}
				if (DbConnectionStringBuilderUtil.IsValidColumnEncryptionSetting(sqlConnectionColumnEncryptionSetting2))
				{
					return sqlConnectionColumnEncryptionSetting2;
				}
				throw ADP.InvalidEnumerationValue(typeof(SqlConnectionColumnEncryptionSetting), (int)sqlConnectionColumnEncryptionSetting2);
			}
		}

		// Token: 0x04001CE3 RID: 7395
		private const string PoolBlockingPeriodAutoString = "Auto";

		// Token: 0x04001CE4 RID: 7396
		private const string PoolBlockingPeriodAlwaysBlockString = "AlwaysBlock";

		// Token: 0x04001CE5 RID: 7397
		private const string PoolBlockingPeriodNeverBlockString = "NeverBlock";

		// Token: 0x04001CE6 RID: 7398
		private const string ApplicationIntentReadWriteString = "ReadWrite";

		// Token: 0x04001CE7 RID: 7399
		private const string ApplicationIntentReadOnlyString = "ReadOnly";

		// Token: 0x04001CE8 RID: 7400
		private const string SqlPasswordString = "Sql Password";

		// Token: 0x04001CE9 RID: 7401
		private const string ActiveDirectoryPasswordString = "Active Directory Password";

		// Token: 0x04001CEA RID: 7402
		private const string ActiveDirectoryIntegratedString = "Active Directory Integrated";

		// Token: 0x04001CEB RID: 7403
		private const string ActiveDirectoryInteractiveString = "Active Directory Interactive";

		// Token: 0x04001CEC RID: 7404
		private const string ColumnEncryptionSettingEnabledString = "Enabled";

		// Token: 0x04001CED RID: 7405
		private const string ColumnEncryptionSettingDisabledString = "Disabled";
	}
}
