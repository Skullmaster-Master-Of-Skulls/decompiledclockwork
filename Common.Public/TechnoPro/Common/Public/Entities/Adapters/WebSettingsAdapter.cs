using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TechnoPro.Common.Public.Entities.Settings;

namespace TechnoPro.Common.Public.Entities.Adapters
{
	// Token: 0x020005D1 RID: 1489
	public static class WebSettingsAdapter
	{
		// Token: 0x06002FDD RID: 12253 RVA: 0x0003AF20 File Offset: 0x00039120
		public static string GetWebSettingsDefinitionHtml()
		{
			Group[] array = (Group[])Enum.GetValues(typeof(Group));
			Setting[] array2 = (Setting[])Enum.GetValues(typeof(Setting));
			List<Setting> list = array2.ToList<Setting>();
			List<WebSettingWithAttribute> list2 = list.ConvertAll<WebSettingWithAttribute>((Setting g) => new WebSettingWithAttribute(g));
			List<WebSettingGroupWithEnums> list3 = new List<WebSettingGroupWithEnums>();
			Group[] array3 = array;
			for (int i = 0; i < array3.Length; i++)
			{
				Group groupEnum = array3[i];
				GroupDataAttribute attribute = WebSettingGroupWithEnums.GetAttribute<GroupDataAttribute>(groupEnum);
				bool flag = groupEnum != Group.UNKNOWN && attribute != null && attribute.IsActive;
				if (flag)
				{
					list3.Add(new WebSettingGroupWithEnums(groupEnum, attribute, list2.Where<WebSettingWithAttribute>((WebSettingWithAttribute g) => g.IsValid && !g.IsHidden && g.Group == groupEnum).ToList<WebSettingWithAttribute>()));
				}
			}
			list3.Sort((WebSettingGroupWithEnums g1, WebSettingGroupWithEnums g2) => (g1.GroupDataAttribute.Name ?? "").CompareTo(g2.GroupDataAttribute.Name ?? ""));
			StringBuilder stringBuilder = new StringBuilder();
			foreach (WebSettingGroupWithEnums webSettingGroupWithEnums in list3)
			{
				bool flag2 = webSettingGroupWithEnums.GroupItems.Count > 0;
				if (flag2)
				{
					string text = webSettingGroupWithEnums.GroupDataAttribute.Name ?? "";
					stringBuilder.AppendFormat("<h1>{0}</h1>", text);
					string text2 = webSettingGroupWithEnums.GroupDataAttribute.Description;
					bool flag3 = !string.IsNullOrEmpty(text2);
					if (flag3)
					{
						stringBuilder.AppendFormat("<p><i>{0}</i></p><br />", text2);
					}
					foreach (WebSettingWithAttribute webSettingWithAttribute in webSettingGroupWithEnums.GroupItems)
					{
						string text3 = webSettingWithAttribute.Name ?? "";
						string text4 = webSettingWithAttribute.SubGroup ?? "";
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
						text2 = webSettingWithAttribute.Description;
						bool flag6 = !string.IsNullOrEmpty(text2);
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
