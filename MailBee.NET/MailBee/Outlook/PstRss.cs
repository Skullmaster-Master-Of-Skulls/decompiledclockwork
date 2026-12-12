using System;
using System.Collections;
using a.b;
using MailBee.Mime;

namespace MailBee.Outlook
{
	/// <summary>
	/// Represents an RSS item.
	/// </summary>
	/// <remarks>Use <see cref="T:MailBee.Outlook.PstReader" /> class to parse .PST files and extract data from them.</remarks>
	// Token: 0x020005B9 RID: 1465
	public class PstRss : PstItem
	{
		// Token: 0x0600312A RID: 12586 RVA: 0x000E6A60 File Offset: 0x000E5A60
		internal PstRss(h5 A_0)
			: base(A_0)
		{
			this.c = "X-Rss-";
			this.b["PostRssChannel"] = A_0.f();
			this.b["PostRssChannelLink"] = A_0.b();
			this.b["PostRssItemLink"] = A_0.d();
			this.b["PostRssItemHash"] = A_0.e();
			this.b["PostRssItemGuid"] = A_0.a();
			this.b["PostRssItemXml"] = A_0.c();
			this.b["PostRssSubscription"] = A_0.g();
		}

		/// <summary>
		/// Gets the PST type of this object.
		/// </summary>
		/// <value>Returns <see cref="F:MailBee.Outlook.PstItemType.Rss" />.</value>
		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x0600312B RID: 12587 RVA: 0x000E6B1E File Offset: 0x000E5B1E
		public override PstItemType PstType
		{
			get
			{
				return base.PstType;
			}
		}

		/// <summary>
		/// Gets PST object fields collection.
		/// </summary>
		/// <remarks>
		/// <para>The below are PST fields keys for RSS items. Each key represents a particular property of this PST item. Most values
		/// are optional so that you need to check if the particular key exists with <see cref="M:System.Collections.Hashtable.ContainsKey(System.Object)" /> method (<c>Hashtable.ContainsKey</c>).</para>
		/// <para><list type="table">
		/// <listheader><term>Name</term><term>Type</term></listheader>
		/// <item><description>PostRssChannel</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>PostRssChannelLink</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>PostRssItemLink</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>PostRssItemHash</description><description><see cref="T:System.Int32" /></description></item>
		/// <item><description>PostRssItemGuid</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>PostRssItemXml</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>PostRssSubscription</description><description><see cref="T:System.String" /></description></item>
		/// </list></para>
		/// <para>When you get this PST object as <see cref="T:MailBee.Mime.MailMessage" /> using <see cref="M:MailBee.Outlook.PstRss.GetAsMailMessage" /> method,
		/// these fields will be added to the resulting message as "X-Rss-" + PstFieldName headers. Example is "X-Rss-PostRssChannel".
		/// Each field value will be converted into a string.</para>
		/// </remarks>
		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x0600312C RID: 12588 RVA: 0x000E6B26 File Offset: 0x000E5B26
		public override Hashtable PstFields
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>
		/// Gets this PST object as <see cref="T:MailBee.Mime.MailMessage" /> object.
		/// </summary>
		/// <returns>A <see cref="T:MailBee.Mime.MailMessage" /> object with "X-Rss" headers set.</returns>
		/// <remarks>This method is useful if you want to work with this RSS item as a <see cref="T:MailBee.Mime.MailMessage" /> object
		/// (for instance, if you want to save it into an .EML file). This method produces an empty mail message and adds all the
		/// <see cref="P:MailBee.Outlook.PstRss.PstFields" /> as the message headers.</remarks>
		// Token: 0x0600312D RID: 12589 RVA: 0x000E6B30 File Offset: 0x000E5B30
		public override MailMessage GetAsMailMessage()
		{
			MailMessage mailMessage = new MailMessage();
			return base.a(mailMessage);
		}

		/// <summary>
		/// Gets the PST ID of this item.
		/// </summary>
		/// <value>The integer value which uniquely identifies this item in the .PST file.</value>
		/// <remarks>You can use <see cref="M:MailBee.Outlook.PstReader.GetItemByID(System.Int32)" /> method to directly access this item via ID.</remarks>
		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x0600312E RID: 12590 RVA: 0x000E6B4A File Offset: 0x000E5B4A
		public override int PstID
		{
			get
			{
				return base.PstID;
			}
		}
	}
}
