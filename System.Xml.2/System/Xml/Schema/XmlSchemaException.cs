using System;
using System.Resources;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Xml.Schema
{
	/// <summary>Returns detailed information about the schema exception.</summary>
	// Token: 0x02000284 RID: 644
	[Serializable]
	public class XmlSchemaException : SystemException
	{
		/// <summary>Constructs a new <see langword="XmlSchemaException" /> object with the given <see langword="SerializationInfo" /> and <see langword="StreamingContext" /> information that contains all the properties of the <see langword="XmlSchemaException" />.</summary>
		/// <param name="info">SerializationInfo.</param>
		/// <param name="context">StreamingContext.</param>
		// Token: 0x060026A0 RID: 9888 RVA: 0x000CED50 File Offset: 0x000CCF50
		protected XmlSchemaException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			this.res = (string)info.GetValue("res", typeof(string));
			this.args = (string[])info.GetValue("args", typeof(string[]));
			this.sourceUri = (string)info.GetValue("sourceUri", typeof(string));
			this.lineNumber = (int)info.GetValue("lineNumber", typeof(int));
			this.linePosition = (int)info.GetValue("linePosition", typeof(int));
			string text = null;
			foreach (SerializationEntry serializationEntry in info)
			{
				if (serializationEntry.Name == "version")
				{
					text = (string)serializationEntry.Value;
				}
			}
			if (text == null)
			{
				this.message = XmlSchemaException.CreateMessage(this.res, this.args);
				return;
			}
			this.message = null;
		}

		/// <summary>Streams all the <see langword="XmlSchemaException" /> properties into the <see langword="SerializationInfo" /> class for the given <see langword="StreamingContext" />.</summary>
		/// <param name="info">The <see langword="SerializationInfo" />. </param>
		/// <param name="context">The <see langword="StreamingContext" /> information. </param>
		// Token: 0x060026A1 RID: 9889 RVA: 0x000CEE64 File Offset: 0x000CD064
		[SecurityPermission(SecurityAction.LinkDemand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue("res", this.res);
			info.AddValue("args", this.args);
			info.AddValue("sourceUri", this.sourceUri);
			info.AddValue("lineNumber", this.lineNumber);
			info.AddValue("linePosition", this.linePosition);
			info.AddValue("version", "2.0");
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaException" /> class.</summary>
		// Token: 0x060026A2 RID: 9890 RVA: 0x000CEEDE File Offset: 0x000CD0DE
		public XmlSchemaException()
			: this(null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaException" /> class with the exception message specified.</summary>
		/// <param name="message">A <see langword="string" /> description of the error condition.</param>
		// Token: 0x060026A3 RID: 9891 RVA: 0x000CEEE7 File Offset: 0x000CD0E7
		public XmlSchemaException(string message)
			: this(message, null, 0, 0)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaException" /> class with the exception message and original <see cref="T:System.Exception" /> object that caused this exception specified.</summary>
		/// <param name="message">A <see langword="string" /> description of the error condition.</param>
		/// <param name="innerException">The original T:System.Exception object that caused this exception.</param>
		// Token: 0x060026A4 RID: 9892 RVA: 0x000CEEF3 File Offset: 0x000CD0F3
		public XmlSchemaException(string message, Exception innerException)
			: this(message, innerException, 0, 0)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaException" /> class with the exception message specified, and the original <see cref="T:System.Exception" /> object, line number, and line position of the XML that cause this exception specified.</summary>
		/// <param name="message">A <see langword="string" /> description of the error condition.</param>
		/// <param name="innerException">The original T:System.Exception object that caused this exception.</param>
		/// <param name="lineNumber">The line number of the XML that caused this exception.</param>
		/// <param name="linePosition">The line position of the XML that caused this exception.</param>
		// Token: 0x060026A5 RID: 9893 RVA: 0x000CEEFF File Offset: 0x000CD0FF
		public XmlSchemaException(string message, Exception innerException, int lineNumber, int linePosition)
			: this((message == null) ? "Sch_DefaultException" : "Xml_UserException", new string[] { message }, innerException, null, lineNumber, linePosition, null)
		{
		}

		// Token: 0x060026A6 RID: 9894 RVA: 0x000CEF26 File Offset: 0x000CD126
		internal XmlSchemaException(string res, string[] args)
			: this(res, args, null, null, 0, 0, null)
		{
		}

		// Token: 0x060026A7 RID: 9895 RVA: 0x000CEF35 File Offset: 0x000CD135
		internal XmlSchemaException(string res, string arg)
			: this(res, new string[] { arg }, null, null, 0, 0, null)
		{
		}

		// Token: 0x060026A8 RID: 9896 RVA: 0x000CEF4D File Offset: 0x000CD14D
		internal XmlSchemaException(string res, string arg, string sourceUri, int lineNumber, int linePosition)
			: this(res, new string[] { arg }, null, sourceUri, lineNumber, linePosition, null)
		{
		}

		// Token: 0x060026A9 RID: 9897 RVA: 0x000CEF67 File Offset: 0x000CD167
		internal XmlSchemaException(string res, string sourceUri, int lineNumber, int linePosition)
			: this(res, null, null, sourceUri, lineNumber, linePosition, null)
		{
		}

		// Token: 0x060026AA RID: 9898 RVA: 0x000CEF77 File Offset: 0x000CD177
		internal XmlSchemaException(string res, string[] args, string sourceUri, int lineNumber, int linePosition)
			: this(res, args, null, sourceUri, lineNumber, linePosition, null)
		{
		}

		// Token: 0x060026AB RID: 9899 RVA: 0x000CEF88 File Offset: 0x000CD188
		internal XmlSchemaException(string res, XmlSchemaObject source)
			: this(res, null, source)
		{
		}

		// Token: 0x060026AC RID: 9900 RVA: 0x000CEF93 File Offset: 0x000CD193
		internal XmlSchemaException(string res, string arg, XmlSchemaObject source)
			: this(res, new string[] { arg }, source)
		{
		}

		// Token: 0x060026AD RID: 9901 RVA: 0x000CEFA7 File Offset: 0x000CD1A7
		internal XmlSchemaException(string res, string[] args, XmlSchemaObject source)
			: this(res, args, null, source.SourceUri, source.LineNumber, source.LinePosition, source)
		{
		}

		// Token: 0x060026AE RID: 9902 RVA: 0x000CEFC8 File Offset: 0x000CD1C8
		internal XmlSchemaException(string res, string[] args, Exception innerException, string sourceUri, int lineNumber, int linePosition, XmlSchemaObject source)
			: base(XmlSchemaException.CreateMessage(res, args), innerException)
		{
			base.HResult = -2146231999;
			this.res = res;
			this.args = args;
			this.sourceUri = sourceUri;
			this.lineNumber = lineNumber;
			this.linePosition = linePosition;
			this.sourceSchemaObject = source;
		}

		// Token: 0x060026AF RID: 9903 RVA: 0x000CF01C File Offset: 0x000CD21C
		internal static string CreateMessage(string res, string[] args)
		{
			string text;
			try
			{
				text = Res.GetString(res, args);
			}
			catch (MissingManifestResourceException)
			{
				text = "UNKNOWN(" + res + ")";
			}
			return text;
		}

		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x060026B0 RID: 9904 RVA: 0x000CF05C File Offset: 0x000CD25C
		internal string GetRes
		{
			get
			{
				return this.res;
			}
		}

		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x060026B1 RID: 9905 RVA: 0x000CF064 File Offset: 0x000CD264
		internal string[] Args
		{
			get
			{
				return this.args;
			}
		}

		/// <summary>Gets the Uniform Resource Identifier (URI) location of the schema that caused the exception.</summary>
		/// <returns>The URI location of the schema that caused the exception.</returns>
		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x060026B2 RID: 9906 RVA: 0x000CF06C File Offset: 0x000CD26C
		public string SourceUri
		{
			get
			{
				return this.sourceUri;
			}
		}

		/// <summary>Gets the line number indicating where the error occurred.</summary>
		/// <returns>The line number indicating where the error occurred.</returns>
		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x060026B3 RID: 9907 RVA: 0x000CF074 File Offset: 0x000CD274
		public int LineNumber
		{
			get
			{
				return this.lineNumber;
			}
		}

		/// <summary>Gets the line position indicating where the error occurred.</summary>
		/// <returns>The line position indicating where the error occurred.</returns>
		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x060026B4 RID: 9908 RVA: 0x000CF07C File Offset: 0x000CD27C
		public int LinePosition
		{
			get
			{
				return this.linePosition;
			}
		}

		/// <summary>The <see langword="XmlSchemaObject" /> that produced the <see langword="XmlSchemaException" />.</summary>
		/// <returns>A valid object instance represents a structural validation error in the XML Schema Object Model (SOM).</returns>
		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x060026B5 RID: 9909 RVA: 0x000CF084 File Offset: 0x000CD284
		public XmlSchemaObject SourceSchemaObject
		{
			get
			{
				return this.sourceSchemaObject;
			}
		}

		// Token: 0x060026B6 RID: 9910 RVA: 0x000CF08C File Offset: 0x000CD28C
		internal void SetSource(string sourceUri, int lineNumber, int linePosition)
		{
			this.sourceUri = sourceUri;
			this.lineNumber = lineNumber;
			this.linePosition = linePosition;
		}

		// Token: 0x060026B7 RID: 9911 RVA: 0x000CF0A3 File Offset: 0x000CD2A3
		internal void SetSchemaObject(XmlSchemaObject source)
		{
			this.sourceSchemaObject = source;
		}

		// Token: 0x060026B8 RID: 9912 RVA: 0x000CF0AC File Offset: 0x000CD2AC
		internal void SetSource(XmlSchemaObject source)
		{
			this.sourceSchemaObject = source;
			this.sourceUri = source.SourceUri;
			this.lineNumber = source.LineNumber;
			this.linePosition = source.LinePosition;
		}

		// Token: 0x060026B9 RID: 9913 RVA: 0x000CF0D9 File Offset: 0x000CD2D9
		internal void SetResourceId(string resourceId)
		{
			this.res = resourceId;
		}

		/// <summary>Gets the description of the error condition of this exception.</summary>
		/// <returns>The description of the error condition of this exception.</returns>
		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x060026BA RID: 9914 RVA: 0x000CF0E2 File Offset: 0x000CD2E2
		public override string Message
		{
			get
			{
				if (this.message != null)
				{
					return this.message;
				}
				return base.Message;
			}
		}

		// Token: 0x040010DD RID: 4317
		private string res;

		// Token: 0x040010DE RID: 4318
		private string[] args;

		// Token: 0x040010DF RID: 4319
		private string sourceUri;

		// Token: 0x040010E0 RID: 4320
		private int lineNumber;

		// Token: 0x040010E1 RID: 4321
		private int linePosition;

		// Token: 0x040010E2 RID: 4322
		[NonSerialized]
		private XmlSchemaObject sourceSchemaObject;

		// Token: 0x040010E3 RID: 4323
		private string message;
	}
}
