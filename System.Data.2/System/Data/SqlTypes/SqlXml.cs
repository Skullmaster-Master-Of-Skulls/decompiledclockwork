using System;
using System.Data.Common;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace System.Data.SqlTypes
{
	/// <summary>Represents XML data stored in or retrieved from a server.</summary>
	// Token: 0x02000189 RID: 393
	[XmlSchemaProvider("GetXsdType")]
	[Serializable]
	public sealed class SqlXml : INullable, IXmlSerializable
	{
		/// <summary>Creates a new <see cref="T:System.Data.SqlTypes.SqlXml" /> instance.</summary>
		// Token: 0x06001798 RID: 6040 RVA: 0x000A88D4 File Offset: 0x000A7CD4
		public SqlXml()
		{
			this.SetNull();
		}

		// Token: 0x06001799 RID: 6041 RVA: 0x000A88F0 File Offset: 0x000A7CF0
		private SqlXml(bool fNull)
		{
			this.SetNull();
		}

		/// <summary>Creates a new <see cref="T:System.Data.SqlTypes.SqlXml" /> instance and associates it with the content of the supplied <see cref="T:System.Xml.XmlReader" />.</summary>
		/// <param name="value">An <see cref="T:System.Xml.XmlReader" />-derived class instance to be used as the value of the new <see cref="T:System.Data.SqlTypes.SqlXml" /> instance.</param>
		// Token: 0x0600179A RID: 6042 RVA: 0x000A890C File Offset: 0x000A7D0C
		public SqlXml(XmlReader value)
		{
			if (value == null)
			{
				this.SetNull();
				return;
			}
			this.m_fNotNull = true;
			this.firstCreateReader = true;
			this.m_stream = this.CreateMemoryStreamFromXmlReader(value);
		}

		/// <summary>Creates a new <see cref="T:System.Data.SqlTypes.SqlXml" /> instance, supplying the XML value from the supplied <see cref="T:System.IO.Stream" />-derived instance.</summary>
		/// <param name="value">A <see cref="T:System.IO.Stream" />-derived instance (such as <see cref="T:System.IO.FileStream" />) from which to load the <see cref="T:System.Data.SqlTypes.SqlXml" /> instance's Xml content.</param>
		// Token: 0x0600179B RID: 6043 RVA: 0x000A8944 File Offset: 0x000A7D44
		public SqlXml(Stream value)
		{
			if (value == null)
			{
				this.SetNull();
				return;
			}
			this.firstCreateReader = true;
			this.m_fNotNull = true;
			this.m_stream = value;
		}

		/// <summary>Gets the value of the XML content of this <see cref="T:System.Data.SqlTypes.SqlXml" /> as a <see cref="T:System.Xml.XmlReader" />.</summary>
		/// <returns>A <see cref="T:System.Xml.XmlReader" />-derived instance that contains the XML content. The actual type may vary (for example, the return value might be <see cref="T:System.Xml.XmlTextReader" />) depending on how the information is represented internally, on the server.</returns>
		/// <exception cref="T:System.Data.SqlTypes.SqlNullValueException">Attempt was made to access this property on a null instance of <see cref="T:System.Data.SqlTypes.SqlXml" />.</exception>
		// Token: 0x0600179C RID: 6044 RVA: 0x000A8978 File Offset: 0x000A7D78
		public XmlReader CreateReader()
		{
			if (this.IsNull)
			{
				throw new SqlNullValueException();
			}
			SqlXmlStreamWrapper sqlXmlStreamWrapper = new SqlXmlStreamWrapper(this.m_stream);
			if ((!this.firstCreateReader || sqlXmlStreamWrapper.CanSeek) && sqlXmlStreamWrapper.Position != 0L)
			{
				sqlXmlStreamWrapper.Seek(0L, SeekOrigin.Begin);
			}
			if (this.createSqlReaderMethodInfo == null)
			{
				this.createSqlReaderMethodInfo = SqlXml.CreateSqlReaderMethodInfo;
			}
			XmlReader xmlReader = SqlXml.CreateSqlXmlReader(sqlXmlStreamWrapper, false, false);
			this.firstCreateReader = false;
			return xmlReader;
		}

		// Token: 0x0600179D RID: 6045 RVA: 0x000A89EC File Offset: 0x000A7DEC
		internal static XmlReader CreateSqlXmlReader(Stream stream, bool closeInput = false, bool throwTargetInvocationExceptions = false)
		{
			XmlReaderSettings xmlReaderSettings = (closeInput ? SqlXml.DefaultXmlReaderSettingsCloseInput : SqlXml.DefaultXmlReaderSettings);
			XmlReader xmlReader;
			try
			{
				xmlReader = SqlXml.sqlReaderDelegate(stream, xmlReaderSettings, null);
			}
			catch (Exception ex)
			{
				if (!throwTargetInvocationExceptions || !ADP.IsCatchableExceptionType(ex))
				{
					throw;
				}
				throw new TargetInvocationException(ex);
			}
			return xmlReader;
		}

		// Token: 0x0600179E RID: 6046 RVA: 0x000A8A50 File Offset: 0x000A7E50
		[ReflectionPermission(SecurityAction.Assert, MemberAccess = true)]
		private static Func<Stream, XmlReaderSettings, XmlParserContext, XmlReader> CreateSqlReaderDelegate()
		{
			return (Func<Stream, XmlReaderSettings, XmlParserContext, XmlReader>)Delegate.CreateDelegate(typeof(Func<Stream, XmlReaderSettings, XmlParserContext, XmlReader>), SqlXml.CreateSqlReaderMethodInfo);
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x0600179F RID: 6047 RVA: 0x000A8A78 File Offset: 0x000A7E78
		private static MethodInfo CreateSqlReaderMethodInfo
		{
			get
			{
				if (SqlXml.s_createSqlReaderMethodInfo == null)
				{
					SqlXml.s_createSqlReaderMethodInfo = typeof(XmlReader).GetMethod("CreateSqlReader", BindingFlags.Static | BindingFlags.NonPublic);
				}
				return SqlXml.s_createSqlReaderMethodInfo;
			}
		}

		/// <summary>Indicates whether this instance represents a null <see cref="T:System.Data.SqlTypes.SqlXml" /> value.</summary>
		/// <returns>
		///   <see langword="true" /> if <see langword="Value" /> is null. Otherwise, <see langword="false" />.</returns>
		// Token: 0x1700033C RID: 828
		// (get) Token: 0x060017A0 RID: 6048 RVA: 0x000A8AB4 File Offset: 0x000A7EB4
		public bool IsNull
		{
			get
			{
				return !this.m_fNotNull;
			}
		}

		/// <summary>Gets the string representation of the XML content of this <see cref="T:System.Data.SqlTypes.SqlXml" /> instance.</summary>
		/// <returns>The string representation of the XML content.</returns>
		// Token: 0x1700033D RID: 829
		// (get) Token: 0x060017A1 RID: 6049 RVA: 0x000A8ACC File Offset: 0x000A7ECC
		public string Value
		{
			get
			{
				if (this.IsNull)
				{
					throw new SqlNullValueException();
				}
				StringWriter stringWriter = new StringWriter(null);
				XmlWriter xmlWriter = XmlWriter.Create(stringWriter, new XmlWriterSettings
				{
					CloseOutput = false,
					ConformanceLevel = ConformanceLevel.Fragment
				});
				XmlReader xmlReader = this.CreateReader();
				if (xmlReader.ReadState == ReadState.Initial)
				{
					xmlReader.Read();
				}
				while (!xmlReader.EOF)
				{
					xmlWriter.WriteNode(xmlReader, true);
				}
				xmlWriter.Flush();
				return stringWriter.ToString();
			}
		}

		/// <summary>Represents a null instance of the <see cref="T:System.Data.SqlTypes.SqlXml" /> type.</summary>
		/// <returns>A null instance of the <see cref="T:System.Data.SqlTypes.SqlXml" /> type.</returns>
		// Token: 0x1700033E RID: 830
		// (get) Token: 0x060017A2 RID: 6050 RVA: 0x000A8B40 File Offset: 0x000A7F40
		public static SqlXml Null
		{
			get
			{
				return new SqlXml(true);
			}
		}

		// Token: 0x060017A3 RID: 6051 RVA: 0x000A8B54 File Offset: 0x000A7F54
		private void SetNull()
		{
			this.m_fNotNull = false;
			this.m_stream = null;
			this.firstCreateReader = true;
		}

		// Token: 0x060017A4 RID: 6052 RVA: 0x000A8B78 File Offset: 0x000A7F78
		private Stream CreateMemoryStreamFromXmlReader(XmlReader reader)
		{
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.CloseOutput = false;
			xmlWriterSettings.ConformanceLevel = ConformanceLevel.Fragment;
			xmlWriterSettings.Encoding = Encoding.GetEncoding("utf-16");
			xmlWriterSettings.OmitXmlDeclaration = true;
			MemoryStream memoryStream = new MemoryStream();
			XmlWriter xmlWriter = XmlWriter.Create(memoryStream, xmlWriterSettings);
			if (reader.ReadState == ReadState.Closed)
			{
				throw new InvalidOperationException(SQLResource.ClosedXmlReaderMessage);
			}
			if (reader.ReadState == ReadState.Initial)
			{
				reader.Read();
			}
			while (!reader.EOF)
			{
				xmlWriter.WriteNode(reader, true);
			}
			xmlWriter.Flush();
			memoryStream.Seek(0L, SeekOrigin.Begin);
			return memoryStream;
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Serialization.IXmlSerializable.GetSchema" />.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchema" /> that describes the XML representation of the object that is produced by the <see cref="M:System.Xml.Serialization.IXmlSerializable.WriteXml(System.Xml.XmlWriter)" /> method and consumed by the <see cref="M:System.Xml.Serialization.IXmlSerializable.ReadXml(System.Xml.XmlReader)" /> method.</returns>
		// Token: 0x060017A5 RID: 6053 RVA: 0x000A8C04 File Offset: 0x000A8004
		XmlSchema IXmlSerializable.GetSchema()
		{
			return null;
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Serialization.IXmlSerializable.ReadXml(System.Xml.XmlReader)" />.</summary>
		/// <param name="r">An XmlReader.</param>
		// Token: 0x060017A6 RID: 6054 RVA: 0x000A8C14 File Offset: 0x000A8014
		void IXmlSerializable.ReadXml(XmlReader r)
		{
			string attribute = r.GetAttribute("nil", "http://www.w3.org/2001/XMLSchema-instance");
			if (attribute != null && XmlConvert.ToBoolean(attribute))
			{
				r.ReadInnerXml();
				this.SetNull();
				return;
			}
			this.m_fNotNull = true;
			this.firstCreateReader = true;
			this.m_stream = new MemoryStream();
			StreamWriter streamWriter = new StreamWriter(this.m_stream);
			streamWriter.Write(r.ReadInnerXml());
			streamWriter.Flush();
			if (this.m_stream.CanSeek)
			{
				this.m_stream.Seek(0L, SeekOrigin.Begin);
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Serialization.IXmlSerializable.WriteXml(System.Xml.XmlWriter)" />.</summary>
		/// <param name="writer">An XmlWriter</param>
		// Token: 0x060017A7 RID: 6055 RVA: 0x000A8CA0 File Offset: 0x000A80A0
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
			if (this.IsNull)
			{
				writer.WriteAttributeString("xsi", "nil", "http://www.w3.org/2001/XMLSchema-instance", "true");
			}
			else
			{
				XmlReader xmlReader = this.CreateReader();
				if (xmlReader.ReadState == ReadState.Initial)
				{
					xmlReader.Read();
				}
				while (!xmlReader.EOF)
				{
					writer.WriteNode(xmlReader, true);
				}
			}
			writer.Flush();
		}

		/// <summary>Returns the XML Schema definition language (XSD) of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</summary>
		/// <param name="schemaSet">An <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</param>
		/// <returns>A string that indicates the XSD of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</returns>
		// Token: 0x060017A8 RID: 6056 RVA: 0x000A8D00 File Offset: 0x000A8100
		public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			return new XmlQualifiedName("anyType", "http://www.w3.org/2001/XMLSchema");
		}

		// Token: 0x04000E50 RID: 3664
		private bool m_fNotNull;

		// Token: 0x04000E51 RID: 3665
		private Stream m_stream;

		// Token: 0x04000E52 RID: 3666
		private bool firstCreateReader;

		// Token: 0x04000E53 RID: 3667
		private MethodInfo createSqlReaderMethodInfo;

		// Token: 0x04000E54 RID: 3668
		private static readonly Func<Stream, XmlReaderSettings, XmlParserContext, XmlReader> sqlReaderDelegate = SqlXml.CreateSqlReaderDelegate();

		// Token: 0x04000E55 RID: 3669
		private static readonly XmlReaderSettings DefaultXmlReaderSettings = new XmlReaderSettings
		{
			ConformanceLevel = ConformanceLevel.Fragment
		};

		// Token: 0x04000E56 RID: 3670
		private static readonly XmlReaderSettings DefaultXmlReaderSettingsCloseInput = new XmlReaderSettings
		{
			ConformanceLevel = ConformanceLevel.Fragment,
			CloseInput = true
		};

		// Token: 0x04000E57 RID: 3671
		private static MethodInfo s_createSqlReaderMethodInfo;
	}
}
