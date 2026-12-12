using System;
using System.Collections;
using System.IO;
using System.Xml;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Referral
{
	// Token: 0x02000154 RID: 340
	public class ReferralCollection : WSESoapHeader, ICollection, IEnumerable, IXmlElement
	{
		// Token: 0x06000AAD RID: 2733 RVA: 0x0002EC39 File Offset: 0x0002DC39
		public ReferralCollection()
		{
			base.Actor = SoapHelper.DefaultSoap.ActorNext;
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x0002EC5C File Offset: 0x0002DC5C
		internal ReferralCollection Clone()
		{
			ReferralCollection referralCollection = new ReferralCollection();
			referralCollection.Actor = base.Actor;
			foreach (object obj in this._referrals.Values)
			{
				Referral referral = (Referral)obj;
				referralCollection.Add(referral);
			}
			return referralCollection;
		}

		// Token: 0x1700024F RID: 591
		public Referral this[Uri refId]
		{
			get
			{
				if (null == refId)
				{
					throw new ArgumentNullException("refId");
				}
				return this._referrals[refId] as Referral;
			}
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x0002ECF8 File Offset: 0x0002DCF8
		public void Add(Referral referral)
		{
			if (referral == null)
			{
				throw new ArgumentNullException("referral");
			}
			referral.CheckValid();
			if (this._referrals.Contains(referral.RefId))
			{
				throw new ArgumentException(SR.GetString("WSE623", new object[] { referral.RefId }), "referral");
			}
			this._referrals.Add(referral.RefId, referral);
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x0002ED64 File Offset: 0x0002DD64
		public void AddRange(Referral[] referrals)
		{
			if (referrals == null)
			{
				throw new ArgumentNullException("referrals");
			}
			foreach (Referral referral in referrals)
			{
				this.Add(referral);
			}
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x0002ED9A File Offset: 0x0002DD9A
		public void Clear()
		{
			this._referrals.Clear();
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x0002EDA7 File Offset: 0x0002DDA7
		public bool Contains(Referral referral)
		{
			if (referral == null)
			{
				throw new ArgumentNullException("referral");
			}
			return this.Contains(referral.RefId);
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x0002EDC3 File Offset: 0x0002DDC3
		public bool Contains(Uri refId)
		{
			if (null == refId)
			{
				throw new ArgumentNullException("refId");
			}
			return this._referrals.Contains(refId);
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x0002EDE5 File Offset: 0x0002DDE5
		void ICollection.CopyTo(Array array, int index)
		{
			this._referrals.Values.CopyTo(array, index);
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x0002EDF9 File Offset: 0x0002DDF9
		public void CopyTo(Referral[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000AB7 RID: 2743 RVA: 0x0002EE03 File Offset: 0x0002DE03
		public int Count
		{
			get
			{
				return this._referrals.Count;
			}
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x0002EE10 File Offset: 0x0002DE10
		public IEnumerator GetEnumerator()
		{
			return this._referrals.Values.GetEnumerator();
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000AB9 RID: 2745 RVA: 0x0002EE22 File Offset: 0x0002DE22
		public bool IsSynchronized
		{
			get
			{
				return this._referrals.IsSynchronized;
			}
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x0002EE2F File Offset: 0x0002DE2F
		public void Remove(Referral referral)
		{
			if (referral == null)
			{
				throw new ArgumentNullException("referral");
			}
			this.Remove(referral.RefId);
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x0002EE4B File Offset: 0x0002DE4B
		public void Remove(Uri refId)
		{
			if (null == refId)
			{
				throw new ArgumentNullException("refId");
			}
			this._referrals.Remove(refId);
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000ABC RID: 2748 RVA: 0x0002EE6D File Offset: 0x0002DE6D
		public object SyncRoot
		{
			get
			{
				return this._referrals.SyncRoot;
			}
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x0002EE7C File Offset: 0x0002DE7C
		public XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("r", "referrals", "http://schemas.xmlsoap.org/ws/2001/10/referral");
			base.GetAttributeXml(document, xmlElement);
			foreach (object obj in this._referrals.Values)
			{
				Referral referral = (Referral)obj;
				XmlElement xml = referral.GetXml(document);
				xmlElement.AppendChild(document.ImportNode(xml, true));
			}
			return xmlElement;
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x0002EF1C File Offset: 0x0002DF1C
		internal void Load(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(stream);
			this.LoadXml(xmlDocument.DocumentElement);
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x0002EF50 File Offset: 0x0002DF50
		public void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "referrals" || element.NamespaceURI != "http://schemas.xmlsoap.org/ws/2001/10/referral")
			{
				throw new ArgumentException(SR.GetString("WSE621", new object[] { "<referrals>", element.LocalName }));
			}
			base.LoadAttributeXml(element);
			if (element.HasChildNodes)
			{
				foreach (object obj in element.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode is XmlElement)
					{
						XmlElement xmlElement = xmlNode as XmlElement;
						string namespaceURI;
						string localName;
						if ((namespaceURI = xmlElement.NamespaceURI) != null && namespaceURI == "http://schemas.xmlsoap.org/ws/2001/10/referral" && (localName = xmlElement.LocalName) != null && localName == "ref")
						{
							this.Add(new Referral(xmlElement));
						}
					}
				}
			}
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x0002F060 File Offset: 0x0002E060
		internal void Save(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			XmlDocument xmlDocument = new XmlDocument();
			XmlElement xmlElement = xmlDocument.CreateElement("r", "referrals", "http://schemas.xmlsoap.org/ws/2001/10/referral");
			xmlDocument.AppendChild(xmlElement);
			ArrayList arrayList = new ArrayList();
			foreach (object obj in this._referrals.Values)
			{
				Referral referral = (Referral)obj;
				if (!referral.Expired)
				{
					xmlElement.AppendChild(referral.GetXmlInternal(xmlDocument));
				}
				else
				{
					arrayList.Add(referral);
				}
			}
			foreach (object obj2 in arrayList)
			{
				Referral referral2 = (Referral)obj2;
				this._referrals.Remove(referral2.RefId);
			}
			stream.Position = 0L;
			stream.SetLength(0L);
			xmlDocument.Save(stream);
		}

		// Token: 0x040006E4 RID: 1764
		private Hashtable _referrals = new Hashtable();
	}
}
