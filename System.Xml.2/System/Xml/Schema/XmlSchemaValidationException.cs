using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Xml.Schema
{
	/// <summary>Represents the exception thrown when XML Schema Definition Language (XSD) schema validation errors and warnings are encountered in an XML document being validated. </summary>
	// Token: 0x020002B7 RID: 695
	[Serializable]
	public class XmlSchemaValidationException : XmlSchemaException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaValidationException" /> class with the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and <see cref="T:System.Runtime.Serialization.StreamingContext" /> objects specified.</summary>
		/// <param name="info">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object.</param>
		/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> object.</param>
		// Token: 0x06002824 RID: 10276 RVA: 0x000D2403 File Offset: 0x000D0603
		protected XmlSchemaValidationException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>Constructs a new <see cref="T:System.Xml.Schema.XmlSchemaValidationException" /> object with the given <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and <see cref="T:System.Runtime.Serialization.StreamingContext" /> information that contains all the properties of the <see cref="T:System.Xml.Schema.XmlSchemaValidationException" />.</summary>
		/// <param name="info">
		///       <see cref="T:System.Runtime.Serialization.SerializationInfo" />
		///     </param>
		/// <param name="context">
		///       <see cref="T:System.Runtime.Serialization.StreamingContext" />
		///     </param>
		// Token: 0x06002825 RID: 10277 RVA: 0x000D240D File Offset: 0x000D060D
		[SecurityPermission(SecurityAction.LinkDemand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaValidationException" /> class.</summary>
		// Token: 0x06002826 RID: 10278 RVA: 0x000D2417 File Offset: 0x000D0617
		public XmlSchemaValidationException()
			: base(null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaValidationException" /> class with the exception message specified.</summary>
		/// <param name="message">A <see langword="string" /> description of the error condition.</param>
		// Token: 0x06002827 RID: 10279 RVA: 0x000D2420 File Offset: 0x000D0620
		public XmlSchemaValidationException(string message)
			: base(message, null, 0, 0)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaValidationException" /> class with the exception message and original <see cref="T:System.Exception" /> object that caused this exception specified.</summary>
		/// <param name="message">A <see langword="string" /> description of the error condition.</param>
		/// <param name="innerException">The original <see cref="T:System.Exception" /> object that caused this exception.</param>
		// Token: 0x06002828 RID: 10280 RVA: 0x000D242C File Offset: 0x000D062C
		public XmlSchemaValidationException(string message, Exception innerException)
			: base(message, innerException, 0, 0)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaValidationException" /> class with the exception message specified, and the original <see cref="T:System.Exception" /> object, line number, and line position of the XML that cause this exception specified.</summary>
		/// <param name="message">A <see langword="string" /> description of the error condition.</param>
		/// <param name="innerException">The original <see cref="T:System.Exception" /> object that caused this exception.</param>
		/// <param name="lineNumber">The line number of the XML that caused this exception.</param>
		/// <param name="linePosition">The line position of the XML that caused this exception.</param>
		// Token: 0x06002829 RID: 10281 RVA: 0x000D2438 File Offset: 0x000D0638
		public XmlSchemaValidationException(string message, Exception innerException, int lineNumber, int linePosition)
			: base(message, innerException, lineNumber, linePosition)
		{
		}

		// Token: 0x0600282A RID: 10282 RVA: 0x000D2445 File Offset: 0x000D0645
		internal XmlSchemaValidationException(string res, string[] args)
			: base(res, args, null, null, 0, 0, null)
		{
		}

		// Token: 0x0600282B RID: 10283 RVA: 0x000D2454 File Offset: 0x000D0654
		internal XmlSchemaValidationException(string res, string arg)
			: base(res, new string[] { arg }, null, null, 0, 0, null)
		{
		}

		// Token: 0x0600282C RID: 10284 RVA: 0x000D246C File Offset: 0x000D066C
		internal XmlSchemaValidationException(string res, string arg, string sourceUri, int lineNumber, int linePosition)
			: base(res, new string[] { arg }, null, sourceUri, lineNumber, linePosition, null)
		{
		}

		// Token: 0x0600282D RID: 10285 RVA: 0x000D2486 File Offset: 0x000D0686
		internal XmlSchemaValidationException(string res, string sourceUri, int lineNumber, int linePosition)
			: base(res, null, null, sourceUri, lineNumber, linePosition, null)
		{
		}

		// Token: 0x0600282E RID: 10286 RVA: 0x000D2496 File Offset: 0x000D0696
		internal XmlSchemaValidationException(string res, string[] args, string sourceUri, int lineNumber, int linePosition)
			: base(res, args, null, sourceUri, lineNumber, linePosition, null)
		{
		}

		// Token: 0x0600282F RID: 10287 RVA: 0x000D24A7 File Offset: 0x000D06A7
		internal XmlSchemaValidationException(string res, string[] args, Exception innerException, string sourceUri, int lineNumber, int linePosition)
			: base(res, args, innerException, sourceUri, lineNumber, linePosition, null)
		{
		}

		// Token: 0x06002830 RID: 10288 RVA: 0x000D24B9 File Offset: 0x000D06B9
		internal XmlSchemaValidationException(string res, string[] args, object sourceNode)
			: base(res, args, null, null, 0, 0, null)
		{
			this.sourceNodeObject = sourceNode;
		}

		// Token: 0x06002831 RID: 10289 RVA: 0x000D24CF File Offset: 0x000D06CF
		internal XmlSchemaValidationException(string res, string[] args, string sourceUri, object sourceNode)
			: base(res, args, null, sourceUri, 0, 0, null)
		{
			this.sourceNodeObject = sourceNode;
		}

		// Token: 0x06002832 RID: 10290 RVA: 0x000D24E6 File Offset: 0x000D06E6
		internal XmlSchemaValidationException(string res, string[] args, string sourceUri, int lineNumber, int linePosition, XmlSchemaObject source, object sourceNode)
			: base(res, args, null, sourceUri, lineNumber, linePosition, source)
		{
			this.sourceNodeObject = sourceNode;
		}

		/// <summary>Gets the XML node that caused this <see cref="T:System.Xml.Schema.XmlSchemaValidationException" />.</summary>
		/// <returns>The XML node that caused this <see cref="T:System.Xml.Schema.XmlSchemaValidationException" />.</returns>
		// Token: 0x17000950 RID: 2384
		// (get) Token: 0x06002833 RID: 10291 RVA: 0x000D2500 File Offset: 0x000D0700
		public object SourceObject
		{
			get
			{
				return this.sourceNodeObject;
			}
		}

		/// <summary>Sets the XML node that causes the error.</summary>
		/// <param name="sourceObject">The source object.</param>
		// Token: 0x06002834 RID: 10292 RVA: 0x000D2508 File Offset: 0x000D0708
		protected internal void SetSourceObject(object sourceObject)
		{
			this.sourceNodeObject = sourceObject;
		}

		// Token: 0x0400116B RID: 4459
		private object sourceNodeObject;
	}
}
