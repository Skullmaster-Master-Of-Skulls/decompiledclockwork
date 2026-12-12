using System;
using System.Collections;
using System.Text;
using a.b;
using MailBee.Mime;

namespace MailBee.Outlook
{
	/// <summary>
	/// Represents a distribution list.
	/// </summary>
	/// <remarks>Use <see cref="T:MailBee.Outlook.PstReader" /> class to parse .PST files and extract data from them.</remarks>
	// Token: 0x020005B0 RID: 1456
	public class PstDistList : PstItem
	{
		// Token: 0x060030F5 RID: 12533 RVA: 0x000E61BA File Offset: 0x000E51BA
		internal PstDistList(el A_0)
			: base(A_0)
		{
			this.c = "X-DistList-";
			this.b["DisplayName"] = A_0.kn();
		}

		/// <summary>
		/// Gets the PST type of this object.
		/// </summary>
		/// <value>Returns <see cref="F:MailBee.Outlook.PstItemType.DistList" />.</value>
		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x060030F6 RID: 12534 RVA: 0x000E61E4 File Offset: 0x000E51E4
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
		/// <para>The below are PST fields keys for DistList items. Each key represents a particular property of this PST item. Most values
		/// are optional so that you need to check if the particular key exists with <see cref="M:System.Collections.Hashtable.ContainsKey(System.Object)" /> method (<c>Hashtable.ContainsKey</c>).</para>
		/// <para><list type="table">
		/// <listheader><term>Name</term><term>Type</term></listheader>
		/// <item><description>DisplayName</description><description><see cref="T:System.String" /></description></item>
		/// </list></para>
		/// <para>When you get this PST object as <see cref="T:MailBee.Mime.MailMessage" /> using <see cref="M:MailBee.Outlook.PstDistList.GetAsMailMessage" /> method,
		/// these fields will be added to the resulting message as "X-DistList-" + PstFieldName headers. Example is "X-DistList-DisplayName".
		/// Each field value will be converted into a string.</para>
		/// </remarks>
		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x060030F7 RID: 12535 RVA: 0x000E61EC File Offset: 0x000E51EC
		public override Hashtable PstFields
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>
		/// Gets the PST ID of this item.
		/// </summary>
		/// <value>The integer value which uniquely identifies this item in the .PST file.</value>
		/// <remarks>You can use <see cref="M:MailBee.Outlook.PstReader.GetItemByID(System.Int32)" /> method to directly access this item via ID.</remarks>
		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x060030F8 RID: 12536 RVA: 0x000E61F4 File Offset: 0x000E51F4
		public override int PstID
		{
			get
			{
				return base.PstID;
			}
		}

		/// <summary>
		/// Gets the Display Name of the distribution list.
		/// </summary>
		/// <value>The Display Name of the distribution list.</value>
		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x060030F9 RID: 12537 RVA: 0x000E61FC File Offset: 0x000E51FC
		public string DisplayName
		{
			get
			{
				return this.a.kn();
			}
		}

		/// <summary>
		/// Gets this PST object as <see cref="T:MailBee.Mime.MailMessage" /> object.
		/// </summary>
		/// <returns>A <see cref="T:MailBee.Mime.MailMessage" /> object with "X-DistList" headers set.</returns>
		/// <remarks>This method is useful if you want to work with this DistList item as a <see cref="T:MailBee.Mime.MailMessage" /> object
		/// (for instance, if you want to save it into an .EML file). This method produces an empty mail message and adds all the
		/// <see cref="P:MailBee.Outlook.PstDistList.PstFields" /> as the message headers. This method also stores all DistList members into <see cref="P:MailBee.Mime.MailMessage.BodyPlainText" /> property, one entry per line.</remarks>
		// Token: 0x060030FA RID: 12538 RVA: 0x000E620C File Offset: 0x000E520C
		public override MailMessage GetAsMailMessage()
		{
			MailMessage mailMessage = new MailMessage();
			CollectionBase members = this.GetMembers();
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in members)
			{
				EmailAddress emailAddress = (EmailAddress)obj;
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append("\r\n");
				}
				stringBuilder.Append(emailAddress.ToString());
			}
			mailMessage.BodyPlainText = stringBuilder.ToString();
			return base.a(mailMessage);
		}

		/// <summary>
		/// Gets the DistList members.
		/// </summary>
		/// <returns>The collection of all members of this distribution list.</returns>
		/// <remarks>Each member includes its display name and e-mail address.</remarks>
		// Token: 0x060030FB RID: 12539 RVA: 0x000E62A4 File Offset: 0x000E52A4
		public EmailAddressCollection GetMembers()
		{
			EmailAddressCollection emailAddressCollection = new EmailAddressCollection();
			object[] array = ((el)this.a).a();
			for (int i = 0; i < array.Length; i++)
			{
				el.a a = array[i] as el.a;
				if (a != null)
				{
					emailAddressCollection.Add(a.c ?? string.Empty, a.a ?? string.Empty);
				}
			}
			return emailAddressCollection;
		}
	}
}
