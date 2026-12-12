using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.Text;
using System.Xml;
using EmailClassLibrary;
using EncryptionClassLibrary;
using UnivOleDb;

namespace ClockWorkAPI
{
	// Token: 0x020000A8 RID: 168
	public class Email
	{
		// Token: 0x06000831 RID: 2097 RVA: 0x00031F8C File Offset: 0x00030F8C
		public static SmtpSettings ExtractSmtpSettingsFromRegistry()
		{
			string text = "";
			int num = 25;
			string text2 = null;
			string text3 = null;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = true;
			string text4 = "";
			object registryValueStringCurrentUser = ClockWorkCore.GetRegistryValueStringCurrentUser("smtp", false);
			if (registryValueStringCurrentUser != null && registryValueStringCurrentUser is string)
			{
				text = ((string)registryValueStringCurrentUser).Trim();
			}
			object registryValueStringCurrentUser2 = ClockWorkCore.GetRegistryValueStringCurrentUser("eun", false);
			if (registryValueStringCurrentUser2 != null)
			{
				string text5 = (string)registryValueStringCurrentUser2;
				if (text5.Length > 0)
				{
					text2 = DPAPIencryption.UnProtectData(text5, DPAPIencryption.GetEntropy());
					object registryValueStringCurrentUser3 = ClockWorkCore.GetRegistryValueStringCurrentUser("eup", false);
					if (registryValueStringCurrentUser3 != null)
					{
						string text6 = (string)registryValueStringCurrentUser3;
						if (text6.Length > 0)
						{
							text3 = DPAPIencryption.UnProtectData(text6, DPAPIencryption.GetEntropy());
						}
					}
				}
			}
			object registryValueStringCurrentUser4 = ClockWorkCore.GetRegistryValueStringCurrentUser("eUseDefaultEmailSoftware", false);
			if (registryValueStringCurrentUser4 != null)
			{
				try
				{
					flag2 = Convert.ToBoolean(registryValueStringCurrentUser4);
				}
				catch
				{
				}
			}
			object registryValueStringCurrentUser5 = ClockWorkCore.GetRegistryValueStringCurrentUser("eUseSSL", false);
			if (registryValueStringCurrentUser5 != null)
			{
				try
				{
					flag = Convert.ToBoolean(registryValueStringCurrentUser5);
				}
				catch
				{
				}
			}
			object registryValueStringCurrentUser6 = ClockWorkCore.GetRegistryValueStringCurrentUser("eSMTPPortOut", false);
			if (registryValueStringCurrentUser6 != null)
			{
				string text7 = registryValueStringCurrentUser6.ToString().Trim();
				if (text7.Length > 0)
				{
					try
					{
						num = int.Parse(text7);
					}
					catch
					{
					}
				}
			}
			object registryValueStringCurrentUser7 = ClockWorkCore.GetRegistryValueStringCurrentUser("ebodyHtml", false);
			if (registryValueStringCurrentUser7 != null)
			{
				try
				{
					flag3 = Convert.ToBoolean(registryValueStringCurrentUser7);
				}
				catch
				{
				}
			}
			object registryValueStringCurrentUser8 = ClockWorkCore.GetRegistryValueStringCurrentUser("eDefaultFrom", false);
			if (registryValueStringCurrentUser8 != null)
			{
				string text8 = ((string)registryValueStringCurrentUser8).Trim();
				if (text8.Length > 0)
				{
					text4 = text8;
				}
			}
			text4 = text4.Trim();
			if (num < 0)
			{
				num = 25;
			}
			return new SmtpSettings(num, text, text2, text3)
			{
				UseSsl = flag,
				DefaultFrom = text4,
				BodyHtml = flag3,
				UseDefaultEmailSoftware = flag2
			};
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x00032214 File Offset: 0x00031214
		public static void ExtractBlankReplacementsAndWarningErrorCodesFromEmailTemplateRow(DataRow emailTemplateRow, out StringDictionary blankReplacements, out string[] warningIfMissingCodes, out string[] errorIfMissingCodes)
		{
			blankReplacements = Email.ParseStringDictionary((emailTemplateRow["blankreplacements"] == DBNull.Value) ? "" : ((string)emailTemplateRow["blankreplacements"]));
			warningIfMissingCodes = Email.ParseStringArrayCommaSeparated((emailTemplateRow["warningifmissingcodes"] == DBNull.Value) ? "" : ((string)emailTemplateRow["warningifmissingcodes"]));
			errorIfMissingCodes = Email.ParseStringArrayCommaSeparated((emailTemplateRow["errorifmissingcodes"] == DBNull.Value) ? "" : ((string)emailTemplateRow["errorifmissingcodes"]));
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x000322B4 File Offset: 0x000312B4
		private static string[] ParseStringArrayCommaSeparated(string s)
		{
			string[] array;
			if (s.Trim().Length < 1)
			{
				array = null;
			}
			else
			{
				string[] array2 = s.Split(new char[] { ',' });
				ArrayList arrayList = new ArrayList();
				foreach (string text in array2)
				{
					string text2 = text.Trim();
					if (text2.Length > 0)
					{
						arrayList.Add(text2);
					}
				}
				if (arrayList.Count > 0)
				{
					string[] array4 = new string[arrayList.Count];
					for (int j = 0; j < array4.Length; j++)
					{
						array4[j] = (string)arrayList[j];
					}
					array = array4;
				}
				else
				{
					array = null;
				}
			}
			return array;
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x000323A0 File Offset: 0x000313A0
		private static StringDictionary ParseStringDictionary(string s)
		{
			StringDictionary stringDictionary;
			if (s.Trim().Length < 1)
			{
				stringDictionary = null;
			}
			else
			{
				StringDictionary stringDictionary2 = new StringDictionary();
				string[] array = s.Split(Environment.NewLine.ToCharArray());
				foreach (string text in array)
				{
					int num = text.IndexOf("=");
					if (num > 0)
					{
						string text2 = text.Substring(0, num);
						string text3 = text.Substring(num + 1);
						stringDictionary2.Add(text2, text3);
					}
				}
				if (stringDictionary2.Count > 0)
				{
					stringDictionary = stringDictionary2;
				}
				else
				{
					stringDictionary = null;
				}
			}
			return stringDictionary;
		}

		// Token: 0x06000835 RID: 2101 RVA: 0x00032464 File Offset: 0x00031464
		public static DataRow LoadEmailTemplateRow(UnivDataAdapter da, int templateId)
		{
			da.SelectCommand.CommandText = "SELECT templateid,efrom,eto,ecc,ebcc,eattachments,ebody,emisc,blankreplacements,warningifmissingcodes,errorifmissingcodes FROM emailtemplates WHERE templateid=@templateid";
			da.SelectCommand.Parameters.Clear();
			da.SelectCommand.Parameters.Add("@templateid", templateId);
			DataTable dataTable = new DataTable();
			string text;
			da.Fill(dataTable, out text);
			DataRow dataRow;
			if (dataTable.Rows.Count > 0)
			{
				dataRow = dataTable.Rows[0];
			}
			else
			{
				dataRow = null;
			}
			return dataRow;
		}

		// Token: 0x06000836 RID: 2102 RVA: 0x000324EC File Offset: 0x000314EC
		public static Hashtable ParseEmailTemplate(string template)
		{
			Hashtable hashtable = new Hashtable();
			if (!string.IsNullOrEmpty(template))
			{
				if (template.StartsWith("<email>"))
				{
					try
					{
						XmlDocument xmlDocument = new XmlDocument();
						string text = "<?xml version=\"1.0\"?>" + template;
						xmlDocument.LoadXml(text);
						foreach (object obj in xmlDocument.LastChild.ChildNodes)
						{
							XmlNode xmlNode = (XmlNode)obj;
							string text2 = xmlNode.Name.ToLower();
							string text3 = xmlNode.InnerText.Replace("#~", "#<").Replace("~#", ">#");
							if (xmlNode.Attributes.Count > 0)
							{
								if (!string.IsNullOrEmpty(text3) && !hashtable.ContainsKey(text2))
								{
									hashtable.Add(text2, text3);
								}
								foreach (object obj2 in xmlNode.Attributes)
								{
									XmlAttribute xmlAttribute = (XmlAttribute)obj2;
									string text4 = string.Format("{0}.{1}", text2, xmlAttribute.Name);
									if (!hashtable.ContainsKey(text4))
									{
										hashtable.Add(text4, (xmlAttribute.Value == null) ? "" : xmlAttribute.Value);
									}
								}
							}
							else if (!hashtable.ContainsKey(text2))
							{
								hashtable.Add(text2, text3);
							}
						}
						if (hashtable.ContainsKey("testmode.isactive") && hashtable["testmode.isactive"].ToString().Equals("1"))
						{
							string text5 = (hashtable.ContainsKey("to") ? hashtable["to"].ToString() : "");
							string text6 = (hashtable.ContainsKey("cc") ? hashtable["cc"].ToString() : "");
							string text7 = (hashtable.ContainsKey("bcc") ? hashtable["bcc"].ToString() : "");
							string text8 = (hashtable.ContainsKey("body") ? hashtable["body"].ToString() : "");
							string text9 = (hashtable.ContainsKey("testmode.adminemail") ? hashtable["testmode.adminemail"].ToString() : "");
							StringBuilder stringBuilder = new StringBuilder();
							stringBuilder.Append(string.Format("** TEST MODE **\nOriginal to: {0}\n", text5));
							if (!string.IsNullOrEmpty(text6))
							{
								stringBuilder.Append(string.Format("Original cc: {0}", text6));
							}
							if (!string.IsNullOrEmpty(text7))
							{
								stringBuilder.Append(string.Format("Original bcc: {0}", text7));
							}
							if (hashtable.ContainsKey("to"))
							{
								hashtable["to"] = text9;
							}
							else
							{
								hashtable.Add("to", text9);
							}
							if (hashtable.ContainsKey("cc"))
							{
								hashtable["cc"] = "";
							}
							if (hashtable.ContainsKey("bcc"))
							{
								hashtable["bcc"] = "";
							}
							text8 = stringBuilder.ToString() + text8;
							if (hashtable.ContainsKey("body"))
							{
								hashtable["body"] = text8;
							}
							else
							{
								hashtable.Add("body", text8);
							}
						}
					}
					catch (Exception ex)
					{
					}
				}
				else
				{
					string newLine = Environment.NewLine;
					int length = newLine.Length;
					int num;
					for (int i = 0; i < template.Length; i = num + length)
					{
						num = template.IndexOf(newLine, i);
						string text10;
						if (num > i)
						{
							text10 = template.Substring(i, num - i);
						}
						else
						{
							text10 = template.Substring(i);
						}
						if (text10.Trim().Length < 1 || text10.IndexOf(newLine) == 0)
						{
							hashtable.Add("body", template.Substring(i));
							break;
						}
						int num2 = text10.IndexOf(':');
						if (num2 > 0)
						{
							string text2 = text10.Substring(0, num2);
							int num3 = num2 + 2;
							string text3 = ((num3 < text10.Length) ? text10.Substring(num3) : "");
							hashtable.Add(text2.ToLower().Trim(), text3);
						}
					}
				}
			}
			return hashtable;
		}
	}
}
