using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents the body of a message.
	/// </summary>
	// Token: 0x020000A2 RID: 162
	public sealed class TextBody : MessageBody
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.TextBody" /> class.
		/// </summary>
		// Token: 0x0600075F RID: 1887 RVA: 0x0001913D File Offset: 0x0001813D
		public TextBody()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.TextBody" /> class.
		/// </summary>
		/// <param name="text">The text of the message body.</param>
		// Token: 0x06000760 RID: 1888 RVA: 0x00019145 File Offset: 0x00018145
		public TextBody(string text)
			: base(BodyType.Text, text)
		{
		}

		/// <summary>
		/// Defines an implicit conversation between a string and TextBody.
		/// </summary>
		/// <param name="textBody">The string to convert to TextBody, assumed to be HTML.</param>
		/// <returns>A TextBody initialized with the specified string.</returns>
		// Token: 0x06000761 RID: 1889 RVA: 0x0001914F File Offset: 0x0001814F
		public new static implicit operator TextBody(string textBody)
		{
			return new TextBody(textBody);
		}
	}
}
