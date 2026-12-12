using System;
using System.Xml;

namespace Microsoft.Web.Services3.Xml
{
	// Token: 0x02000153 RID: 339
	public abstract class WSESoapHeader
	{
		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000A9E RID: 2718 RVA: 0x0002EB0E File Offset: 0x0002DB0E
		// (set) Token: 0x06000A9F RID: 2719 RVA: 0x0002EB16 File Offset: 0x0002DB16
		public string Actor
		{
			get
			{
				return this._actor;
			}
			set
			{
				this._actor = value;
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000AA0 RID: 2720 RVA: 0x0002EB1F File Offset: 0x0002DB1F
		// (set) Token: 0x06000AA1 RID: 2721 RVA: 0x0002EB27 File Offset: 0x0002DB27
		public bool MustUnderstand
		{
			get
			{
				return this._mustUnderstand;
			}
			set
			{
				this._mustUnderstand = value;
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000AA2 RID: 2722 RVA: 0x0002EB30 File Offset: 0x0002DB30
		// (set) Token: 0x06000AA3 RID: 2723 RVA: 0x0002EB38 File Offset: 0x0002DB38
		public bool DidUnderstand
		{
			get
			{
				return this._didUnderstand;
			}
			set
			{
				this._didUnderstand = value;
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000AA4 RID: 2724 RVA: 0x0002EB41 File Offset: 0x0002DB41
		// (set) Token: 0x06000AA5 RID: 2725 RVA: 0x0002EB4E File Offset: 0x0002DB4E
		public string EncodedMustUnderstand
		{
			get
			{
				return SoapHelper.GetEncodedStringFromBoolean(this._mustUnderstand);
			}
			set
			{
				this._mustUnderstand = SoapHelper.GetBooleanFromEncodedString(value);
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000AA6 RID: 2726 RVA: 0x0002EB5C File Offset: 0x0002DB5C
		// (set) Token: 0x06000AA7 RID: 2727 RVA: 0x0002EB69 File Offset: 0x0002DB69
		public string EncodedRelay
		{
			get
			{
				return SoapHelper.GetEncodedStringFromBoolean(this._relay);
			}
			set
			{
				this._relay = SoapHelper.GetBooleanFromEncodedString(value);
			}
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x0002EB78 File Offset: 0x0002DB78
		protected void GetAttributeXml(XmlDocument document, XmlElement element)
		{
			if (this.Actor != null && this.Actor.Length != 0)
			{
				if (SoapHelper.IsActorNext(new Uri(this.Actor)))
				{
					this.Actor = SoapHelper.GetActorNext(document);
				}
				SoapHelper.SetActorAttribute(document, element, this.Actor);
			}
			if (this.MustUnderstand)
			{
				SoapHelper.SetMustUnderstand(document, element, this.MustUnderstand);
			}
			if (this.Relay)
			{
				SoapHelper.SetRelay(document, element, this.Relay);
			}
		}

		// Token: 0x06000AA9 RID: 2729 RVA: 0x0002EBEF File Offset: 0x0002DBEF
		protected void LoadAttributeXml(XmlElement element)
		{
			this.Actor = SoapHelper.GetActorAttribute(element);
			this.MustUnderstand = SoapHelper.GetMustUnderstand(element);
			this.Relay = SoapHelper.GetRelay(element);
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000AAA RID: 2730 RVA: 0x0002EC15 File Offset: 0x0002DC15
		// (set) Token: 0x06000AAB RID: 2731 RVA: 0x0002EC1D File Offset: 0x0002DC1D
		public bool Relay
		{
			get
			{
				return this._relay;
			}
			set
			{
				this._relay = value;
			}
		}

		// Token: 0x040006E0 RID: 1760
		private string _actor = string.Empty;

		// Token: 0x040006E1 RID: 1761
		private bool _mustUnderstand;

		// Token: 0x040006E2 RID: 1762
		private bool _didUnderstand;

		// Token: 0x040006E3 RID: 1763
		private bool _relay;
	}
}
