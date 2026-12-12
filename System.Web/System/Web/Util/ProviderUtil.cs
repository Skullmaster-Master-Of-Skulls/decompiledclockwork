using System;
using System.Collections.Specialized;
using System.Configuration;
using System.Globalization;

namespace System.Web.Util
{
	// Token: 0x02000215 RID: 533
	internal static class ProviderUtil
	{
		// Token: 0x060019C5 RID: 6597 RVA: 0x0005066A File Offset: 0x0004E86A
		internal static void GetAndRemoveStringAttribute(NameValueCollection config, string attrib, string providerName, ref string val)
		{
			val = config.Get(attrib);
			config.Remove(attrib);
		}

		// Token: 0x060019C6 RID: 6598 RVA: 0x0005067C File Offset: 0x0004E87C
		internal static void GetAndRemovePositiveAttribute(NameValueCollection config, string attrib, string providerName, ref int val)
		{
			ProviderUtil.GetPositiveAttribute(config, attrib, providerName, ref val);
			config.Remove(attrib);
		}

		// Token: 0x060019C7 RID: 6599 RVA: 0x00050690 File Offset: 0x0004E890
		internal static void GetPositiveAttribute(NameValueCollection config, string attrib, string providerName, ref int val)
		{
			string text = config.Get(attrib);
			if (text == null)
			{
				return;
			}
			int num;
			try
			{
				num = Convert.ToInt32(text, CultureInfo.InvariantCulture);
			}
			catch (Exception ex)
			{
				if (ex is ArgumentException || ex is FormatException || ex is OverflowException)
				{
					throw new ConfigurationErrorsException(SR.GetString("Invalid_provider_positive_attributes", new object[] { attrib, providerName }));
				}
				throw;
			}
			if (num < 0)
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_provider_positive_attributes", new object[] { attrib, providerName }));
			}
			val = num;
		}

		// Token: 0x060019C8 RID: 6600 RVA: 0x00050728 File Offset: 0x0004E928
		internal static void GetAndRemovePositiveOrInfiniteAttribute(NameValueCollection config, string attrib, string providerName, ref int val)
		{
			ProviderUtil.GetPositiveOrInfiniteAttribute(config, attrib, providerName, ref val);
			config.Remove(attrib);
		}

		// Token: 0x060019C9 RID: 6601 RVA: 0x0005073C File Offset: 0x0004E93C
		internal static void GetPositiveOrInfiniteAttribute(NameValueCollection config, string attrib, string providerName, ref int val)
		{
			string text = config.Get(attrib);
			if (text == null)
			{
				return;
			}
			int num;
			if (text == "Infinite")
			{
				num = int.MaxValue;
			}
			else
			{
				try
				{
					num = Convert.ToInt32(text, CultureInfo.InvariantCulture);
				}
				catch (Exception ex)
				{
					if (ex is ArgumentException || ex is FormatException || ex is OverflowException)
					{
						throw new ConfigurationErrorsException(SR.GetString("Invalid_provider_positive_attributes", new object[] { attrib, providerName }));
					}
					throw;
				}
				if (num < 0)
				{
					throw new ConfigurationErrorsException(SR.GetString("Invalid_provider_positive_attributes", new object[] { attrib, providerName }));
				}
			}
			val = num;
		}

		// Token: 0x060019CA RID: 6602 RVA: 0x000507E8 File Offset: 0x0004E9E8
		internal static void GetAndRemoveNonZeroPositiveOrInfiniteAttribute(NameValueCollection config, string attrib, string providerName, ref int val)
		{
			ProviderUtil.GetNonZeroPositiveOrInfiniteAttribute(config, attrib, providerName, ref val);
			config.Remove(attrib);
		}

		// Token: 0x060019CB RID: 6603 RVA: 0x000507FC File Offset: 0x0004E9FC
		internal static void GetNonZeroPositiveOrInfiniteAttribute(NameValueCollection config, string attrib, string providerName, ref int val)
		{
			string text = config.Get(attrib);
			if (text == null)
			{
				return;
			}
			int num;
			if (text == "Infinite")
			{
				num = int.MaxValue;
			}
			else
			{
				try
				{
					num = Convert.ToInt32(text, CultureInfo.InvariantCulture);
				}
				catch (Exception ex)
				{
					if (ex is ArgumentException || ex is FormatException || ex is OverflowException)
					{
						throw new ConfigurationErrorsException(SR.GetString("Invalid_provider_non_zero_positive_attributes", new object[] { attrib, providerName }));
					}
					throw;
				}
				if (num <= 0)
				{
					throw new ConfigurationErrorsException(SR.GetString("Invalid_provider_non_zero_positive_attributes", new object[] { attrib, providerName }));
				}
			}
			val = num;
		}

		// Token: 0x060019CC RID: 6604 RVA: 0x000508A8 File Offset: 0x0004EAA8
		internal static void GetAndRemoveBooleanAttribute(NameValueCollection config, string attrib, string providerName, ref bool val)
		{
			ProviderUtil.GetBooleanAttribute(config, attrib, providerName, ref val);
			config.Remove(attrib);
		}

		// Token: 0x060019CD RID: 6605 RVA: 0x000508BC File Offset: 0x0004EABC
		internal static void GetBooleanAttribute(NameValueCollection config, string attrib, string providerName, ref bool val)
		{
			string text = config.Get(attrib);
			if (text == null)
			{
				return;
			}
			if (text == "true")
			{
				val = true;
				return;
			}
			if (text == "false")
			{
				val = false;
				return;
			}
			throw new ConfigurationErrorsException(SR.GetString("Invalid_provider_attribute", new object[] { attrib, providerName, text }));
		}

		// Token: 0x060019CE RID: 6606 RVA: 0x00050918 File Offset: 0x0004EB18
		internal static void GetAndRemoveRequiredNonEmptyStringAttribute(NameValueCollection config, string attrib, string providerName, ref string val)
		{
			ProviderUtil.GetRequiredNonEmptyStringAttribute(config, attrib, providerName, ref val);
			config.Remove(attrib);
		}

		// Token: 0x060019CF RID: 6607 RVA: 0x0005092A File Offset: 0x0004EB2A
		internal static void GetRequiredNonEmptyStringAttribute(NameValueCollection config, string attrib, string providerName, ref string val)
		{
			ProviderUtil.GetNonEmptyStringAttributeInternal(config, attrib, providerName, ref val, true);
		}

		// Token: 0x060019D0 RID: 6608 RVA: 0x00050938 File Offset: 0x0004EB38
		private static void GetNonEmptyStringAttributeInternal(NameValueCollection config, string attrib, string providerName, ref string val, bool required)
		{
			string text = config.Get(attrib);
			if ((text == null && required) || text.Length == 0)
			{
				throw new ConfigurationErrorsException(SR.GetString("Provider_missing_attribute", new object[] { attrib, providerName }));
			}
			val = text;
		}

		// Token: 0x060019D1 RID: 6609 RVA: 0x00050980 File Offset: 0x0004EB80
		internal static void CheckUnrecognizedAttributes(NameValueCollection config, string providerName)
		{
			if (config.Count > 0)
			{
				string key = config.GetKey(0);
				if (!string.IsNullOrEmpty(key))
				{
					throw new ConfigurationErrorsException(SR.GetString("Unexpected_provider_attribute", new object[] { key, providerName }));
				}
			}
		}

		// Token: 0x040017EA RID: 6122
		internal const int Infinite = 2147483647;
	}
}
