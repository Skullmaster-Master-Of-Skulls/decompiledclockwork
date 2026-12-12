using System;
using System.Xml.Linq;
using TechnoPro.ClockWorkServer.Contracts.DTO.Notifications.MultiUserSimulatenousAccess;

namespace TechnoPro.ClockWorkServer.Contracts.DTO.Adapters
{
	// Token: 0x02000C89 RID: 3209
	public static class NotificationAdapters
	{
		// Token: 0x060042DB RID: 17115 RVA: 0x000226E0 File Offset: 0x000208E0
		public static MultiAccessInfo GetMultiAccessInfoFromString(this string s)
		{
			MultiAccessInfo multiAccessInfo;
			try
			{
				XDocument xdocument = XDocument.Parse(s);
				XElement xelement = xdocument.Element("multiaccessinfo");
				XElement xelement2 = xelement.Element("context");
				XAttribute xattribute = xelement.Attribute("accesstype");
				XAttribute xattribute2 = xelement.Attribute("who");
				XAttribute xattribute3 = xelement.Attribute("whoname");
				XAttribute xattribute4 = xelement2.Attribute("pid");
				XAttribute xattribute5 = xelement2.Attribute("appid");
				XAttribute xattribute6 = xelement2.Attribute("screennum");
				string text = ((xattribute == null) ? "" : (xattribute.Value ?? ""));
				eMultiAccessType eMultiAccessType = ((string.IsNullOrEmpty(text) || !Enum.IsDefined(typeof(eMultiAccessType), text)) ? eMultiAccessType.Unknown : ((eMultiAccessType)Enum.Parse(typeof(eMultiAccessType), text)));
				multiAccessInfo = new MultiAccessInfo
				{
					AccessType = eMultiAccessType,
					WhoIsAccessingDisplayName = ((xattribute3 == null) ? "" : (xattribute3.Value ?? "")),
					WhoIsAccessingPersonId = NotificationAdapters.ParseIntFromAttribute(xattribute2, 0),
					Context = new MultiAccessContext
					{
						StudentPersonId = NotificationAdapters.ParseIntFromAttribute(xattribute4, 0),
						ScreenNum = NotificationAdapters.ParseIntFromAttribute(xattribute6, 0),
						AppointmentId = NotificationAdapters.ParseIntFromAttribute(xattribute5, 0)
					}
				};
			}
			catch
			{
				multiAccessInfo = null;
			}
			return multiAccessInfo;
		}

		// Token: 0x060042DC RID: 17116 RVA: 0x00022878 File Offset: 0x00020A78
		private static int ParseIntFromAttribute(XAttribute attr, int defaultValue = 0)
		{
			int num;
			bool flag = attr == null || string.IsNullOrEmpty(attr.Value) || !int.TryParse(attr.Value, out num);
			if (flag)
			{
				num = defaultValue;
			}
			return num;
		}

		// Token: 0x060042DD RID: 17117 RVA: 0x000228B4 File Offset: 0x00020AB4
		public static string GetStringFromMultiAccessInfo(this MultiAccessInfo multiAccessInfo)
		{
			bool flag = multiAccessInfo == null;
			string text;
			if (flag)
			{
				text = "";
			}
			else
			{
				XElement xelement = new XElement("multiaccessinfo", new object[]
				{
					new XAttribute("accesstype", multiAccessInfo.AccessType.ToString()),
					new XAttribute("who", multiAccessInfo.WhoIsAccessingPersonId.ToString()),
					new XAttribute("whoname", multiAccessInfo.WhoIsAccessingDisplayName ?? ""),
					new XElement("context", new object[]
					{
						new XAttribute("pid", (multiAccessInfo.Context == null) ? "" : multiAccessInfo.Context.StudentPersonId.ToString()),
						new XAttribute("appid", (multiAccessInfo.Context == null) ? "" : multiAccessInfo.Context.AppointmentId.ToString()),
						new XAttribute("screennum", (multiAccessInfo.Context == null) ? "" : multiAccessInfo.Context.ScreenNum.ToString())
					})
				});
				text = xelement.ToString();
			}
			return text;
		}
	}
}
