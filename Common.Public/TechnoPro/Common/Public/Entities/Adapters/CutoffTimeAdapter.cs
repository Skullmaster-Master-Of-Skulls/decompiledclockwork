using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using TechnoPro.Common.Public.Adapters;
using TechnoPro.Common.Public.Entities.AppointmentBookingStudent;

namespace TechnoPro.Common.Public.Entities.Adapters
{
	// Token: 0x020005BC RID: 1468
	public static class CutoffTimeAdapter
	{
		// Token: 0x06002F5E RID: 12126 RVA: 0x00034F14 File Offset: 0x00033114
		public static CutoffTime CutoffTimeFromXElement(this XElement xe)
		{
			bool flag = xe == null;
			CutoffTime cutoffTime;
			if (flag)
			{
				cutoffTime = null;
			}
			else
			{
				XAttribute xattribute = xe.Attribute("enabled");
				XAttribute xattribute2 = xe.Attribute("amount");
				XAttribute xattribute3 = xe.Attribute("interval");
				int num = ((xattribute3 == null) ? 0 : (xattribute3.Value ?? "").GetIntFromString(0));
				eTimeInterval eTimeInterval = (eTimeInterval)(Enum.IsDefined(typeof(eTimeInterval), num) ? num : 1);
				cutoffTime = new CutoffTime
				{
					Enabled = (xattribute != null && "1yestrue".IndexOf(xattribute.Value ?? "", StringComparison.Ordinal) >= 0),
					Amount = ((xattribute2 == null) ? 0 : (xattribute2.Value ?? "").GetIntFromString(0)),
					Interval = eTimeInterval
				};
			}
			return cutoffTime;
		}

		// Token: 0x06002F5F RID: 12127 RVA: 0x00035004 File Offset: 0x00033204
		public static CutoffTime CutoffTimeFromXml(this string xml)
		{
			bool flag = string.IsNullOrEmpty(xml);
			CutoffTime cutoffTime;
			if (flag)
			{
				cutoffTime = new CutoffTime
				{
					Enabled = false
				};
			}
			else
			{
				int num;
				bool flag2 = !xml.Contains("<cutofftimes>") && !string.IsNullOrEmpty(xml) && int.TryParse(xml, out num);
				if (flag2)
				{
					cutoffTime = new CutoffTime
					{
						Enabled = true,
						Amount = num,
						Interval = eTimeInterval.Days
					};
				}
				else
				{
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.LoadXml(xml);
					XPathNavigator xpathNavigator = xmlDocument.CreateNavigator();
					xpathNavigator.MoveToRoot();
					CutoffTime cutoffTime2 = new CutoffTime();
					bool flag3 = xpathNavigator.HasChildren && xpathNavigator.MoveToFirstChild() && xpathNavigator.HasChildren && xpathNavigator.MoveToFirstChild() && xpathNavigator.HasAttributes && xpathNavigator.MoveToFirstAttribute();
					if (flag3)
					{
						do
						{
							string text = xpathNavigator.Name.ToLower();
							string value = xpathNavigator.Value;
							string text2 = text;
							string text3 = text2;
							if (!(text3 == "enabled"))
							{
								if (!(text3 == "amount"))
								{
									if (text3 == "interval")
									{
										int num2;
										bool flag4 = int.TryParse(value, out num2) && Enum.IsDefined(typeof(eTimeInterval), num2);
										if (flag4)
										{
											cutoffTime2.Interval = (eTimeInterval)num2;
										}
									}
								}
								else
								{
									int num2;
									cutoffTime2.Amount = ((!int.TryParse(value, out num2)) ? 0 : num2);
								}
							}
							else
							{
								cutoffTime2.Enabled = "1yestrue".IndexOf(value, StringComparison.Ordinal) >= 0;
							}
						}
						while (xpathNavigator.MoveToNextAttribute());
					}
					cutoffTime = cutoffTime2;
				}
			}
			return cutoffTime;
		}

		// Token: 0x06002F60 RID: 12128 RVA: 0x000351A8 File Offset: 0x000333A8
		public static XElement CutoffTimeToXmlElement(this CutoffTime cutoffTime)
		{
			XElement xelement = new XElement("cutofftime");
			cutoffTime.CutoffTimeToXElement(ref xelement);
			return xelement;
		}

		// Token: 0x06002F61 RID: 12129 RVA: 0x000351D4 File Offset: 0x000333D4
		public static void CutoffTimeToXElement(this CutoffTime cutoffTime, ref XElement cutofftimeElement)
		{
			cutofftimeElement.Add(new object[]
			{
				new XAttribute("enabled", (cutoffTime == null) ? "0" : (cutoffTime.Enabled ? "1" : "0")),
				new XAttribute("amount", ((cutoffTime != null) ? cutoffTime.Amount.ToString() : null) ?? ""),
				new XAttribute("interval", (cutoffTime == null) ? "" : ((int)cutoffTime.Interval).ToString())
			});
		}

		// Token: 0x06002F62 RID: 12130 RVA: 0x0003527C File Offset: 0x0003347C
		public static string CutoffTimeToXml(this CutoffTime cutoffTime)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml("<cutofftimes></cutofftimes>");
			XmlElement xmlElement = xmlDocument.CreateElement("cutofftime");
			XmlNode xmlNode = xmlElement;
			xmlDocument.DocumentElement.AppendChild(xmlNode);
			CutoffTimeAdapter.AppendXmlAttribute(xmlDocument, ref xmlNode, "enabled", cutoffTime.Enabled ? "1" : "0");
			CutoffTimeAdapter.AppendXmlAttribute(xmlDocument, ref xmlNode, "amount", cutoffTime.Amount.ToString());
			CutoffTimeAdapter.AppendXmlAttribute(xmlDocument, ref xmlNode, "interval", ((int)cutoffTime.Interval).ToString());
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder));
			xmlTextWriter.Formatting = Formatting.Indented;
			xmlDocument.WriteTo(xmlTextWriter);
			xmlTextWriter.Flush();
			return stringBuilder.ToString();
		}

		// Token: 0x06002F63 RID: 12131 RVA: 0x0003534C File Offset: 0x0003354C
		private static void AppendXmlAttribute(XmlDocument doc, ref XmlNode node, string attributeTitle, string attributeValue)
		{
			XmlAttribute xmlAttribute = doc.CreateAttribute(attributeTitle);
			xmlAttribute.Value = attributeValue;
			XmlAttributeCollection attributes = node.Attributes;
			if (attributes != null)
			{
				attributes.Append(xmlAttribute);
			}
		}

		// Token: 0x06002F64 RID: 12132 RVA: 0x00035380 File Offset: 0x00033580
		public static bool? IsRightNowBeforeCutoffTime(this CutoffTime cutoffTime, DateTime contextDateTime)
		{
			DateTime? minimumDateForBeforeTypeCutoff = cutoffTime.GetMinimumDateForBeforeTypeCutoff();
			bool flag = minimumDateForBeforeTypeCutoff == null;
			bool? flag2;
			if (flag)
			{
				flag2 = null;
			}
			else
			{
				flag2 = new bool?(contextDateTime >= minimumDateForBeforeTypeCutoff.Value);
			}
			return flag2;
		}

		// Token: 0x06002F65 RID: 12133 RVA: 0x000353C8 File Offset: 0x000335C8
		public static DateTime? GetMinimumDateForBeforeTypeCutoff(this CutoffTime cutoffTime)
		{
			DateTime? dateTime2;
			if (!cutoffTime.Enabled)
			{
				DateTime? dateTime = null;
				dateTime2 = dateTime;
			}
			else
			{
				DateTime? dateTime = CutoffTimeAdapter.AddOrSubtractDate(cutoffTime.Interval, cutoffTime.Amount, -1);
				dateTime2 = ((dateTime != null) ? new DateTime?(dateTime.GetValueOrDefault().AddSeconds(1.0)) : null);
			}
			return dateTime2;
		}

		// Token: 0x06002F66 RID: 12134 RVA: 0x00035434 File Offset: 0x00033634
		public static DateTime? GetMaximumDateForAfterTypeCutoff(this CutoffTime cutoffTime)
		{
			return cutoffTime.Enabled ? CutoffTimeAdapter.AddOrSubtractDate(cutoffTime.Interval, cutoffTime.Amount, 1) : null;
		}

		// Token: 0x06002F67 RID: 12135 RVA: 0x0003546C File Offset: 0x0003366C
		public static string GetCutoffTimeDescription(this CutoffTime cutoffTime)
		{
			bool flag = cutoffTime == null;
			string text;
			if (flag)
			{
				text = string.Empty;
			}
			else
			{
				text = string.Format("{0} {1}(s)", cutoffTime.Amount, cutoffTime.Interval);
			}
			return text;
		}

		// Token: 0x06002F68 RID: 12136 RVA: 0x000354B0 File Offset: 0x000336B0
		private static DateTime? ProcessDateResult(DateTime dt, int direction, bool ignoreTimeComponent)
		{
			bool flag = !ignoreTimeComponent;
			DateTime? dateTime;
			if (flag)
			{
				dateTime = new DateTime?(dt);
			}
			else
			{
				dt = ((direction < 1) ? dt.AddSeconds(-1.0) : dt.AddDays(1.0).AddSeconds(-1.0));
				dateTime = new DateTime?(dt);
			}
			return dateTime;
		}

		// Token: 0x06002F69 RID: 12137 RVA: 0x00035514 File Offset: 0x00033714
		private static DateTime? AddOrSubtractDate(eTimeInterval theInterval, int amount, int direction)
		{
			bool flag = theInterval == eTimeInterval.Hours;
			if (flag)
			{
				theInterval = eTimeInterval.Minutes;
				amount *= 60;
			}
			TimeIntervalAttribute attribute = theInterval.GetAttribute<TimeIntervalAttribute>();
			bool flag2 = attribute != null && attribute.IgnoreTimeComponent;
			DateTime dateTime = (flag2 ? DateTime.Now.Date : DateTime.Now);
			DateTime? dateTime2;
			switch (theInterval)
			{
			case eTimeInterval.Days:
				dateTime2 = CutoffTimeAdapter.ProcessDateResult(dateTime.AddDays((double)(amount * -(double)direction)), direction, flag2);
				break;
			case eTimeInterval.WeekDays:
				dateTime2 = CutoffTimeAdapter.ProcessDateResult(CutoffTimeAdapter.AddWeekdays(dateTime, amount * -direction), direction, flag2);
				break;
			case eTimeInterval.Months:
				dateTime2 = CutoffTimeAdapter.ProcessDateResult(dateTime.AddMonths(amount * -direction), direction, flag2);
				break;
			case eTimeInterval.Years:
				dateTime2 = CutoffTimeAdapter.ProcessDateResult(dateTime.AddYears(amount * -direction), direction, flag2);
				break;
			case eTimeInterval.Minutes:
				dateTime2 = CutoffTimeAdapter.ProcessDateResult(dateTime.AddMinutes((double)(amount * -(double)direction)), direction, flag2);
				break;
			default:
				throw new ArgumentOutOfRangeException("theInterval", theInterval, null);
			}
			return dateTime2;
		}

		// Token: 0x06002F6A RID: 12138 RVA: 0x00035610 File Offset: 0x00033810
		private static DateTime AddWeekdays(DateTime date, int numWeekdays)
		{
			DateTime dateTime = date.Date;
			int num = ((numWeekdays < 0) ? (-1) : 1);
			int i = Math.Abs(numWeekdays);
			while (i > 0)
			{
				dateTime = dateTime.AddDays((double)num);
				DayOfWeek dayOfWeek = dateTime.DayOfWeek;
				bool flag = dayOfWeek != DayOfWeek.Saturday && dayOfWeek > DayOfWeek.Sunday;
				if (flag)
				{
					i--;
				}
			}
			return dateTime;
		}
	}
}
