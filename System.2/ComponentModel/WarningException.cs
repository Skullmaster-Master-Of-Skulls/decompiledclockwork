using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	/// <summary>Specifies an exception that is handled as a warning instead of an error.</summary>
	// Token: 0x020005B9 RID: 1465
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[Serializable]
	public class WarningException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.WarningException" /> class.</summary>
		// Token: 0x060036E8 RID: 14056 RVA: 0x000EEE11 File Offset: 0x000ED011
		public WarningException()
			: this(null, null, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.WarningException" /> class with the specified message and no Help file.</summary>
		/// <param name="message">The message to display to the end user.</param>
		// Token: 0x060036E9 RID: 14057 RVA: 0x000EEE1C File Offset: 0x000ED01C
		public WarningException(string message)
			: this(message, null, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.WarningException" /> class with the specified message, and with access to the specified Help file.</summary>
		/// <param name="message">The message to display to the end user.</param>
		/// <param name="helpUrl">The Help file to display if the user requests help.</param>
		// Token: 0x060036EA RID: 14058 RVA: 0x000EEE27 File Offset: 0x000ED027
		public WarningException(string message, string helpUrl)
			: this(message, helpUrl, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.WarningException" /> class with the specified detailed description and the specified exception.</summary>
		/// <param name="message">A detailed description of the error.</param>
		/// <param name="innerException">A reference to the inner exception that is the cause of this exception.</param>
		// Token: 0x060036EB RID: 14059 RVA: 0x000EEE32 File Offset: 0x000ED032
		public WarningException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.WarningException" /> class with the specified message, and with access to the specified Help file and topic.</summary>
		/// <param name="message">The message to display to the end user.</param>
		/// <param name="helpUrl">The Help file to display if the user requests help.</param>
		/// <param name="helpTopic">The Help topic to display if the user requests help.</param>
		// Token: 0x060036EC RID: 14060 RVA: 0x000EEE3C File Offset: 0x000ED03C
		public WarningException(string message, string helpUrl, string helpTopic)
			: base(message)
		{
			this.helpUrl = helpUrl;
			this.helpTopic = helpTopic;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.WarningException" /> class using the specified serialization data and context.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> to be used for deserialization.</param>
		/// <param name="context">The destination to be used for deserialization.</param>
		// Token: 0x060036ED RID: 14061 RVA: 0x000EEE54 File Offset: 0x000ED054
		protected WarningException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this.helpUrl = (string)info.GetValue("helpUrl", typeof(string));
			this.helpTopic = (string)info.GetValue("helpTopic", typeof(string));
		}

		/// <summary>Gets the Help file associated with the warning.</summary>
		/// <returns>The Help file associated with the warning.</returns>
		// Token: 0x17000D3A RID: 3386
		// (get) Token: 0x060036EE RID: 14062 RVA: 0x000EEEA9 File Offset: 0x000ED0A9
		public string HelpUrl
		{
			get
			{
				return this.helpUrl;
			}
		}

		/// <summary>Gets the Help topic associated with the warning.</summary>
		/// <returns>The Help topic associated with the warning.</returns>
		// Token: 0x17000D3B RID: 3387
		// (get) Token: 0x060036EF RID: 14063 RVA: 0x000EEEB1 File Offset: 0x000ED0B1
		public string HelpTopic
		{
			get
			{
				return this.helpTopic;
			}
		}

		/// <summary>Sets the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with the parameter name and additional exception information.</summary>
		/// <param name="info">Stores the data that was being used to serialize or deserialize the object that the <see cref="T:System.ComponentModel.Design.Serialization.CodeDomSerializer" /> was serializing or deserializing.</param>
		/// <param name="context">Describes the source and destination of the stream that generated the exception, as well as a means for serialization to retain that context and an additional caller-defined context.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		// Token: 0x060036F0 RID: 14064 RVA: 0x000EEEB9 File Offset: 0x000ED0B9
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.AddValue("helpUrl", this.helpUrl);
			info.AddValue("helpTopic", this.helpTopic);
			base.GetObjectData(info, context);
		}

		// Token: 0x04002AA0 RID: 10912
		private readonly string helpUrl;

		// Token: 0x04002AA1 RID: 10913
		private readonly string helpTopic;
	}
}
