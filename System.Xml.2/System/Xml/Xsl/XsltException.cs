using System;
using System.Globalization;
using System.Resources;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Xml.Utils;

namespace System.Xml.Xsl
{
	/// <summary>The exception that is thrown when an error occurs while processing an XSLT transformation.</summary>
	// Token: 0x020002DC RID: 732
	[Serializable]
	public class XsltException : SystemException
	{
		/// <summary>Initializes a new instance of the <see langword="XsltException" /> class using the information in the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and <see cref="T:System.Runtime.Serialization.StreamingContext" /> objects.</summary>
		/// <param name="info">The <see langword="SerializationInfo" /> object containing all the properties of an <see langword="XsltException" />. </param>
		/// <param name="context">The <see langword="StreamingContext" /> object. </param>
		// Token: 0x06002BCF RID: 11215 RVA: 0x000E80C8 File Offset: 0x000E62C8
		protected XsltException(SerializationInfo info, StreamingContext context)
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
				this.message = XsltException.CreateMessage(this.res, this.args, this.sourceUri, this.lineNumber, this.linePosition);
				return;
			}
			this.message = null;
		}

		/// <summary>Streams all the <see langword="XsltException" /> properties into the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> class for the given <see cref="T:System.Runtime.Serialization.StreamingContext" />.</summary>
		/// <param name="info">The <see langword="SerializationInfo" /> object. </param>
		/// <param name="context">The <see langword="StreamingContext" /> object. </param>
		// Token: 0x06002BD0 RID: 11216 RVA: 0x000E81EC File Offset: 0x000E63EC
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

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Xsl.XsltException" /> class.</summary>
		// Token: 0x06002BD1 RID: 11217 RVA: 0x000E8266 File Offset: 0x000E6466
		public XsltException()
			: this(string.Empty, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Xsl.XsltException" /> class with a specified error message. </summary>
		/// <param name="message">The message that describes the error.</param>
		// Token: 0x06002BD2 RID: 11218 RVA: 0x000E8274 File Offset: 0x000E6474
		public XsltException(string message)
			: this(message, null)
		{
		}

		/// <summary>Initializes a new instance of the <see langword="XsltException" /> class.</summary>
		/// <param name="message">The description of the error condition. </param>
		/// <param name="innerException">The <see cref="T:System.Exception" /> which threw the <see langword="XsltException" />, if any. This value can be <see langword="null" />. </param>
		// Token: 0x06002BD3 RID: 11219 RVA: 0x000E827E File Offset: 0x000E647E
		public XsltException(string message, Exception innerException)
			: this("Xml_UserException", new string[] { message }, null, 0, 0, innerException)
		{
		}

		// Token: 0x06002BD4 RID: 11220 RVA: 0x000E8299 File Offset: 0x000E6499
		internal static XsltException Create(string res, params string[] args)
		{
			return new XsltException(res, args, null, 0, 0, null);
		}

		// Token: 0x06002BD5 RID: 11221 RVA: 0x000E82A6 File Offset: 0x000E64A6
		internal static XsltException Create(string res, string[] args, Exception inner)
		{
			return new XsltException(res, args, null, 0, 0, inner);
		}

		// Token: 0x06002BD6 RID: 11222 RVA: 0x000E82B3 File Offset: 0x000E64B3
		internal XsltException(string res, string[] args, string sourceUri, int lineNumber, int linePosition, Exception inner)
			: base(XsltException.CreateMessage(res, args, sourceUri, lineNumber, linePosition), inner)
		{
			base.HResult = -2146231998;
			this.res = res;
			this.sourceUri = sourceUri;
			this.lineNumber = lineNumber;
			this.linePosition = linePosition;
		}

		/// <summary>Gets the location path of the style sheet.</summary>
		/// <returns>The location path of the style sheet.</returns>
		// Token: 0x17000993 RID: 2451
		// (get) Token: 0x06002BD7 RID: 11223 RVA: 0x000E82F2 File Offset: 0x000E64F2
		public virtual string SourceUri
		{
			get
			{
				return this.sourceUri;
			}
		}

		/// <summary>Gets the line number indicating where the error occurred in the style sheet.</summary>
		/// <returns>The line number indicating where the error occurred in the style sheet.</returns>
		// Token: 0x17000994 RID: 2452
		// (get) Token: 0x06002BD8 RID: 11224 RVA: 0x000E82FA File Offset: 0x000E64FA
		public virtual int LineNumber
		{
			get
			{
				return this.lineNumber;
			}
		}

		/// <summary>Gets the line position indicating where the error occurred in the style sheet.</summary>
		/// <returns>The line position indicating where the error occurred in the style sheet.</returns>
		// Token: 0x17000995 RID: 2453
		// (get) Token: 0x06002BD9 RID: 11225 RVA: 0x000E8302 File Offset: 0x000E6502
		public virtual int LinePosition
		{
			get
			{
				return this.linePosition;
			}
		}

		/// <summary>Gets the formatted error message describing the current exception.</summary>
		/// <returns>The formatted error message describing the current exception.</returns>
		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x06002BDA RID: 11226 RVA: 0x000E830A File Offset: 0x000E650A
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

		// Token: 0x06002BDB RID: 11227 RVA: 0x000E8324 File Offset: 0x000E6524
		private static string CreateMessage(string res, string[] args, string sourceUri, int lineNumber, int linePosition)
		{
			string text2;
			try
			{
				string text = XsltException.FormatMessage(res, args);
				if (res != "Xslt_CompileError" && lineNumber != 0)
				{
					text = text + " " + XsltException.FormatMessage("Xml_ErrorFilePosition", new string[]
					{
						sourceUri,
						lineNumber.ToString(CultureInfo.InvariantCulture),
						linePosition.ToString(CultureInfo.InvariantCulture)
					});
				}
				text2 = text;
			}
			catch (MissingManifestResourceException)
			{
				text2 = "UNKNOWN(" + res + ")";
			}
			return text2;
		}

		// Token: 0x06002BDC RID: 11228 RVA: 0x000E83B0 File Offset: 0x000E65B0
		private static string FormatMessage(string key, params string[] args)
		{
			string text = Res.GetString(key);
			if (text != null && args != null)
			{
				text = string.Format(CultureInfo.InvariantCulture, text, args);
			}
			return text;
		}

		// Token: 0x0400132F RID: 4911
		private string res;

		// Token: 0x04001330 RID: 4912
		private string[] args;

		// Token: 0x04001331 RID: 4913
		private string sourceUri;

		// Token: 0x04001332 RID: 4914
		private int lineNumber;

		// Token: 0x04001333 RID: 4915
		private int linePosition;

		// Token: 0x04001334 RID: 4916
		private string message;
	}
}
