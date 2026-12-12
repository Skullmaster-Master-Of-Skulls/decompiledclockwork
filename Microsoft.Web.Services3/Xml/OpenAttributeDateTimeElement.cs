using System;
using System.Globalization;
using System.Xml;

namespace Microsoft.Web.Services3.Xml
{
	// Token: 0x02000260 RID: 608
	public abstract class OpenAttributeDateTimeElement : OpenAttributeElement
	{
		// Token: 0x060011A0 RID: 4512 RVA: 0x0004D678 File Offset: 0x0004C678
		protected OpenAttributeDateTimeElement()
		{
			this._dateTime = DateTime.MinValue;
		}

		// Token: 0x060011A1 RID: 4513 RVA: 0x0004D68B File Offset: 0x0004C68B
		protected OpenAttributeDateTimeElement(DateTime dateTime)
		{
			this._dateTime = ((dateTime == DateTime.MaxValue) ? dateTime : dateTime.ToUniversalTime());
		}

		// Token: 0x060011A2 RID: 4514 RVA: 0x0004D6B0 File Offset: 0x0004C6B0
		protected void GetXmlElements(XmlDocument document, XmlElement element)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			element.InnerText = XmlConvert.ToString(this._dateTime, "yyyy-MM-ddTHH:mm:ssZ");
		}

		// Token: 0x060011A3 RID: 4515 RVA: 0x0004D6E4 File Offset: 0x0004C6E4
		protected void LoadXmlElements(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.ChildNodes.Count > 1)
			{
				throw new FormatException(SR.GetString("WSE907", new object[] { element.LocalName }));
			}
			if (element.ChildNodes.Count == 1 && !(element.FirstChild is XmlText))
			{
				throw new FormatException(SR.GetString("WSE907", new object[] { element.LocalName }));
			}
			if (!element.InnerXml.EndsWith("Z", StringComparison.Ordinal))
			{
				throw new FormatException(SR.GetString("WSE063", new object[] { element.InnerText }));
			}
			DateTime dateTime = Convert.ToDateTime(element.InnerXml, CultureInfo.InvariantCulture);
			this._dateTime = ((dateTime == DateTime.MaxValue) ? dateTime : dateTime.ToUniversalTime());
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x060011A4 RID: 4516 RVA: 0x0004D7CC File Offset: 0x0004C7CC
		// (set) Token: 0x060011A5 RID: 4517 RVA: 0x0004D7F2 File Offset: 0x0004C7F2
		public DateTime Value
		{
			get
			{
				if (!(this._dateTime == DateTime.MaxValue))
				{
					return this._dateTime.ToLocalTime();
				}
				return this._dateTime;
			}
			set
			{
				this._dateTime = ((value == DateTime.MaxValue) ? value : value.ToUniversalTime());
			}
		}

		// Token: 0x04000AA6 RID: 2726
		private DateTime _dateTime;
	}
}
