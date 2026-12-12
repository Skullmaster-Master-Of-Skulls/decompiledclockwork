using System;
using System.Threading.Tasks;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x020000C9 RID: 201
	internal class XmlAsyncCheckWriter : XmlWriter
	{
		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000761 RID: 1889 RVA: 0x00018961 File Offset: 0x00016B61
		internal XmlWriter CoreWriter
		{
			get
			{
				return this.coreWriter;
			}
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00018969 File Offset: 0x00016B69
		public XmlAsyncCheckWriter(XmlWriter writer)
		{
			this.coreWriter = writer;
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x00018983 File Offset: 0x00016B83
		private void CheckAsync()
		{
			if (!this.lastTask.IsCompleted)
			{
				throw new InvalidOperationException(Res.GetString("Xml_AsyncIsRunningException"));
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000764 RID: 1892 RVA: 0x000189A4 File Offset: 0x00016BA4
		public override XmlWriterSettings Settings
		{
			get
			{
				XmlWriterSettings xmlWriterSettings = this.coreWriter.Settings;
				if (xmlWriterSettings != null)
				{
					xmlWriterSettings = xmlWriterSettings.Clone();
				}
				else
				{
					xmlWriterSettings = new XmlWriterSettings();
				}
				xmlWriterSettings.Async = true;
				xmlWriterSettings.ReadOnly = true;
				return xmlWriterSettings;
			}
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x000189DE File Offset: 0x00016BDE
		public override void WriteStartDocument()
		{
			this.CheckAsync();
			this.coreWriter.WriteStartDocument();
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x000189F1 File Offset: 0x00016BF1
		public override void WriteStartDocument(bool standalone)
		{
			this.CheckAsync();
			this.coreWriter.WriteStartDocument(standalone);
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x00018A05 File Offset: 0x00016C05
		public override void WriteEndDocument()
		{
			this.CheckAsync();
			this.coreWriter.WriteEndDocument();
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x00018A18 File Offset: 0x00016C18
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			this.CheckAsync();
			this.coreWriter.WriteDocType(name, pubid, sysid, subset);
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x00018A30 File Offset: 0x00016C30
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			this.CheckAsync();
			this.coreWriter.WriteStartElement(prefix, localName, ns);
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x00018A46 File Offset: 0x00016C46
		public override void WriteEndElement()
		{
			this.CheckAsync();
			this.coreWriter.WriteEndElement();
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x00018A59 File Offset: 0x00016C59
		public override void WriteFullEndElement()
		{
			this.CheckAsync();
			this.coreWriter.WriteFullEndElement();
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x00018A6C File Offset: 0x00016C6C
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			this.CheckAsync();
			this.coreWriter.WriteStartAttribute(prefix, localName, ns);
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x00018A82 File Offset: 0x00016C82
		public override void WriteEndAttribute()
		{
			this.CheckAsync();
			this.coreWriter.WriteEndAttribute();
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x00018A95 File Offset: 0x00016C95
		public override void WriteCData(string text)
		{
			this.CheckAsync();
			this.coreWriter.WriteCData(text);
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x00018AA9 File Offset: 0x00016CA9
		public override void WriteComment(string text)
		{
			this.CheckAsync();
			this.coreWriter.WriteComment(text);
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x00018ABD File Offset: 0x00016CBD
		public override void WriteProcessingInstruction(string name, string text)
		{
			this.CheckAsync();
			this.coreWriter.WriteProcessingInstruction(name, text);
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x00018AD2 File Offset: 0x00016CD2
		public override void WriteEntityRef(string name)
		{
			this.CheckAsync();
			this.coreWriter.WriteEntityRef(name);
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x00018AE6 File Offset: 0x00016CE6
		public override void WriteCharEntity(char ch)
		{
			this.CheckAsync();
			this.coreWriter.WriteCharEntity(ch);
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x00018AFA File Offset: 0x00016CFA
		public override void WriteWhitespace(string ws)
		{
			this.CheckAsync();
			this.coreWriter.WriteWhitespace(ws);
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x00018B0E File Offset: 0x00016D0E
		public override void WriteString(string text)
		{
			this.CheckAsync();
			this.coreWriter.WriteString(text);
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x00018B22 File Offset: 0x00016D22
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			this.CheckAsync();
			this.coreWriter.WriteSurrogateCharEntity(lowChar, highChar);
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x00018B37 File Offset: 0x00016D37
		public override void WriteChars(char[] buffer, int index, int count)
		{
			this.CheckAsync();
			this.coreWriter.WriteChars(buffer, index, count);
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x00018B4D File Offset: 0x00016D4D
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			this.CheckAsync();
			this.coreWriter.WriteRaw(buffer, index, count);
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x00018B63 File Offset: 0x00016D63
		public override void WriteRaw(string data)
		{
			this.CheckAsync();
			this.coreWriter.WriteRaw(data);
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x00018B77 File Offset: 0x00016D77
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
			this.CheckAsync();
			this.coreWriter.WriteBase64(buffer, index, count);
		}

		// Token: 0x0600077A RID: 1914 RVA: 0x00018B8D File Offset: 0x00016D8D
		public override void WriteBinHex(byte[] buffer, int index, int count)
		{
			this.CheckAsync();
			this.coreWriter.WriteBinHex(buffer, index, count);
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x0600077B RID: 1915 RVA: 0x00018BA3 File Offset: 0x00016DA3
		public override WriteState WriteState
		{
			get
			{
				this.CheckAsync();
				return this.coreWriter.WriteState;
			}
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x00018BB6 File Offset: 0x00016DB6
		public override void Close()
		{
			this.CheckAsync();
			this.coreWriter.Close();
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x00018BC9 File Offset: 0x00016DC9
		public override void Flush()
		{
			this.CheckAsync();
			this.coreWriter.Flush();
		}

		// Token: 0x0600077E RID: 1918 RVA: 0x00018BDC File Offset: 0x00016DDC
		public override string LookupPrefix(string ns)
		{
			this.CheckAsync();
			return this.coreWriter.LookupPrefix(ns);
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x0600077F RID: 1919 RVA: 0x00018BF0 File Offset: 0x00016DF0
		public override XmlSpace XmlSpace
		{
			get
			{
				this.CheckAsync();
				return this.coreWriter.XmlSpace;
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000780 RID: 1920 RVA: 0x00018C03 File Offset: 0x00016E03
		public override string XmlLang
		{
			get
			{
				this.CheckAsync();
				return this.coreWriter.XmlLang;
			}
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x00018C16 File Offset: 0x00016E16
		public override void WriteNmToken(string name)
		{
			this.CheckAsync();
			this.coreWriter.WriteNmToken(name);
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x00018C2A File Offset: 0x00016E2A
		public override void WriteName(string name)
		{
			this.CheckAsync();
			this.coreWriter.WriteName(name);
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x00018C3E File Offset: 0x00016E3E
		public override void WriteQualifiedName(string localName, string ns)
		{
			this.CheckAsync();
			this.coreWriter.WriteQualifiedName(localName, ns);
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x00018C53 File Offset: 0x00016E53
		public override void WriteValue(object value)
		{
			this.CheckAsync();
			this.coreWriter.WriteValue(value);
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x00018C67 File Offset: 0x00016E67
		public override void WriteValue(string value)
		{
			this.CheckAsync();
			this.coreWriter.WriteValue(value);
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x00018C7B File Offset: 0x00016E7B
		public override void WriteValue(bool value)
		{
			this.CheckAsync();
			this.coreWriter.WriteValue(value);
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x00018C8F File Offset: 0x00016E8F
		public override void WriteValue(DateTime value)
		{
			this.CheckAsync();
			this.coreWriter.WriteValue(value);
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x00018CA3 File Offset: 0x00016EA3
		public override void WriteValue(DateTimeOffset value)
		{
			this.CheckAsync();
			this.coreWriter.WriteValue(value);
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x00018CB7 File Offset: 0x00016EB7
		public override void WriteValue(double value)
		{
			this.CheckAsync();
			this.coreWriter.WriteValue(value);
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x00018CCB File Offset: 0x00016ECB
		public override void WriteValue(float value)
		{
			this.CheckAsync();
			this.coreWriter.WriteValue(value);
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x00018CDF File Offset: 0x00016EDF
		public override void WriteValue(decimal value)
		{
			this.CheckAsync();
			this.coreWriter.WriteValue(value);
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x00018CF3 File Offset: 0x00016EF3
		public override void WriteValue(int value)
		{
			this.CheckAsync();
			this.coreWriter.WriteValue(value);
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x00018D07 File Offset: 0x00016F07
		public override void WriteValue(long value)
		{
			this.CheckAsync();
			this.coreWriter.WriteValue(value);
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x00018D1B File Offset: 0x00016F1B
		public override void WriteAttributes(XmlReader reader, bool defattr)
		{
			this.CheckAsync();
			this.coreWriter.WriteAttributes(reader, defattr);
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x00018D30 File Offset: 0x00016F30
		public override void WriteNode(XmlReader reader, bool defattr)
		{
			this.CheckAsync();
			this.coreWriter.WriteNode(reader, defattr);
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x00018D45 File Offset: 0x00016F45
		public override void WriteNode(XPathNavigator navigator, bool defattr)
		{
			this.CheckAsync();
			this.coreWriter.WriteNode(navigator, defattr);
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x00018D5A File Offset: 0x00016F5A
		protected override void Dispose(bool disposing)
		{
			this.CheckAsync();
			this.coreWriter.Dispose();
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x00018D70 File Offset: 0x00016F70
		public override Task WriteStartDocumentAsync()
		{
			this.CheckAsync();
			Task task = this.coreWriter.WriteStartDocumentAsync();
			this.lastTask = task;
			return task;
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x00018D98 File Offset: 0x00016F98
		public override Task WriteStartDocumentAsync(bool standalone)
		{
			this.CheckAsync();
			Task task = this.coreWriter.WriteStartDocumentAsync(standalone);
			this.lastTask = task;
			return task;
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x00018DC0 File Offset: 0x00016FC0
		public override Task WriteEndDocumentAsync()
		{
			this.CheckAsync();
			Task task = this.coreWriter.WriteEndDocumentAsync();
			this.lastTask = task;
			return task;
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x00018DE8 File Offset: 0x00016FE8
		public override Task WriteDocTypeAsync(string name, string pubid, string sysid, string subset)
		{
			this.CheckAsync();
			Task task = this.coreWriter.WriteDocTypeAsync(name, pubid, sysid, subset);
			this.lastTask = task;
			return task;
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x00018E14 File Offset: 0x00017014
		public override Task WriteStartElementAsync(string prefix, string localName, string ns)
		{
			this.CheckAsync();
			Task task = this.coreWriter.WriteStartElementAsync(prefix, localName, ns);
			this.lastTask = task;
			return task;
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x00018E40 File Offset: 0x00017040
		public override Task WriteEndElementAsync()
		{
			this.CheckAsync();
			Task task = this.coreWriter.WriteEndElementAsync();
			this.lastTask = task;
			return task;
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x00018E68 File Offset: 0x00017068
		public override Task WriteFullEndElementAsync()
		{
			this.CheckAsync();
			Task task = this.coreWriter.WriteFullEndElementAsync();
			this.lastTask = task;
			return task;
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x00018E90 File Offset: 0x00017090
		protected internal override Task WriteStartAttributeAsync(string prefix, string localName, string ns)
		{
			this.CheckAsync();
			Task task = this.coreWriter.WriteStartAttributeAsync(prefix, localName, ns);
			this.lastTask = task;
			return task;
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x00018EBC File Offset: 0x000170BC
		protected internal override Task WriteEndAttributeAsync()
		{
			this.CheckAsync();
			Task task = this.coreWriter.WriteEndAttributeAsync();
			this.lastTask = task;
			return task;
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x00018EE4 File Offset: 0x000170E4
		public override Task WriteCDataAsync(string text)
		{
			this.CheckAsync();
			Task task = this.coreWriter.WriteCDataAsync(text);
			this.lastTask = task;
			return task;
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x00018F0C File Offset: 0x0001710C
		public override Task WriteCommentAsync(string text)
		{
			this.CheckAsync();
			Task task = this.coreWriter.WriteCommentAsync(text);
			this.lastTask = task;
			return task;
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x00018F34 File Offset: 0x00017134
		public override Task WriteProcessingInstructionAsync(string name, string text)
		{
			this.CheckAsync();
			Task task = this.coreWriter.WriteProcessingInstructionAsync(name, text);
			this.lastTask = task;
			return task;
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x00018F60 File Offset: 0x00017160
		public override Task WriteEntityRefAsync(string name)
		{
			this.CheckAsync();
			Task task = this.coreWriter.WriteEntityRefAsync(name);
			this.lastTask = task;
			return task;
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x00018F88 File Offset: 0x00017188
		public override Task WriteCharEntityAsync(char ch)
		{
			this.CheckAsync();
			Task task = this.coreWriter.WriteCharEntityAsync(ch);
			this.lastTask = task;
			return task;
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x00018FB0 File Offset: 0x000171B0
		public override Task WriteWhitespaceAsync(string ws)
		{
			this.CheckAsync();
			Task task = this.coreWriter.WriteWhitespaceAsync(ws);
			this.lastTask = task;
			return task;
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x00018FD8 File Offset: 0x000171D8
		public override Task WriteStringAsync(string text)
		{
			this.CheckAsync();
			Task task = this.coreWriter.WriteStringAsync(text);
			this.lastTask = task;
			return task;
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x00019000 File Offset: 0x00017200
		public override Task WriteSurrogateCharEntityAsync(char lowChar, char highChar)
		{
			this.CheckAsync();
			Task task = this.coreWriter.WriteSurrogateCharEntityAsync(lowChar, highChar);
			this.lastTask = task;
			return task;
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x0001902C File Offset: 0x0001722C
		public override Task WriteCharsAsync(char[] buffer, int index, int count)
		{
			this.CheckAsync();
			Task task = this.coreWriter.WriteCharsAsync(buffer, index, count);
			this.lastTask = task;
			return task;
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x00019058 File Offset: 0x00017258
		public override Task WriteRawAsync(char[] buffer, int index, int count)
		{
			this.CheckAsync();
			Task task = this.coreWriter.WriteRawAsync(buffer, index, count);
			this.lastTask = task;
			return task;
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x00019084 File Offset: 0x00017284
		public override Task WriteRawAsync(string data)
		{
			this.CheckAsync();
			Task task = this.coreWriter.WriteRawAsync(data);
			this.lastTask = task;
			return task;
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x000190AC File Offset: 0x000172AC
		public override Task WriteBase64Async(byte[] buffer, int index, int count)
		{
			this.CheckAsync();
			Task task = this.coreWriter.WriteBase64Async(buffer, index, count);
			this.lastTask = task;
			return task;
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x000190D8 File Offset: 0x000172D8
		public override Task WriteBinHexAsync(byte[] buffer, int index, int count)
		{
			this.CheckAsync();
			Task task = this.coreWriter.WriteBinHexAsync(buffer, index, count);
			this.lastTask = task;
			return task;
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x00019104 File Offset: 0x00017304
		public override Task FlushAsync()
		{
			this.CheckAsync();
			Task task = this.coreWriter.FlushAsync();
			this.lastTask = task;
			return task;
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x0001912C File Offset: 0x0001732C
		public override Task WriteNmTokenAsync(string name)
		{
			this.CheckAsync();
			Task task = this.coreWriter.WriteNmTokenAsync(name);
			this.lastTask = task;
			return task;
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x00019154 File Offset: 0x00017354
		public override Task WriteNameAsync(string name)
		{
			this.CheckAsync();
			Task task = this.coreWriter.WriteNameAsync(name);
			this.lastTask = task;
			return task;
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x0001917C File Offset: 0x0001737C
		public override Task WriteQualifiedNameAsync(string localName, string ns)
		{
			this.CheckAsync();
			Task task = this.coreWriter.WriteQualifiedNameAsync(localName, ns);
			this.lastTask = task;
			return task;
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x000191A8 File Offset: 0x000173A8
		public override Task WriteAttributesAsync(XmlReader reader, bool defattr)
		{
			this.CheckAsync();
			Task task = this.coreWriter.WriteAttributesAsync(reader, defattr);
			this.lastTask = task;
			return task;
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x000191D4 File Offset: 0x000173D4
		public override Task WriteNodeAsync(XmlReader reader, bool defattr)
		{
			this.CheckAsync();
			Task task = this.coreWriter.WriteNodeAsync(reader, defattr);
			this.lastTask = task;
			return task;
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x00019200 File Offset: 0x00017400
		public override Task WriteNodeAsync(XPathNavigator navigator, bool defattr)
		{
			this.CheckAsync();
			Task task = this.coreWriter.WriteNodeAsync(navigator, defattr);
			this.lastTask = task;
			return task;
		}

		// Token: 0x040002E0 RID: 736
		private readonly XmlWriter coreWriter;

		// Token: 0x040002E1 RID: 737
		private Task lastTask = AsyncHelper.DoneTask;
	}
}
