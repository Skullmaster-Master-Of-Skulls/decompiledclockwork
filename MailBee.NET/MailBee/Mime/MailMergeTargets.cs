using System;

namespace MailBee.Mime
{
	/// <summary>
	/// Defines mail message elements where patterns should be searched and replaced with actual values
	/// during mail merge operation.
	/// <seealso cref="P:MailBee.Mime.MailMessage.Merge" />
	/// </summary>
	/// <remarks>
	/// <see cref="M:MailBee.Mime.MailMerge.Replace(System.String,System.String,MailBee.Mime.MailMergeTargets)">MailMerge.Replace</see> method performs search and replacement
	/// in the parts of the message specified by <i>targets</i> parameter (which has <see cref="T:MailBee.Mime.MailMergeTargets" /> type).
	/// <see cref="T:MailBee.Mime.MailMergeTargets" /> has no effect on attachments. This is because <see cref="M:MailBee.Mime.MailMerge.Replace(System.String,System.String)" /> 
	/// method can add attachments only if their patterns have been added through <see cref="M:MailBee.Mime.MailMerge.AddAttachmentPattern(System.String)" /> method. 
	/// </remarks>
	// Token: 0x0200054C RID: 1356
	[Flags]
	public enum MailMergeTargets
	{
		/// <summary>
		/// No elements.
		/// </summary>
		// Token: 0x04001EBF RID: 7871
		None = 0,
		/// <summary>
		/// The plain-text body of the message.
		/// </summary>
		// Token: 0x04001EC0 RID: 7872
		BodyPlainText = 1,
		/// <summary>
		/// The HTML body of the message.
		/// </summary>
		// Token: 0x04001EC1 RID: 7873
		BodyHtmlText = 2,
		/// <summary>
		/// The <see cref="P:MailBee.Mime.MailMessage.From" /> field.
		/// </summary>
		// Token: 0x04001EC2 RID: 7874
		From = 4,
		/// <summary>
		/// The <see cref="P:MailBee.Mime.MailMessage.ReplyTo" /> field.
		/// </summary>
		// Token: 0x04001EC3 RID: 7875
		ReplyTo = 8,
		/// <summary>
		/// The <see cref="P:MailBee.Mime.MailMessage.To" />, <see cref="P:MailBee.Mime.MailMessage.Cc" />, <see cref="P:MailBee.Mime.MailMessage.Bcc" /> fields.
		/// </summary>
		// Token: 0x04001EC4 RID: 7876
		Recipients = 16,
		/// <summary>
		/// The <see cref="P:MailBee.Mime.MailMessage.Subject" /> field.
		/// </summary>
		// Token: 0x04001EC5 RID: 7877
		Subject = 32,
		/// <summary>
		/// All other parts of the message excluding attachments. Examples are custom headers and text body parts.
		/// </summary>
		// Token: 0x04001EC6 RID: 7878
		Other = 64,
		/// <summary>
		/// All message elements listed above.
		/// </summary>
		// Token: 0x04001EC7 RID: 7879
		All = 127
	}
}
