using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TechnoPro.Common.Public.Adapters;
using TechnoPro.Common.Public.Entities.UserSettingsPermissions.OldUserSettings;

namespace TechnoPro.Common.Public.Entities.Adapters
{
	// Token: 0x020005C7 RID: 1479
	public static class OldUserSettingAdapter
	{
		// Token: 0x06002F87 RID: 12167 RVA: 0x00036A88 File Offset: 0x00034C88
		public static int BoolToInt(this bool trueFalse)
		{
			return trueFalse ? 1 : 0;
		}

		// Token: 0x06002F88 RID: 12168 RVA: 0x00036AA4 File Offset: 0x00034CA4
		public static bool IntToBool(this int oneZero)
		{
			return oneZero == 1;
		}

		// Token: 0x06002F89 RID: 12169 RVA: 0x00036ABC File Offset: 0x00034CBC
		public static List<int> GetSettingValue_ConcatenatedIntList(this List<OldUserSetting> allUserSettings, eSettingCode settingCode, string overrideDefaultValue)
		{
			List<int> list = new List<int>();
			List<OldUserSetting> list2 = allUserSettings.GetUserSettings(settingCode);
			bool flag = list2 == null || list2.Count < 1;
			if (flag)
			{
				string defaultValueString = settingCode.GetDefaultValueString();
				list2 = new List<OldUserSetting>
				{
					new OldUserSetting
					{
						SettingCode = settingCode,
						StringVal = defaultValueString
					}
				};
			}
			foreach (OldUserSetting oldUserSetting in list2)
			{
				string text = oldUserSetting.StringVal ?? "";
				bool flag2 = text.Length > 0;
				if (flag2)
				{
					string[] array = text.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
					foreach (string text2 in array)
					{
						int num;
						bool flag3 = int.TryParse(text2, out num) && !list.Contains(num);
						if (flag3)
						{
							list.Add(num);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06002F8A RID: 12170 RVA: 0x00036BE8 File Offset: 0x00034DE8
		public static List<OldUserSetting> GetUserSettings(this List<OldUserSetting> allUserSettings, eSettingCode settingCode)
		{
			bool flag = allUserSettings == null;
			List<OldUserSetting> list;
			if (flag)
			{
				list = new List<OldUserSetting>();
			}
			else
			{
				List<OldUserSetting> list2 = allUserSettings.Where<OldUserSetting>((OldUserSetting s) => s.SettingCode == settingCode).ToList<OldUserSetting>();
				bool flag2 = list2.Count < 1;
				if (flag2)
				{
					list = list2;
				}
				else
				{
					List<OldUserSetting> list3 = list2.Where<OldUserSetting>((OldUserSetting g) => g.SettingType == eOldUserSettingType.PersonSetting).ToList<OldUserSetting>();
					bool flag3 = list3.Count > 0;
					if (flag3)
					{
						list = list3;
					}
					else
					{
						list3 = list2.Where<OldUserSetting>((OldUserSetting g) => g.SettingType == eOldUserSettingType.GroupSetting).ToList<OldUserSetting>();
						bool flag4 = list3.Count > 0;
						if (flag4)
						{
							list = list3;
						}
						else
						{
							list = list2;
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06002F8B RID: 12171 RVA: 0x00036CCC File Offset: 0x00034ECC
		public static string GetSettingValue_String(this List<OldUserSetting> allUserSettings, eSettingCode settingCode, bool concatenateValues, string overrideDefaultValue)
		{
			string text;
			if (concatenateValues)
			{
				List<OldUserSetting> userSettings = allUserSettings.GetUserSettings(settingCode);
				bool flag = userSettings.Count < 1;
				if (flag)
				{
					text = overrideDefaultValue ?? settingCode.GetDefaultValueString();
				}
				else
				{
					List<string> list = new List<string>();
					foreach (OldUserSetting oldUserSetting in userSettings)
					{
						string text2 = oldUserSetting.StringVal ?? "";
						bool flag2 = text2.Length > 0;
						if (flag2)
						{
							string[] array = text2.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
							foreach (string text3 in array)
							{
								string text4 = text3.Trim();
								bool flag3 = text4.Length > 0 && !list.Contains(text4);
								if (flag3)
								{
									list.Add(text4);
								}
							}
						}
					}
					text = string.Join(",", list.ToArray());
				}
			}
			else
			{
				OldUserSetting userSetting = allUserSettings.GetUserSetting(settingCode);
				bool flag4 = userSetting == null;
				if (flag4)
				{
					text = overrideDefaultValue ?? settingCode.GetDefaultValueString();
				}
				else
				{
					text = userSetting.StringVal ?? overrideDefaultValue ?? settingCode.GetDefaultValueString();
				}
			}
			return text;
		}

		// Token: 0x06002F8C RID: 12172 RVA: 0x00036E34 File Offset: 0x00035034
		public static int GetSettingValue_Int(this List<OldUserSetting> allUserSettings, eSettingCode settingCode)
		{
			OldUserSetting userSetting = allUserSettings.GetUserSetting(settingCode);
			bool flag = userSetting == null;
			int num;
			if (flag)
			{
				num = settingCode.GetDefaultValueInt();
			}
			else
			{
				bool flag2 = userSetting.IntVal == 0 && string.IsNullOrEmpty(userSetting.StringVal);
				if (flag2)
				{
					int num2;
					bool flag3 = int.TryParse(userSetting.StringVal, out num2);
					if (flag3)
					{
						return num2;
					}
				}
				num = userSetting.IntVal;
			}
			return num;
		}

		// Token: 0x06002F8D RID: 12173 RVA: 0x00036E9C File Offset: 0x0003509C
		public static bool GetSettingValue_Bool(this List<OldUserSetting> allUserSettings, eSettingCode settingCode)
		{
			return allUserSettings.GetSettingValue_Bool(settingCode, null);
		}

		// Token: 0x06002F8E RID: 12174 RVA: 0x00036EC0 File Offset: 0x000350C0
		public static bool GetSettingValue_Bool(this List<OldUserSetting> allUserSettings, eSettingCode settingCode, bool? defaultValue)
		{
			OldUserSetting userSetting = allUserSettings.GetUserSetting(settingCode);
			bool flag = userSetting == null;
			int num;
			if (flag)
			{
				num = ((defaultValue != null) ? (defaultValue.Value ? 1 : 0) : settingCode.GetDefaultValueInt());
			}
			else
			{
				num = userSetting.IntVal;
			}
			return num == 1;
		}

		// Token: 0x06002F8F RID: 12175 RVA: 0x00036F10 File Offset: 0x00035110
		public static bool? GetSettingValue_BoolWithNullAsDefaultValue(this List<OldUserSetting> allUserSettings, eSettingCode settingCode, bool? defaultValue)
		{
			OldUserSetting userSetting = allUserSettings.GetUserSetting(settingCode);
			bool flag = userSetting == null;
			bool? flag2;
			if (flag)
			{
				flag2 = null;
			}
			else
			{
				int intVal = userSetting.IntVal;
				flag2 = new bool?(intVal == 1);
			}
			return flag2;
		}

		// Token: 0x06002F90 RID: 12176 RVA: 0x00036F54 File Offset: 0x00035154
		public static int GetDefaultValueInt(this eSettingCode settingCode)
		{
			OldUserSettingAttribute attribute = settingCode.GetAttribute<OldUserSettingAttribute>();
			return (attribute != null) ? attribute.DefaultValueInt : 0;
		}

		// Token: 0x06002F91 RID: 12177 RVA: 0x00036F80 File Offset: 0x00035180
		public static string GetDefaultValueString(this eSettingCode settingCode)
		{
			OldUserSettingAttribute attribute = settingCode.GetAttribute<OldUserSettingAttribute>();
			return (attribute == null) ? "" : (attribute.DefaultValueString ?? "");
		}

		// Token: 0x06002F92 RID: 12178 RVA: 0x00036FB8 File Offset: 0x000351B8
		public static OldUserSetting GetUserSetting(this List<OldUserSetting> allUserSettings, eSettingCode settingCode)
		{
			bool flag = allUserSettings == null || allUserSettings.Count < 1;
			OldUserSetting oldUserSetting;
			if (flag)
			{
				oldUserSetting = null;
			}
			else
			{
				List<OldUserSetting> list = allUserSettings.Where<OldUserSetting>((OldUserSetting s) => s.SettingCode == settingCode).ToList<OldUserSetting>();
				bool flag2 = list.Count < 1;
				if (flag2)
				{
					oldUserSetting = null;
				}
				else
				{
					OldUserSetting oldUserSetting2 = list.FirstOrDefault<OldUserSetting>((OldUserSetting g) => g.SettingType == eOldUserSettingType.PersonSetting);
					bool flag3 = oldUserSetting2 != null;
					if (flag3)
					{
						oldUserSetting = oldUserSetting2;
					}
					else
					{
						OldUserSetting oldUserSetting3 = list.FirstOrDefault<OldUserSetting>((OldUserSetting g) => g.SettingType == eOldUserSettingType.GroupSetting);
						bool flag4 = oldUserSetting3 != null;
						if (flag4)
						{
							oldUserSetting = oldUserSetting3;
						}
						else
						{
							oldUserSetting = list[0];
						}
					}
				}
			}
			return oldUserSetting;
		}

		// Token: 0x06002F93 RID: 12179 RVA: 0x00037094 File Offset: 0x00035294
		public static string GetOldUserSettingsDefinitionHtml()
		{
			eOldUserSettingGroup[] array = (eOldUserSettingGroup[])Enum.GetValues(typeof(eOldUserSettingGroup));
			eSettingCode[] array2 = (eSettingCode[])Enum.GetValues(typeof(eSettingCode));
			List<eSettingCode> list = array2.ToList<eSettingCode>();
			List<OldUserSettingWithAttribute> list2 = list.ConvertAll<OldUserSettingWithAttribute>((eSettingCode g) => new OldUserSettingWithAttribute(g));
			List<OldUserSettingGroupWithEnums> list3 = new List<OldUserSettingGroupWithEnums>();
			eOldUserSettingGroup[] array3 = array;
			for (int i = 0; i < array3.Length; i++)
			{
				eOldUserSettingGroup groupEnum = array3[i];
				OldUserSettingGroupAttribute attribute = WebSettingGroupWithEnums.GetAttribute<OldUserSettingGroupAttribute>(groupEnum);
				bool flag = groupEnum != eOldUserSettingGroup.Unknown && attribute != null && !attribute.IsHidden;
				if (flag)
				{
					list3.Add(new OldUserSettingGroupWithEnums(groupEnum, attribute, list2.Where<OldUserSettingWithAttribute>((OldUserSettingWithAttribute g) => g.SettingAttribute != null && !g.SettingAttribute.IsHidden && g.SettingAttribute.Group == groupEnum).ToList<OldUserSettingWithAttribute>()));
				}
			}
			list3.Sort((OldUserSettingGroupWithEnums g1, OldUserSettingGroupWithEnums g2) => (g1.GroupAttribute.DisplayName ?? "").CompareTo(g2.GroupAttribute.DisplayName ?? ""));
			StringBuilder stringBuilder = new StringBuilder();
			foreach (OldUserSettingGroupWithEnums oldUserSettingGroupWithEnums in list3)
			{
				bool flag2 = oldUserSettingGroupWithEnums.Settings.Count > 0;
				if (flag2)
				{
					string text = oldUserSettingGroupWithEnums.GroupAttribute.DisplayName ?? "";
					stringBuilder.AppendFormat("<h1>{0}</h1>", text);
					string text2 = (oldUserSettingGroupWithEnums.GroupAttribute.Description ?? "").Trim();
					bool flag3 = text2.Length > 0;
					if (flag3)
					{
						stringBuilder.AppendFormat("<p><i>{0}</i></p><br />", text2);
					}
					foreach (OldUserSettingWithAttribute oldUserSettingWithAttribute in oldUserSettingGroupWithEnums.Settings)
					{
						string text3 = (oldUserSettingWithAttribute.SettingAttribute.Title ?? "").Trim() + " [" + ((int)oldUserSettingWithAttribute.Setting).ToString() + "]";
						string text4 = oldUserSettingWithAttribute.SettingAttribute.SubGroup ?? "";
						bool flag4 = text4.Length > 0;
						if (flag4)
						{
							bool flag5 = text4.StartsWith("_");
							if (flag5)
							{
								text4 = text4.Substring(1);
							}
							text4 += ": ";
						}
						stringBuilder.AppendFormat("<h3>{0}{1}</h3>", text4, text3);
						text2 = (oldUserSettingWithAttribute.SettingAttribute.Description ?? "").Trim();
						bool flag6 = text2.Length > 0;
						if (flag6)
						{
							stringBuilder.AppendFormat("<p><i>{0}</i></p><br />", text2.Replace("<", "[").Replace(">", "]"));
						}
						else
						{
							stringBuilder.AppendLine("<br />");
						}
					}
				}
			}
			return stringBuilder.ToString();
		}
	}
}
