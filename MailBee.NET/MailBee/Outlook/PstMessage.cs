using System;
using System.Collections;
using System.Text;
using System.Text.RegularExpressions;
using a.b;
using a.i;
using MailBee.Mime;

namespace MailBee.Outlook
{
	/// <summary>
	/// Represents a Message item.
	/// </summary>
	/// <remarks>
	/// <para>Message item corresponds to a <see cref="T:MailBee.Mime.MailMessage" />.</para>
	/// <para>Use <see cref="T:MailBee.Outlook.PstReader" /> class to parse .PST files and extract data from them.</para>
	/// </remarks>
	// Token: 0x020005AE RID: 1454
	public class PstMessage : PstItem
	{
		// Token: 0x060030E7 RID: 12519 RVA: 0x000E4824 File Offset: 0x000E3824
		internal PstMessage(co A_0)
			: base(A_0)
		{
			this.c = "X-Msg-";
			this.b["MessageClass"] = A_0.gr();
			this.b["ClientSubmitTime"] = A_0.eu();
			this.b["ReceivedByName"] = A_0.dg();
			this.b["SentRepresentingName"] = A_0.em();
			this.b["SentRepresentingAddressType"] = A_0.db();
			this.b["SentRepresentingEmailAddress"] = A_0.dx();
			this.b["ConversationTopic"] = A_0.dj();
			this.b["ReceivedByAddressType"] = A_0.eh();
			this.b["ReceivedByAddress"] = A_0.c0();
			this.b["TransportMessageHeaders"] = A_0.de().Trim(new char[] { '\r', '\n' });
			this.b["Read"] = A_0.cr();
			this.b["Unmodified"] = A_0.dc();
			this.b["Submitted"] = A_0.e0();
			this.b["Unsent"] = A_0.ek();
			this.b["FromMe"] = A_0.en();
			this.b["Associated"] = A_0.c8();
			this.b["Resent"] = A_0.ec();
			this.b["AcknowledgementMode"] = A_0.eg();
			this.b["OriginatorDeliveryReportRequested"] = A_0.dw();
			this.b["ReadReceiptRequested"] = A_0.et();
			this.b["RecipientReassignmentProhibited"] = A_0.cy();
			this.b["OriginalSensitivity"] = A_0.dy();
			this.b["Sensitivity"] = A_0.dv();
			this.b["RcvdRepresentingName"] = A_0.ep();
			this.b["OriginalSubject"] = A_0.cp();
			this.b["ReplyRecipientNames"] = A_0.ed();
			this.b["MessageToMe"] = A_0.eo();
			this.b["MessageCcMe"] = A_0.ej();
			this.b["MessageRecipMe"] = A_0.dd();
			this.b["ResponseRequested"] = A_0.e5();
			this.b["SentRepresentingAddrtype"] = A_0.d2();
			this.b["OriginalDisplayBcc"] = A_0.d0();
			this.b["OriginalDisplayCc"] = A_0.ey();
			this.b["OriginalDisplayTo"] = A_0.du();
			this.b["RcvdRepresentingAddrtype"] = A_0.c1();
			this.b["RcvdRepresentingEmailAddress"] = A_0.c9();
			this.b["NonReceiptNotificationRequested"] = A_0.eq();
			this.b["OriginatorNonDeliveryReportRequested"] = A_0.dn();
			this.b["RecipientType"] = A_0.d9();
			this.b["ReplyRequested"] = A_0.e1();
			this.b["SenderName"] = A_0.cn();
			this.b["SenderAddrtype"] = A_0.dq();
			this.b["SenderEmailAddress"] = A_0.d3();
			this.b["MessageSize"] = A_0.cu();
			this.b["InternetArticleNumber"] = A_0.ee();
			this.b["URLCompNamePostfix"] = A_0.cm();
			this.b["ObjectType"] = A_0.dt();
			this.b["DeleteAfterSubmit"] = A_0.d1();
			this.b["Responsibility"] = A_0.c4();
			this.b["RtfInSync"] = A_0.eb();
			this.b["UrlCompNameSet"] = A_0.dr();
			this.b["DisplayBcc"] = A_0.e2();
			this.b["DisplayCc"] = A_0.el();
			this.b["DisplayTo"] = A_0.cz();
			this.b["MessageDeliveryTime"] = A_0.c6();
			this.b["RtfSyncBodyCrc"] = A_0.d8();
			this.b["RtfSyncBodyCount"] = A_0.c7();
			this.b["RtfSyncBodyTag"] = A_0.es();
			this.b["RtfSyncPrefixCount"] = A_0.e3();
			this.b["RtfSyncTrailingCount"] = A_0.cq();
			this.b["InternetMessageId"] = A_0.dk();
			this.b["InReplyToId"] = A_0.e6();
			this.b["ReturnPath"] = A_0.ef();
			this.b["IconIndex"] = A_0.cw();
			this.b["ActionFlag"] = A_0.e7();
			this.b["ActionDate"] = A_0.ct();
			this.b["DisableFullFidelity"] = A_0.ew();
			this.b["URLCompName"] = A_0.d5();
			this.b["AttrHidden"] = A_0.df();
			this.b["AttrSystem"] = A_0.cx();
			this.b["AttrReadonly"] = A_0.dp();
			this.b["TaskStartDate"] = A_0.co();
			this.b["TaskDueDate"] = A_0.da();
			this.b["Flagged"] = A_0.dh();
			this.b["HasForwarded"] = A_0.ex();
			this.b["HasReplied"] = A_0.ea();
		}

		/// <summary>
		/// Gets the PST type of this object.
		/// </summary>
		/// <value>Returns <see cref="F:MailBee.Outlook.PstItemType.Message" />.</value>
		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x060030E8 RID: 12520 RVA: 0x000E4FC6 File Offset: 0x000E3FC6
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
		/// <para>The below are PST fields keys for Message items. Each key represents a particular property of this PST item. Most values
		/// are optional so that you need to check if the particular key exists with <see cref="M:System.Collections.Hashtable.ContainsKey(System.Object)" /> method (<c>Hashtable.ContainsKey</c>).</para>
		/// <para><list type="table">
		/// <listheader><term>Name</term><term>Type</term></listheader>
		/// <item><description>MessageClass</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>ClientSubmitTime</description><description><see cref="T:System.DateTime" /></description></item>
		/// <item><description>ReceivedByName</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>SentRepresentingName</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>SentRepresentingAddressType</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>SentRepresentingEmailAddress</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>ConversationTopic</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>ReceivedByAddressType</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>ReceivedByAddress</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>TransportMessageHeaders</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Read</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>Unmodified</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>Submitted</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>Unsent</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>FromMe</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>Associated</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>Resent</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>AcknowledgementMode</description><description><see cref="T:System.Int32" /></description></item>
		/// <item><description>OriginatorDeliveryReportRequested</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>ReadReceiptRequested</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>RecipientReassignmentProhibited</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>OriginalSensitivity</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>Sensitivity</description><description><see cref="T:System.Int32" /></description></item>
		/// <item><description>RcvdRepresentingName</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>OriginalSubject</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>ReplyRecipientNames</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>MessageToMe</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>MessageCcMe</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>MessageRecipMe</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>ResponseRequested</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>SentRepresentingAddrtype</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>OriginalDisplayBcc</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>OriginalDisplayCc</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>OriginalDisplayTo</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>RcvdRepresentingAddrtype</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>RcvdRepresentingEmailAddress</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>NonReceiptNotificationRequested</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>OriginatorNonDeliveryReportRequested</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>RecipientType</description><description><see cref="T:System.Int32" /></description></item>
		/// <item><description>ReplyRequested</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>SenderName</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>SenderAddrtype</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>SenderEmailAddress</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>MessageSize</description><description><see cref="T:System.Int64" /></description></item>
		/// <item><description>AttachSize</description><description><see cref="T:System.Int32" /></description></item>
		/// <item><description>AttachNum</description><description><see cref="T:System.Int32" /></description></item>
		/// <item><description>InternetArticleNumber</description><description><see cref="T:System.Int32" /></description></item>
		/// <item><description>URLCompNamePostfix</description><description><see cref="T:System.Int32" /></description></item>
		/// <item><description>ObjectType</description><description><see cref="T:System.Int32" /></description></item>
		/// <item><description>DeleteAfterSubmit</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>Responsibility</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>RtfInSync</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>UrlCompNameSet</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>DisplayBcc</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>DisplayCc</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>DisplayTo</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>MessageDeliveryTime</description><description><see cref="T:System.DateTime" /></description></item>
		/// <item><description>RtfSyncBodyCrc</description><description><see cref="T:System.Int32" /></description></item>
		/// <item><description>RtfSyncBodyCount</description><description><see cref="T:System.Int32" /></description></item>
		/// <item><description>RtfSyncBodyTag</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>RtfSyncPrefixCount</description><description><see cref="T:System.Int32" /></description></item>
		/// <item><description>RtfSyncTrailingCount</description><description><see cref="T:System.Int32" /></description></item>
		/// <item><description>InternetMessageId</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>InReplyToId</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>ReturnPath</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>IconIndex</description><description><see cref="T:System.Int32" /></description></item>
		/// <item><description>ActionFlag</description><description><see cref="T:System.Int32" /></description></item>
		/// <item><description>ActionDate</description><description><see cref="T:System.DateTime" /></description></item>
		/// <item><description>DisableFullFidelity</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>URLCompName</description><description><see cref="T:System.String" /></description></item>
		/// <item><description>AttrHidden</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>AttrSystem</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>AttrReadonly</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>TaskStartDate</description><description><see cref="T:System.DateTime" /></description></item>
		/// <item><description>TaskDueDate</description><description><see cref="T:System.DateTime" /></description></item>
		/// <item><description>Flagged</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>HasForwarded</description><description><see cref="T:System.Boolean" /></description></item>
		/// <item><description>HasReplied</description><description><see cref="T:System.Boolean" /></description></item>
		/// </list></para>
		/// <para>When you get this PST object as <see cref="T:MailBee.Mime.MailMessage" /> using <see cref="M:MailBee.Outlook.PstMessage.GetAsMailMessage" /> method,
		/// these fields will be added to the resulting message as "X-Msg-" + PstFieldName headers. Example is "X-Msg-MessageToMe".
		/// Each field value will be converted into a string.</para>
		/// </remarks>
		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x060030E9 RID: 12521 RVA: 0x000E4FCE File Offset: 0x000E3FCE
		public override Hashtable PstFields
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>
		/// Gets or sets whether RTF text body should be converted into attachment or body part of .EML message.
		/// </summary>
		/// <value>The default value is <see cref="F:MailBee.Outlook.RtfInEmlStorageMethod.None" /> which means that rtf part
		/// will not be added to .EML message.</value>
		/// <remarks>If property assigned to <see cref="F:MailBee.Outlook.RtfInEmlStorageMethod.AsAttachment" />,
		/// RTF (rich-text format) body of message is converted into .RTF attachment named "richbody.rtf" which is added
		/// to the resulting .EML message into <see cref="P:MailBee.Mime.MailMessage.Attachments" /> collection. If you, however,
		/// need this body to be added to <see cref="P:MailBee.Mime.MailMessage.BodyParts" /> collection,
		/// where plain-text and HTML bodies usually reside, set this property value to <see cref="F:MailBee.Outlook.RtfInEmlStorageMethod.AsBodyPart" /> before making the conversion. This is useful if you need to get the contents
		/// of the RTF body as a string (for instance, if you assign its value to <see cref="P:System.Windows.Forms.RichTextBox.Rtf" /> property to display it
		/// in the RichTextBox control).
		/// </remarks>
		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x060030EB RID: 12523 RVA: 0x000E4FDF File Offset: 0x000E3FDF
		// (set) Token: 0x060030EA RID: 12522 RVA: 0x000E4FD6 File Offset: 0x000E3FD6
		public RtfInEmlStorageMethod RtfInEmlMethod
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x060030EC RID: 12524 RVA: 0x000E4FE8 File Offset: 0x000E3FE8
		internal new MailMessage a(co A_0, bool A_1)
		{
			MailMessage mailMessage = new MailMessage();
			string text = A_0.de();
			if (text != null && text != string.Empty)
			{
				HeaderCollection headerCollection = HeaderCollection.a(text, null);
				if (headerCollection["Content-Type"] != null && headerCollection["Content-Type"].IndexOf("ms-tnef") != -1)
				{
					headerCollection.Remove("Content-Type");
					headerCollection.Remove("Content-Transfer-Encoding");
					headerCollection.Add("Content-Type", "text/plain", false);
					headerCollection.Add("Content-Transfer-Encoding", "quoted-printable", false);
				}
				text = headerCollection.a();
				byte[] bytes = Global.DefaultEncoding.GetBytes(text);
				int num = global::a.i.k.a(bytes, 0, bytes.Length);
				byte[] array = new byte[num];
				Buffer.BlockCopy(bytes, 0, array, 0, num);
				mailMessage.LoadMessage(array);
				if ((mailMessage.Subject == null || mailMessage.Subject == string.Empty) && A_0.dz() != null && A_0.dz() != string.Empty)
				{
					mailMessage.Subject = A_0.dz();
				}
				if (mailMessage.Headers["Content-Type"] != null && mailMessage.Headers["Content-Type"].IndexOf("signed") != -1)
				{
					mailMessage.Headers.Remove("Content-Type");
					MailMessage mailMessage2 = new MailMessage();
					if (A_0.c5() == 1)
					{
						mailMessage2.LoadMessage(A_0.c(0).k());
						foreach (object obj in mailMessage.Headers)
						{
							Header header = (Header)obj;
							mailMessage2.Headers.b(header);
						}
						return mailMessage2;
					}
				}
			}
			else
			{
				mailMessage.From.Email = A_0.d3();
				mailMessage.From.DisplayName = A_0.cn();
				bool flag = false;
				if (A_0.cz().IndexOf('@') == -1)
				{
					for (int i = 0; i < A_0.cv(); i++)
					{
						hf hf = A_0.b(i);
						if (hf != null && A_0.cz() == hf.f() && hf.d().IndexOf('@') != -1)
						{
							mailMessage.To.Add(new EmailAddress(hf.d(), hf.f()));
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					foreach (string text2 in A_0.cz().Split(new char[] { ';' }))
					{
						EmailAddress emailAddress = new EmailAddress();
						emailAddress.DisplayName = text2;
						mailMessage.To.Add(emailAddress);
					}
				}
				foreach (string text3 in A_0.el().Split(new char[] { ';' }))
				{
					EmailAddress emailAddress2 = new EmailAddress();
					emailAddress2.DisplayName = text3;
					mailMessage.Cc.Add(emailAddress2);
				}
				foreach (string text4 in A_0.e2().Split(new char[] { ';' }))
				{
					EmailAddress emailAddress3 = new EmailAddress();
					emailAddress3.DisplayName = text4;
					mailMessage.Bcc.Add(emailAddress3);
				}
				mailMessage.Date = A_0.ko();
				mailMessage.Headers["Subject"] = A_0.dz();
				switch (A_0.e4())
				{
				case 0:
					mailMessage.Importance = MailPriority.Low;
					break;
				case 1:
					mailMessage.Importance = MailPriority.Normal;
					break;
				case 2:
					mailMessage.Importance = MailPriority.High;
					break;
				}
				switch (A_0.@do())
				{
				case -1:
					mailMessage.Priority = MailPriority.Low;
					break;
				case 0:
					mailMessage.Priority = MailPriority.Normal;
					break;
				case 1:
					mailMessage.Priority = MailPriority.High;
					break;
				}
			}
			mailMessage.MailTransferEncodingHtml = MailTransferEncoding.QuotedPrintable;
			if (this.RtfInEmlMethod != RtfInEmlStorageMethod.None)
			{
				string text5 = A_0.d7();
				if (text5 != string.Empty)
				{
					RtfInEmlStorageMethod rtfInEmlMethod = this.RtfInEmlMethod;
					if (rtfInEmlMethod != RtfInEmlStorageMethod.AsAttachment)
					{
						if (rtfInEmlMethod == RtfInEmlStorageMethod.AsBodyPart)
						{
							mailMessage.BodyParts.Add("text/rtf");
							mailMessage.BodyParts["text/rtf"].Charset = Encoding.ASCII.EncodingName;
							mailMessage.BodyParts["text/rtf"].Text = text5;
						}
					}
					else
					{
						mailMessage.Attachments.Add(Encoding.ASCII.GetBytes(text5), "richbody.rtf", string.Empty, "text/rtf", null, NewAttachmentOptions.None, MailTransferEncoding.QuotedPrintable);
					}
				}
			}
			try
			{
				for (int k = 0; k < A_0.c5(); k++)
				{
					fl fl = A_0.c(k);
					try
					{
						if (fl.m() == 5)
						{
							MailMessage mailMessage3 = this.a(fl.q(), false);
							mailMessage.Attachments.Add(mailMessage3, mailMessage3.Subject, null, null, null, NewAttachmentOptions.None, MailTransferEncoding.Base64);
						}
						else
						{
							string text6 = fl.d();
							if (text6 == null || text6 == string.Empty)
							{
								text6 = fl.a();
							}
							if (fl.j())
							{
								mailMessage.Attachments.Add(fl.k(), text6, fl.t(), null, null, NewAttachmentOptions.Inline, MailTransferEncoding.Base64);
							}
							else
							{
								mailMessage.Attachments.Add(fl.k(), text6, fl.t(), null, null, NewAttachmentOptions.None, MailTransferEncoding.Base64);
							}
						}
					}
					catch (MailBeePstException)
					{
					}
				}
			}
			catch (Exception)
			{
			}
			mailMessage.BodyPlainText = A_0.d6();
			mailMessage.BodyHtmlText = A_0.c3();
			if (mailMessage.Charset == string.Empty && A_0.d4() != null)
			{
				mailMessage.Charset = A_0.d4();
			}
			if ((mailMessage.BodyHtmlText == null || mailMessage.BodyHtmlText == string.Empty) && A_0.d7() != null && A_0.d7() != string.Empty)
			{
				if (ba.a(A_0.d7()))
				{
					mailMessage.BodyHtmlText = ba.a(A_0.d7(), Global.DefaultEncoding);
					mailMessage.BodyHtmlText = mailMessage.BodyHtmlText.Replace("http://outlook/outlook9/specs/welcomemsg/", "cid:").Replace("d\\plain", string.Empty).Replace("d\\qc\\plain\\f0", string.Empty);
				}
				else
				{
					try
					{
						ip ip = cb.b(A_0.d7().Trim(new char[1]), new g5[0]);
						du du = new du();
						du.b("NonBreakingSpace=&nbsp;,LeftSingleQuote=&#8216;,RightSingleQuote=&#8217;,LeftDoubleQuote=&#8220;,RightDoubleQuote=&#8221;");
						string text7 = new @is(ip, du).au();
						foreach (object obj2 in new Regex("<img width=\"0\" height=\"0\" src=\"(?<num>\\d+).bmp\" />").Matches(text7))
						{
							string value = ((Match)obj2).Groups["num"].Value;
							text7 = text7.Replace(string.Format("<img width=\"0\" height=\"0\" src=\"{0}.bmp\" />", value), string.Format("<img src=\"cid:outlook_rtf_{0}.bmp\" />", value));
						}
						mailMessage.BodyHtmlText = text7;
					}
					catch (Exception)
					{
					}
				}
			}
			if (A_0.gr() == "REPORT.IPM.Note.NDR")
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("Arrival-Date: " + A_0.c6().ToString() + "\r\n");
				stringBuilder.Append("Final-Recipient: rfc822; " + A_0.du() + "\r\n");
				stringBuilder.Append("Action: failed");
				mailMessage.BodyParts.Add("message/delivery-status").Text = stringBuilder.ToString();
			}
			string[] array3 = A_0.g9();
			if (array3.Length != 0)
			{
				string text8 = string.Empty;
				foreach (string text9 in array3)
				{
					text8 += ((text8 != string.Empty) ? (";" + text9) : text9);
				}
				mailMessage.Headers["XCategories"] = text8;
			}
			return mailMessage;
		}

		/// <summary>
		/// Gets this PST object as <see cref="T:MailBee.Mime.MailMessage" /> object.
		/// </summary>
		/// <returns>A <see cref="T:MailBee.Mime.MailMessage" /> object with "X-Msg" headers set.</returns>
		/// <remarks>This method is useful if you want to work with this Message item as a <see cref="T:MailBee.Mime.MailMessage" /> object
		/// and have all the special message properties (which are stored in .PST file) be available as message headers.
		/// If you want to work with these values separately and do not include them into the message headers, use
		/// <see cref="P:MailBee.Outlook.PstMessage.PstFields" /> property to access these values and <see cref="M:MailBee.Outlook.PstMessage.GetAsMailMessage(System.Boolean)" /> overload to
		/// get the mail message without special headers.</remarks>
		// Token: 0x060030ED RID: 12525 RVA: 0x000E5834 File Offset: 0x000E4834
		public override MailMessage GetAsMailMessage()
		{
			return this.GetAsMailMessage(true);
		}

		/// <overloads>Gets this PST object as <see cref="T:MailBee.Mime.MailMessage" /> object.</overloads>
		/// <summary>
		/// Gets this PST object as <see cref="T:MailBee.Mime.MailMessage" /> object with or without "X-Msg" headers.
		/// </summary>
		/// <param name="includeHeaders">If <b>true</b>, "X-Msg" headers will be included in
		/// the resulting message; otherwise, not.</param>
		/// <returns>A <see cref="T:MailBee.Mime.MailMessage" /> object representing an e-mail exracted from .PST file.</returns>
		/// <remarks>
		/// <para>"X-Msg" headers are <see cref="P:MailBee.Outlook.PstMessage.PstFields" /> values converted into strings and added to the message as
		/// "X-Msg-" + PstFieldName headers. You can access <see cref="P:MailBee.Outlook.PstMessage.PstFields" /> separately and specify <paramref name="includeHeaders" />
		/// as <b>false</b> if you do not want to add these values as the message headers (useful if you want to keep the message
		/// in its original form).</para>
		/// <para>Using <see cref="P:MailBee.Outlook.PstMessage.PstFields" /> instead of accessing "X-Msg" headers has another benefit. "X-Msg" headers
		/// are already converted to strings while <see cref="P:MailBee.Outlook.PstMessage.PstFields" /> values keep their original data types.
		/// The only reason to have "X-Msg" headers in the message is if you want to transfer the message to another system
		/// or save it into a file/stream/.XML and process the message later.</para>
		/// </remarks>
		// Token: 0x060030EE RID: 12526 RVA: 0x000E5840 File Offset: 0x000E4840
		public MailMessage GetAsMailMessage(bool includeHeaders)
		{
			MailMessage mailMessage = this.a((co)this.a, true);
			if (includeHeaders)
			{
				return base.a(mailMessage);
			}
			return mailMessage;
		}

		/// <summary>
		/// Gets the PST ID of this item.
		/// </summary>
		/// <value>The integer value which uniquely identifies this item in the .PST file.</value>
		/// <remarks>You can use <see cref="M:MailBee.Outlook.PstReader.GetItemByID(System.Int32)" /> method to directly access this item via ID.</remarks>
		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x060030EF RID: 12527 RVA: 0x000E586C File Offset: 0x000E486C
		public override int PstID
		{
			get
			{
				return base.PstID;
			}
		}

		// Token: 0x0400203A RID: 8250
		private new RtfInEmlStorageMethod a;
	}
}
