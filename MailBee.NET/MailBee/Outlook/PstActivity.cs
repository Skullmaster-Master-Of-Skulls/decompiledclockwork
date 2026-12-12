using System;
using System.Collections;
using a.b;
using MailBee.Mime;

namespace MailBee.Outlook
{
	/// <summary>
	/// Represents an Activity item.
	/// </summary>
	/// <remarks>Use <see cref="T:MailBee.Outlook.PstReader" /> class to parse .PST files and extract data from them.</remarks>
	// Token: 0x020005AB RID: 1451
	public class PstActivity : PstItem
	{
		// Token: 0x060030D4 RID: 12500 RVA: 0x000E400C File Offset: 0x000E300C
		internal PstActivity(fm A_0)
			: base(A_0)
		{
			this.c = "X-Activity-";
			this.b["LogType"] = A_0.g();
			this.b["LogStart"] = A_0.f();
			this.b["LogDuration"] = A_0.j();
			this.b["LogEnd"] = A_0.h();
			this.b["LogFlags"] = A_0.a();
			this.b["DocumentPrinted"] = A_0.i();
			this.b["DocumentSaved"] = A_0.b();
			this.b["DocumentRouted"] = A_0.c();
			this.b["DocumentPosted"] = A_0.d();
			this.b["LogTypeDesc"] = A_0.e();
		}

		/// <summary>
		/// Gets the PST type of this object.
		/// </summary>
		/// <value>Returns <see cref="F:MailBee.Outlook.PstItemType.Activity" />.</value>
		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x060030D5 RID: 12501 RVA: 0x000E412F File Offset: 0x000E312F
		public override PstItemType PstType
		{
			get
			{
				return base.PstType;
			}
		}

		/// <summary>
		/// Gets the PST object fields collection.
		/// </summary>
		/// <remarks>
		/// <para>The below are PST fields keys for Activity items. Each key represents a particular property of this PST item. Most values
		/// are optional so that you need to check if the particular key exists with <see cref="M:System.Collections.Hashtable.ContainsKey(System.Object)" /> method (<c>Hashtable.ContainsKey</c>).</para>
		/// <para><list type="table">
		/// <listheader><term>Name</term><term>Type</term></listheader>
		/// <item><description>LogType</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>LogStart</description><description><see cref="T:System.DateTime" /></description></item>
		/// <item><description>LogDuration</description><description><see cref="T:System.Int32" /></description></item>
		/// <item><description>LogEnd</description><description><see cref="T:System.DateTime" /></description></item>
		/// <item><description>LogFlags</description><description><see cref="T:System.Int32" /></description></item>
		/// <item><description>DocumentPrinted</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>DocumentSaved</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>DocumentRouted</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>DocumentPosted</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>LogTypeDesc</description><description><see cref="T:System.String" /></description></item>
		/// </list></para>
		/// <para>When you get this PST object as <see cref="T:MailBee.Mime.MailMessage" /> using <see cref="M:MailBee.Outlook.PstActivity.GetAsMailMessage" /> method,
		/// these fields will be added to the resulting message as "X-Activity-" + PstFieldName headers. Example is "X-Activity-LogType".
		/// Each field value will be converted into a string.</para>
		/// </remarks>
		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x060030D6 RID: 12502 RVA: 0x000E4137 File Offset: 0x000E3137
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
		/// <returns>A <see cref="T:MailBee.Mime.MailMessage" /> object with "X-Activity" headers set.</returns>
		/// <remarks>This method is useful if you want to work with this Activity item as a <see cref="T:MailBee.Mime.MailMessage" /> object
		/// (for instance, if you want to save it into an .EML file). This method produces an empty mail message and adds all the
		/// <see cref="P:MailBee.Outlook.PstActivity.PstFields" /> as the message headers.</remarks>
		// Token: 0x060030D7 RID: 12503 RVA: 0x000E4140 File Offset: 0x000E3140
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
		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x060030D8 RID: 12504 RVA: 0x000E415A File Offset: 0x000E315A
		public override int PstID
		{
			get
			{
				return base.PstID;
			}
		}
	}
}
