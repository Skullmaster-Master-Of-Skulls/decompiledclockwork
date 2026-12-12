using System;
using System.Text;
using a.l;
using MailBee.Mime;
using Microsoft.Exchange.WebServices.Data;

namespace MailBee.EwsMail
{
	/// <summary>
	/// Represents an item in MS Exchange folder (a mail message, contact, appointment, etc).
	/// </summary>
	/// <remarks>In <see cref="T:MailBee.EwsMail.Ews" /> topic, you can find examples how to get mail messages from MS Exchange server, modify items (add/remove attachments and set Unread flag).</remarks>
	// Token: 0x02000526 RID: 1318
	public class EwsItem
	{
		// Token: 0x06002B52 RID: 11090 RVA: 0x000CC74A File Offset: 0x000CB74A
		internal EwsItem(Item A_0, ExchangeVersion A_1)
		{
			this.k = A_0;
			this.j = this.k as EmailMessage;
			this.m = A_1;
		}

		/// <summary>
		/// Creates a new <see cref="T:MailBee.EwsMail.EwsItem" /> from the specified ID.
		/// </summary>
		/// <param name="id">Item ID. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <remarks>This overload lets you wrap EWS Managed API's <see cref="T:Microsoft.Exchange.WebServices.Data.ItemId" /> with MailBee's <see cref="T:MailBee.EwsMail.EwsItem" /> object. This can be useful, for instance,
		/// if you're building the list of <see cref="T:MailBee.EwsMail.EwsItem" /> object to be then passed to a method like <see cref="M:MailBee.EwsMail.Ews.DownloadItems(System.Collections.Generic.IEnumerable{MailBee.EwsMail.EwsItem},MailBee.EwsMail.EwsItemParts)" />
		/// and for some reason already have your input data as <see cref="T:Microsoft.Exchange.WebServices.Data.ItemId" /> objects from EWS Managed API.</remarks>
		// Token: 0x06002B53 RID: 11091 RVA: 0x000CC778 File Offset: 0x000CB778
		public EwsItem(ItemId id)
		{
			if (id == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			this.n = id;
			this.m = ExchangeVersion.Exchange2007_SP1;
		}

		/// <summary>
		/// Creates a new <see cref="T:MailBee.EwsMail.EwsItem" /> from the specified unique ID.
		/// </summary>
		/// <param name="uniqueId">Item's string ID. Null reference (<b>Nothing</b> in Visual Basic) not allowed.</param>
		/// <remarks>
		/// You will usually use this constructor to build <see cref="T:MailBee.EwsMail.EwsItem" /> objects and their collections which you can then pass to methods like <see cref="M:MailBee.EwsMail.Ews.DownloadItems(System.Collections.Generic.IEnumerable{MailBee.EwsMail.EwsItem},MailBee.EwsMail.EwsItemParts)" />.
		/// This is useful if you stored the list of item IDs somewhere (e.g. database) and later you need to restore it into a collection of <see cref="T:MailBee.EwsMail.EwsItem" /> objects
		/// which you can pass to <see cref="M:MailBee.EwsMail.Ews.DownloadItems(System.Collections.Generic.IEnumerable{MailBee.EwsMail.EwsItem},MailBee.EwsMail.EwsItemParts)" /> method.
		/// </remarks>
		// Token: 0x06002B54 RID: 11092 RVA: 0x000CC7A0 File Offset: 0x000CB7A0
		public EwsItem(string uniqueId)
		{
			if (uniqueId == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			this.n = new ItemId(uniqueId);
		}

		// Token: 0x06002B55 RID: 11093 RVA: 0x000CC7C8 File Offset: 0x000CB7C8
		private MailBee.Mime.EmailAddressCollection a(Microsoft.Exchange.WebServices.Data.EmailAddressCollection A_0)
		{
			MailBee.Mime.EmailAddressCollection emailAddressCollection = new MailBee.Mime.EmailAddressCollection();
			foreach (Microsoft.Exchange.WebServices.Data.EmailAddress emailAddress in A_0)
			{
				emailAddressCollection.Add(emailAddress.Address, emailAddress.Name);
			}
			return emailAddressCollection;
		}

		/// <summary>
		/// Gets a reference to the collection of To e-mail addresses.
		/// </summary>
		/// <value>A reference to the collection of To e-mail addresses, or a null reference (<b>Nothing</b> in Visual Basic) if not available.</value>
		/// <remarks>This property is set if the list of recipients (<see cref="F:MailBee.EwsMail.EwsItemParts.MailMessageRecipients" />) has been loaded for the given message
		/// and at least one To recipient is present in the message.</remarks>
		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06002B56 RID: 11094 RVA: 0x000CC824 File Offset: 0x000CB824
		public MailBee.Mime.EmailAddressCollection To
		{
			get
			{
				if (this.e == null && this.j != null && this.j.ToRecipients != null)
				{
					this.e = this.a(this.j.ToRecipients);
				}
				return this.e;
			}
		}

		/// <summary>
		/// Gets a reference to the collection of CC e-mail addresses.
		/// </summary>
		/// <value>A reference to the collection of CC e-mail addresses, or a null reference (<b>Nothing</b> in Visual Basic) if not available.</value>
		/// <remarks>This property is set if the list of recipients (<see cref="F:MailBee.EwsMail.EwsItemParts.MailMessageRecipients" />) has been loaded for the given message
		/// and at least one CC recipient is present in the message.</remarks>
		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06002B57 RID: 11095 RVA: 0x000CC860 File Offset: 0x000CB860
		public MailBee.Mime.EmailAddressCollection Cc
		{
			get
			{
				if (this.f == null && this.j != null && this.j.CcRecipients != null)
				{
					this.f = this.a(this.j.CcRecipients);
				}
				return this.f;
			}
		}

		/// <summary>
		/// Gets a reference to the collection of BCC e-mail addresses.
		/// </summary>
		/// <value>A reference to the collection of BCC e-mail addresses, or a null reference (<b>Nothing</b> in Visual Basic) if not available.</value>
		/// <remarks>This property is set if the list of recipients (<see cref="F:MailBee.EwsMail.EwsItemParts.MailMessageRecipients" />) has been loaded for the given message
		/// and at least one BCC recipient is present in the message. However, BCC recipients are usually not available
		/// for incoming messages because BCC header is usually stripped out of an e-mail by mail clients during submitting it to the SMTP server.</remarks>
		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06002B58 RID: 11096 RVA: 0x000CC89C File Offset: 0x000CB89C
		public MailBee.Mime.EmailAddressCollection Bcc
		{
			get
			{
				if (this.g == null && this.j != null && this.j.BccRecipients != null)
				{
					this.g = this.a(this.j.BccRecipients);
				}
				return this.g;
			}
		}

		/// <summary>
		/// Gets a reference to Reply-To e-mail address.
		/// </summary>
		/// <value>A reference to Reply-To e-mail address, or a null reference (<b>Nothing</b> in Visual Basic) if not available.</value>
		/// <remarks>This property is set if the list of recipients (<see cref="F:MailBee.EwsMail.EwsItemParts.MailMessageRecipients" />) has been loaded for the given message
		/// and Reply-To header is present in the message.</remarks>
		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06002B59 RID: 11097 RVA: 0x000CC8D8 File Offset: 0x000CB8D8
		public MailBee.Mime.EmailAddressCollection ReplyTo
		{
			get
			{
				if (this.h == null && this.j != null && this.j.ReplyTo != null)
				{
					this.h = this.a(this.j.ReplyTo);
				}
				return this.h;
			}
		}

		/// <summary>
		/// Get the subject of the given message.
		/// </summary>
		/// <value>The subject of the given message, or a null reference (<b>Nothing</b> in Visual Basic) if not available.</value>
		/// <remarks>This property is set if at least basic properties (<see cref="F:MailBee.EwsMail.EwsItemParts.GenericItem" />) have been loaded for the given message
		/// and Subject header is present in the message.</remarks>
		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06002B5A RID: 11098 RVA: 0x000CC914 File Offset: 0x000CB914
		public string Subject
		{
			get
			{
				if (this.k != null)
				{
					return this.k.Subject;
				}
				return null;
			}
		}

		// Token: 0x06002B5B RID: 11099 RVA: 0x000CC92B File Offset: 0x000CB92B
		private MailBee.Mime.EmailAddress a(Microsoft.Exchange.WebServices.Data.EmailAddress A_0)
		{
			return new MailBee.Mime.EmailAddress(A_0.Address, A_0.Name);
		}

		/// <summary>
		/// Gets a reference to From e-mail address.
		/// </summary>
		/// <value>A reference to From e-mail address, or a null reference (<b>Nothing</b> in Visual Basic) if not available.</value>
		/// <remarks>This property is set if at least basic properties (<see cref="F:MailBee.EwsMail.EwsItemParts.GenericItem" />) have been loaded for the given message
		/// and From header is present in the message.</remarks>
		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06002B5C RID: 11100 RVA: 0x000CC93E File Offset: 0x000CB93E
		public MailBee.Mime.EmailAddress From
		{
			get
			{
				if (this.d == null && this.j != null && this.j.From != null)
				{
					this.d = this.a(this.j.From);
				}
				return this.d;
			}
		}

		/// <summary>
		/// Gets the HTML body text of the given message.
		/// </summary>
		/// <value>The HTML body text of the given message, or an empty string if HTML body is not available, or a null reference (<b>Nothing</b> in Visual Basic)
		/// if this <see cref="T:MailBee.EwsMail.EwsItem" /> was constructed manually (such as with <see cref="M:MailBee.EwsMail.EwsItem.#ctor(Microsoft.Exchange.WebServices.Data.ItemId)" /> constructor) and there is no data in it.</value>
		/// <remarks>HTML body can be not available because it's either missing in the source message or it was not requested from the Exchange server.
		/// To make sure HTML body is requested, use a method like <see cref="M:MailBee.EwsMail.Ews.DownloadItems(Microsoft.Exchange.WebServices.Data.FolderId,System.Int32,System.Int32,System.Boolean,MailBee.EwsMail.EwsItemParts)" /> passing at least <see cref="F:MailBee.EwsMail.EwsItemParts.MailMessageBody" />
		/// or <see cref="F:MailBee.EwsMail.EwsItemParts.MailMessageRawData" /> flag in <i>parts</i> parameter value.
		/// </remarks>
		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06002B5D RID: 11101 RVA: 0x000CC97C File Offset: 0x000CB97C
		public string BodyHtmlText
		{
			get
			{
				if (this.a == null && this.k != null)
				{
					byte[] array = null;
					MessageBody messageBody;
					if (this.k.TryGetProperty<MessageBody>(ItemSchema.Body, out messageBody) && this.k.Body != null && this.k.Body.BodyType == BodyType.HTML)
					{
						this.a = this.k.Body.Text;
					}
					else if (this.k.TryGetProperty<byte[]>(global::a.l.d.b, out array))
					{
						this.a = Encoding.GetEncoding(this.CodePage).GetString(array);
					}
					else if (this.MailBeeMessage != null)
					{
						this.a = this.MailBeeMessage.BodyHtmlText;
					}
					else
					{
						this.a = string.Empty;
					}
				}
				return this.a;
			}
		}

		/// <summary>
		/// Gets the plain-text body text of the given message.
		/// </summary>
		/// <value>The HTML body text of the given message, or an empty string if plain-text body is not available, or a null reference (<b>Nothing</b> in Visual Basic)
		/// if this <see cref="T:MailBee.EwsMail.EwsItem" /> was constructed manually (such as with <see cref="M:MailBee.EwsMail.EwsItem.#ctor(Microsoft.Exchange.WebServices.Data.ItemId)" /> constructor) and there is no data in it.</value>
		/// <remarks>
		/// <para>Plain-text body can be not available because it's either missing in the source message or it was not requested from the Exchange server.
		/// To make sure plain-text body is requested, use a method like <see cref="M:MailBee.EwsMail.Ews.DownloadItems(Microsoft.Exchange.WebServices.Data.FolderId,System.Int32,System.Int32,System.Boolean,MailBee.EwsMail.EwsItemParts)" /> passing at least <see cref="F:MailBee.EwsMail.EwsItemParts.MailMessageBody" />
		/// or <see cref="F:MailBee.EwsMail.EwsItemParts.MailMessageRawData" /> flag in <i>parts</i> parameter value.</para>
		/// <para>MailBee's <see cref="T:MailBee.Mime.MailMessage" /> class can produce plain-text from HTML. See <see cref="P:MailBee.Mime.MailMessage.BodyPlainText" /> topic for details. To use <see cref="T:MailBee.Mime.MailMessage" /> class, you'll need to
		/// get <see cref="P:MailBee.EwsMail.EwsItem.MailBeeMessage" /> property set. For that, call a method like <see cref="M:MailBee.EwsMail.Ews.DownloadItems(Microsoft.Exchange.WebServices.Data.FolderId,System.Int32,System.Int32,System.Boolean,MailBee.EwsMail.EwsItemParts)" /> passing at least
		/// <see cref="F:MailBee.EwsMail.EwsItemParts.MailMessageRawData" /> flag in <i>parts</i> parameter value.</para>
		/// </remarks>
		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06002B5E RID: 11102 RVA: 0x000CCA48 File Offset: 0x000CBA48
		public string BodyPlainText
		{
			get
			{
				if (this.b == null && this.k != null)
				{
					MessageBody messageBody;
					if (this.m >= ExchangeVersion.Exchange2013 && this.k.TryGetProperty<MessageBody>(ItemSchema.TextBody, out messageBody) && this.k.TextBody != null && this.k.TextBody.BodyType == BodyType.Text)
					{
						this.b = this.k.TextBody.Text;
					}
					else if (this.k.TryGetProperty<MessageBody>(ItemSchema.Body, out messageBody) && this.k.Body != null && this.k.Body.BodyType == BodyType.Text)
					{
						this.b = this.k.Body.Text;
					}
					else if (!this.k.TryGetProperty<string>(global::a.l.d.c, out this.b))
					{
						if (this.MailBeeMessage != null)
						{
							this.b = this.MailBeeMessage.BodyPlainText;
						}
						else
						{
							this.b = string.Empty;
						}
					}
				}
				return this.b;
			}
		}

		/// <summary>
		/// Codepage used to compose the message.
		/// </summary>
		/// <value>The codepage used to compose the message, or 0 if not available, or -1 if this <see cref="T:MailBee.EwsMail.EwsItem" /> was constructed manually
		/// (such as with <see cref="M:MailBee.EwsMail.EwsItem.#ctor(Microsoft.Exchange.WebServices.Data.ItemId)" /> constructor) and there is no data in it.</value>
		/// <remarks>MailBee requests this property from the Exchange server if message body is requested (when a method like <see cref="M:MailBee.EwsMail.Ews.DownloadItems(Microsoft.Exchange.WebServices.Data.FolderId,System.Int32,System.Int32,System.Boolean,MailBee.EwsMail.EwsItemParts)" />
		/// was called with at least <see cref="F:MailBee.EwsMail.EwsItemParts.MailMessageBody" /> flag in <i>parts</i> parameter value).</remarks>
		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06002B5F RID: 11103 RVA: 0x000CCB53 File Offset: 0x000CBB53
		public int CodePage
		{
			get
			{
				if (this.c < 0 && this.k != null && !this.k.TryGetProperty<int>(global::a.l.d.e, out this.c))
				{
					this.c = 0;
				}
				return this.c;
			}
		}

		/// <summary>
		/// The size of the item in bytes.
		/// </summary>
		/// <value>The size of the item in bytes, or -1 if this <see cref="T:MailBee.EwsMail.EwsItem" /> was constructed manually
		/// (such as with <see cref="M:MailBee.EwsMail.EwsItem.#ctor(Microsoft.Exchange.WebServices.Data.ItemId)" /> constructor) and there is no data in it.</value>
		/// <remarks>MailBee requests this property from the Exchange server if so-called first-class properties for an item are requested (when a method like <see cref="M:MailBee.EwsMail.Ews.DownloadItems(Microsoft.Exchange.WebServices.Data.FolderId,System.Int32,System.Int32,System.Boolean,MailBee.EwsMail.EwsItemParts)" />
		/// was called with at least <see cref="F:MailBee.EwsMail.EwsItemParts.GenericItem" /> flag in <i>parts</i> parameter value).</remarks>
		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06002B60 RID: 11104 RVA: 0x000CCB8B File Offset: 0x000CBB8B
		public int Size
		{
			get
			{
				if (this.k != null)
				{
					return this.k.Size;
				}
				return -1;
			}
		}

		/// <summary>
		/// Indicates if MailBee should return date and time according to UTC standard.
		/// </summary>
		/// <value>If <b>true</b>, <see cref="P:MailBee.EwsMail.EwsItem.Date" /> and <see cref="P:MailBee.EwsMail.EwsItem.DateReceived" /> properties
		/// will return date and time according to UTC (GMT) standard;
		/// otherwise, the returned date is timezone-corrected to match local time of the computer running MailBee.
		/// The default value is <b>false</b>.</value>
		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06002B61 RID: 11105 RVA: 0x000CCBA2 File Offset: 0x000CBBA2
		// (set) Token: 0x06002B62 RID: 11106 RVA: 0x000CCBAA File Offset: 0x000CBBAA
		public bool DatesAsUtc
		{
			get
			{
				return this.i;
			}
			set
			{
				this.i = value;
			}
		}

		/// <summary>
		/// Gets the date and time when the message was composed.
		/// </summary>
		/// <value>A <see cref="T:System.DateTime" /> value indicating when the message was created, or <see cref="F:System.DateTime.MinValue" />
		/// if this information is not available.</value>
		/// <remarks>
		/// The server obtains this value from "Date:" header of the mail message.
		/// <note><see cref="P:MailBee.EwsMail.EwsItem.DatesAsUtc" /> property can be set to force this property return UTC (GMT) date.</note>
		/// </remarks>
		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06002B63 RID: 11107 RVA: 0x000CCBB4 File Offset: 0x000CBBB4
		public DateTime Date
		{
			get
			{
				if (this.k == null)
				{
					return DateTime.MinValue;
				}
				if (this.i)
				{
					return this.k.DateTimeCreated.ToUniversalTime();
				}
				return this.k.DateTimeCreated;
			}
		}

		/// <summary>
		/// Gets the date and time when the message was received by the mail server.
		/// </summary>
		/// <value>A <see cref="T:System.DateTime" /> value indicating when the message was received by the mail server, or <see cref="F:System.DateTime.MinValue" />
		/// if this information is not available.</value>
		/// <remarks>
		/// <see cref="P:MailBee.EwsMail.EwsItem.DatesAsUtc" /> property can be set to force this property return UTC (GMT) date.
		/// </remarks>
		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06002B64 RID: 11108 RVA: 0x000CCBF8 File Offset: 0x000CBBF8
		public DateTime DateReceived
		{
			get
			{
				if (this.k == null)
				{
					return DateTime.MinValue;
				}
				if (this.i)
				{
					return this.k.DateTimeCreated.ToUniversalTime();
				}
				return this.k.DateTimeReceived.ToUniversalTime();
			}
		}

		/// <summary>
		/// Gets a reference to MailBee's <see cref="T:MailBee.Mime.MailMessage" /> object representing the mail message.
		/// </summary>
		/// <value>A reference to <see cref="T:MailBee.Mime.MailMessage" /> object representing the mail message, or a null reference (<b>Nothing</b> in Visual Basic) if this value is not available.</value>
		/// <remarks>
		/// <para>You can use this property to get <see cref="T:MailBee.Mime.MailMessage" /> object which you can then use with other MailBee classes and which lets you access mail message properties
		/// and features in different ways.</para>
		/// <para>This property is only set if entire mail messages were requested from MS Exchange server. In particular, <see cref="F:MailBee.EwsMail.EwsItemParts.MailMessageRawData" /> or <see cref="F:MailBee.EwsMail.EwsItemParts.MailMessageFull" />
		/// needs to be passed to <see cref="M:MailBee.EwsMail.Ews.DownloadItem(Microsoft.Exchange.WebServices.Data.FolderId,System.Int32,MailBee.EwsMail.EwsItemParts)">Ews.DownloadItem(FolderId, int, EwsItemParts)</see>, <see cref="M:MailBee.EwsMail.Ews.DownloadItem(Microsoft.Exchange.WebServices.Data.ItemId,MailBee.EwsMail.EwsItemParts)">Ews.DownloadItem(ItemId, EwsItemParts)</see> or any other method accepting <see cref="T:MailBee.EwsMail.EwsItemParts" />
		/// parameter.</para>
		/// <note>This value can only be available for mail message items (but not for appointments, contacts, etc). To get items of other types, use <see cref="P:MailBee.EwsMail.EwsItem.NativeItem" /> property.</note>
		/// <para>You can also download an entire message directly using <see cref="M:MailBee.EwsMail.Ews.DownloadEntireMessage(Microsoft.Exchange.WebServices.Data.ItemId)" /> method.</para>
		/// </remarks>
		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06002B65 RID: 11109 RVA: 0x000CCC44 File Offset: 0x000CBC44
		public MailMessage MailBeeMessage
		{
			get
			{
				if (this.l == null && this.j != null && this.j.GetLoadedPropertyDefinitions().Contains(ItemSchema.MimeContent))
				{
					this.l = new MailMessage(this.j.MimeContent.Content);
				}
				return this.l;
			}
		}

		/// <summary>
		/// Gets a reference to EWS Managed API <see cref="T:Microsoft.Exchange.WebServices.Data.EmailMessage" /> object representing the mail message.
		/// </summary>
		/// <value>A reference to <see cref="T:Microsoft.Exchange.WebServices.Data.EmailMessage" /> object representing the mail message, or a null reference (<b>Nothing</b> in Visual Basic) if this value is not available.</value>
		/// <remarks>
		/// <para>This property lets you examine EWS Managed API version of a mail message object, with its specific properties. Some properties may cause exceptions if they were not loaded from the server
		/// (so it depends on which parts of messages were requested for download). To request all the info, <see cref="F:MailBee.EwsMail.EwsItemParts.MailMessageFull" />
		/// needs to be passed to <see cref="M:MailBee.EwsMail.Ews.DownloadItem(Microsoft.Exchange.WebServices.Data.FolderId,System.Int32,MailBee.EwsMail.EwsItemParts)">Ews.DownloadItem(FolderId, int, EwsItemParts)</see>, <see cref="M:MailBee.EwsMail.Ews.DownloadItem(Microsoft.Exchange.WebServices.Data.ItemId,MailBee.EwsMail.EwsItemParts)">Ews.DownloadItem(ItemId, EwsItemParts)</see> or any other method accepting <see cref="T:MailBee.EwsMail.EwsItemParts" />
		/// parameter.</para>
		/// <para>This behavior is different from <see cref="P:MailBee.EwsMail.EwsItem.MailBeeMessage" /> property which is "everything or nothing". With <see cref="P:MailBee.EwsMail.EwsItem.NativeMessage" /> object, you can have an object which is
		/// loaded only in part. This approach is more flexible although harder to use. MailBee provides you with the both options (<see cref="P:MailBee.EwsMail.EwsItem.MailBeeMessage" /> and <see cref="P:MailBee.EwsMail.EwsItem.NativeMessage" />).</para>
		/// <note>This value is only available for mail message items (but not for appointments, contacts, etc). To get items of other types, use <see cref="P:MailBee.EwsMail.EwsItem.NativeItem" /> property.</note>
		/// </remarks>
		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06002B66 RID: 11110 RVA: 0x000CCC99 File Offset: 0x000CBC99
		public EmailMessage NativeMessage
		{
			get
			{
				return this.j;
			}
		}

		/// <summary>
		/// Get a reference to EWS Managed API <see cref="T:Microsoft.Exchange.WebServices.Data.Item" /> representing the given EWS item.
		/// </summary>
		/// <value>A reference to <see cref="T:Microsoft.Exchange.WebServices.Data.Item" /> object representing the given item.</value>
		/// <remarks>
		/// <para>Unlike <see cref="P:MailBee.EwsMail.EwsItem.NativeMessage" /> or <see cref="P:MailBee.EwsMail.EwsItem.MailBeeMessage" />, this property is available for all kinds of MS Exchange items (including contacts, appointments, etc).</para>
		/// <para>Depending on how many properties of items you requested to download, so many properties will be set in the returned <see cref="T:Microsoft.Exchange.WebServices.Data.Item" /> object. For properties not loaded,
		/// the corresponding <see cref="T:Microsoft.Exchange.WebServices.Data.Item" /> object properties will throw exceptions. Usually, you need to pass at least <see cref="F:MailBee.EwsMail.EwsItemParts.GenericItem" /> flag
		/// to <see cref="M:MailBee.EwsMail.Ews.DownloadItem(Microsoft.Exchange.WebServices.Data.FolderId,System.Int32,MailBee.EwsMail.EwsItemParts)">Ews.DownloadItem(FolderId, int, EwsItemParts)</see>, <see cref="M:MailBee.EwsMail.Ews.DownloadItem(Microsoft.Exchange.WebServices.Data.ItemId,MailBee.EwsMail.EwsItemParts)">Ews.DownloadItem(ItemId, EwsItemParts)</see> or any other method accepting <see cref="T:MailBee.EwsMail.EwsItemParts" /> parameter.
		/// For instance, if you pass just <see cref="F:MailBee.EwsMail.EwsItemParts.IdOnly" />, only item ID will be available in the returned <see cref="T:Microsoft.Exchange.WebServices.Data.Item" /> objects.</para>
		/// </remarks>
		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06002B67 RID: 11111 RVA: 0x000CCCA1 File Offset: 0x000CBCA1
		public Item NativeItem
		{
			get
			{
				return this.k;
			}
		}

		/// <summary>
		/// Gets the EWS item ID.
		/// </summary>
		/// <value>The ID of the item.</value>
		/// <remarks>You can pass this value to request a particular item, such as with <see cref="M:MailBee.EwsMail.Ews.DownloadItem(Microsoft.Exchange.WebServices.Data.ItemId,MailBee.EwsMail.EwsItemParts)" /> method.
		/// If you know IDs of the items you need, you can download them all at once using <see cref="M:MailBee.EwsMail.Ews.DownloadItems(System.Collections.Generic.IEnumerable{MailBee.EwsMail.EwsItem},MailBee.EwsMail.EwsItemParts)" /> method, even if they are in different folders.</remarks>
		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06002B68 RID: 11112 RVA: 0x000CCCA9 File Offset: 0x000CBCA9
		public ItemId Id
		{
			get
			{
				if (this.k != null)
				{
					return this.k.Id;
				}
				return this.n;
			}
		}

		/// <summary>
		/// Gets the Unique-ID string.
		/// </summary>
		/// <value>The Unique-ID string of the item.</value>
		/// <remarks>EWS ID is actually a string. This property provides access to the string value stored by <see cref="T:Microsoft.Exchange.WebServices.Data.ItemId" /> object.</remarks>
		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06002B69 RID: 11113 RVA: 0x000CCCC8 File Offset: 0x000CBCC8
		public string UniqueId
		{
			get
			{
				ItemId id = this.Id;
				if (id != null)
				{
					return id.UniqueId;
				}
				return null;
			}
		}

		/// <summary>
		/// Gets or sets read/unread status of the mail message.
		/// </summary>
		/// <value>If <b>true</b>, this mail message is read; if <b>false</b>, this mail message is unread or this property is not available.</value>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">An attempt to set <see cref="P:MailBee.EwsMail.EwsItem.IsRead" /> property for an <see cref="T:MailBee.EwsMail.EwsItem" /> which in its current state does not represent a mail message.</exception>
		/// <remarks>
		/// <para>You can use this property only with mail messages (not for contacts, appointments, etc). Also, make sure at least <see cref="F:MailBee.EwsMail.EwsItemParts.GenericItem" /> was passed
		/// to the method which was used to get this <see cref="T:MailBee.EwsMail.EwsItem" /> object (passing just <see cref="F:MailBee.EwsMail.EwsItemParts.IdOnly" /> won't let you then read the value of this property).</para>
		/// <note>To apply changes to <see cref="P:MailBee.EwsMail.EwsItem.IsRead" /> property, you need to call <see cref="M:MailBee.EwsMail.Ews.UpdateItem(MailBee.EwsMail.EwsItem)" /> on this item after changing read/unread status.
		/// Also, if you just need to set this flag (not read it) for some <see cref="T:MailBee.EwsMail.EwsItem" />, requesting just <see cref="F:MailBee.EwsMail.EwsItemParts.IdOnly" /> to get this item is enough.
		/// See the sample in <see cref="T:MailBee.EwsMail.Ews" /> topic for example.</note>
		/// </remarks>
		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06002B6A RID: 11114 RVA: 0x000CCCE7 File Offset: 0x000CBCE7
		// (set) Token: 0x06002B6B RID: 11115 RVA: 0x000CCD15 File Offset: 0x000CBD15
		public bool IsRead
		{
			get
			{
				return this.j != null && this.j.GetLoadedPropertyDefinitions().Contains(EmailMessageSchema.IsRead) && this.j.IsRead;
			}
			set
			{
				if (this.j == null)
				{
					throw new MailBeeInvalidStateException(11);
				}
				this.j.IsRead = value;
			}
		}

		// Token: 0x04001DDF RID: 7647
		private string a;

		// Token: 0x04001DE0 RID: 7648
		private string b;

		// Token: 0x04001DE1 RID: 7649
		private int c = -1;

		// Token: 0x04001DE2 RID: 7650
		private MailBee.Mime.EmailAddress d;

		// Token: 0x04001DE3 RID: 7651
		private MailBee.Mime.EmailAddressCollection e;

		// Token: 0x04001DE4 RID: 7652
		private MailBee.Mime.EmailAddressCollection f;

		// Token: 0x04001DE5 RID: 7653
		private MailBee.Mime.EmailAddressCollection g;

		// Token: 0x04001DE6 RID: 7654
		private MailBee.Mime.EmailAddressCollection h;

		// Token: 0x04001DE7 RID: 7655
		private bool i;

		// Token: 0x04001DE8 RID: 7656
		private EmailMessage j;

		// Token: 0x04001DE9 RID: 7657
		private Item k;

		// Token: 0x04001DEA RID: 7658
		private MailMessage l;

		// Token: 0x04001DEB RID: 7659
		private ExchangeVersion m;

		// Token: 0x04001DEC RID: 7660
		private ItemId n;
	}
}
