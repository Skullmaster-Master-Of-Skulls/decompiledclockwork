using System;
using System.Threading.Tasks;
using System.Xml.Schema;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x020000D2 RID: 210
	internal abstract class XmlRawWriter : XmlWriter
	{
		// Token: 0x06000911 RID: 2321 RVA: 0x00020453 File Offset: 0x0001E653
		public override void WriteStartDocument()
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x00020464 File Offset: 0x0001E664
		public override void WriteStartDocument(bool standalone)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x00020475 File Offset: 0x0001E675
		public override void WriteEndDocument()
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x00020486 File Offset: 0x0001E686
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x00020488 File Offset: 0x0001E688
		public override void WriteEndElement()
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x06000916 RID: 2326 RVA: 0x00020499 File Offset: 0x0001E699
		public override void WriteFullEndElement()
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x000204AA File Offset: 0x0001E6AA
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
			if (this.base64Encoder == null)
			{
				this.base64Encoder = new XmlRawWriterBase64Encoder(this);
			}
			this.base64Encoder.Encode(buffer, index, count);
		}

		// Token: 0x06000918 RID: 2328 RVA: 0x000204CE File Offset: 0x0001E6CE
		public override string LookupPrefix(string ns)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000919 RID: 2329 RVA: 0x000204DF File Offset: 0x0001E6DF
		public override WriteState WriteState
		{
			get
			{
				throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x0600091A RID: 2330 RVA: 0x000204F0 File Offset: 0x0001E6F0
		public override XmlSpace XmlSpace
		{
			get
			{
				throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x0600091B RID: 2331 RVA: 0x00020501 File Offset: 0x0001E701
		public override string XmlLang
		{
			get
			{
				throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
			}
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x00020512 File Offset: 0x0001E712
		public override void WriteNmToken(string name)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x00020523 File Offset: 0x0001E723
		public override void WriteName(string name)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x00020534 File Offset: 0x0001E734
		public override void WriteQualifiedName(string localName, string ns)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x00020545 File Offset: 0x0001E745
		public override void WriteCData(string text)
		{
			this.WriteString(text);
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x0002054E File Offset: 0x0001E74E
		public override void WriteCharEntity(char ch)
		{
			this.WriteString(new string(new char[] { ch }));
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x00020565 File Offset: 0x0001E765
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			this.WriteString(new string(new char[] { lowChar, highChar }));
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x00020580 File Offset: 0x0001E780
		public override void WriteWhitespace(string ws)
		{
			this.WriteString(ws);
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x00020589 File Offset: 0x0001E789
		public override void WriteChars(char[] buffer, int index, int count)
		{
			this.WriteString(new string(buffer, index, count));
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x00020599 File Offset: 0x0001E799
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			this.WriteString(new string(buffer, index, count));
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x000205A9 File Offset: 0x0001E7A9
		public override void WriteRaw(string data)
		{
			this.WriteString(data);
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x000205B2 File Offset: 0x0001E7B2
		public override void WriteValue(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.WriteString(XmlUntypedConverter.Untyped.ToString(value, this.resolver));
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x000205D9 File Offset: 0x0001E7D9
		public override void WriteValue(string value)
		{
			this.WriteString(value);
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x000205E2 File Offset: 0x0001E7E2
		public override void WriteValue(DateTimeOffset value)
		{
			this.WriteString(XmlConvert.ToString(value));
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x000205F0 File Offset: 0x0001E7F0
		public override void WriteAttributes(XmlReader reader, bool defattr)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x00020601 File Offset: 0x0001E801
		public override void WriteNode(XmlReader reader, bool defattr)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x00020612 File Offset: 0x0001E812
		public override void WriteNode(XPathNavigator navigator, bool defattr)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x0600092C RID: 2348 RVA: 0x00020623 File Offset: 0x0001E823
		// (set) Token: 0x0600092D RID: 2349 RVA: 0x0002062B File Offset: 0x0001E82B
		internal virtual IXmlNamespaceResolver NamespaceResolver
		{
			get
			{
				return this.resolver;
			}
			set
			{
				this.resolver = value;
			}
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x00020634 File Offset: 0x0001E834
		internal virtual void WriteXmlDeclaration(XmlStandalone standalone)
		{
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x00020636 File Offset: 0x0001E836
		internal virtual void WriteXmlDeclaration(string xmldecl)
		{
		}

		// Token: 0x06000930 RID: 2352
		internal abstract void StartElementContent();

		// Token: 0x06000931 RID: 2353 RVA: 0x00020638 File Offset: 0x0001E838
		internal virtual void OnRootElement(ConformanceLevel conformanceLevel)
		{
		}

		// Token: 0x06000932 RID: 2354
		internal abstract void WriteEndElement(string prefix, string localName, string ns);

		// Token: 0x06000933 RID: 2355 RVA: 0x0002063A File Offset: 0x0001E83A
		internal virtual void WriteFullEndElement(string prefix, string localName, string ns)
		{
			this.WriteEndElement(prefix, localName, ns);
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x00020645 File Offset: 0x0001E845
		internal virtual void WriteQualifiedName(string prefix, string localName, string ns)
		{
			if (prefix.Length != 0)
			{
				this.WriteString(prefix);
				this.WriteString(":");
			}
			this.WriteString(localName);
		}

		// Token: 0x06000935 RID: 2357
		internal abstract void WriteNamespaceDeclaration(string prefix, string ns);

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000936 RID: 2358 RVA: 0x00020668 File Offset: 0x0001E868
		internal virtual bool SupportsNamespaceDeclarationInChunks
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x0002066B File Offset: 0x0001E86B
		internal virtual void WriteStartNamespaceDeclaration(string prefix)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x00020672 File Offset: 0x0001E872
		internal virtual void WriteEndNamespaceDeclaration()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x00020679 File Offset: 0x0001E879
		internal virtual void WriteEndBase64()
		{
			this.base64Encoder.Flush();
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x00020686 File Offset: 0x0001E886
		internal virtual void Close(WriteState currentState)
		{
			this.Close();
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x0002068E File Offset: 0x0001E88E
		public override Task WriteStartDocumentAsync()
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x0002069F File Offset: 0x0001E89F
		public override Task WriteStartDocumentAsync(bool standalone)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x000206B0 File Offset: 0x0001E8B0
		public override Task WriteEndDocumentAsync()
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x000206C1 File Offset: 0x0001E8C1
		public override Task WriteDocTypeAsync(string name, string pubid, string sysid, string subset)
		{
			return AsyncHelper.DoneTask;
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x000206C8 File Offset: 0x0001E8C8
		public override Task WriteEndElementAsync()
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x000206D9 File Offset: 0x0001E8D9
		public override Task WriteFullEndElementAsync()
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x000206EA File Offset: 0x0001E8EA
		public override Task WriteBase64Async(byte[] buffer, int index, int count)
		{
			if (this.base64Encoder == null)
			{
				this.base64Encoder = new XmlRawWriterBase64Encoder(this);
			}
			return this.base64Encoder.EncodeAsync(buffer, index, count);
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x0002070E File Offset: 0x0001E90E
		public override Task WriteNmTokenAsync(string name)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x0002071F File Offset: 0x0001E91F
		public override Task WriteNameAsync(string name)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x00020730 File Offset: 0x0001E930
		public override Task WriteQualifiedNameAsync(string localName, string ns)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x00020741 File Offset: 0x0001E941
		public override Task WriteCDataAsync(string text)
		{
			return this.WriteStringAsync(text);
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x0002074A File Offset: 0x0001E94A
		public override Task WriteCharEntityAsync(char ch)
		{
			return this.WriteStringAsync(new string(new char[] { ch }));
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x00020761 File Offset: 0x0001E961
		public override Task WriteSurrogateCharEntityAsync(char lowChar, char highChar)
		{
			return this.WriteStringAsync(new string(new char[] { lowChar, highChar }));
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x0002077C File Offset: 0x0001E97C
		public override Task WriteWhitespaceAsync(string ws)
		{
			return this.WriteStringAsync(ws);
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x00020785 File Offset: 0x0001E985
		public override Task WriteCharsAsync(char[] buffer, int index, int count)
		{
			return this.WriteStringAsync(new string(buffer, index, count));
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x00020795 File Offset: 0x0001E995
		public override Task WriteRawAsync(char[] buffer, int index, int count)
		{
			return this.WriteStringAsync(new string(buffer, index, count));
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x000207A5 File Offset: 0x0001E9A5
		public override Task WriteRawAsync(string data)
		{
			return this.WriteStringAsync(data);
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x000207AE File Offset: 0x0001E9AE
		public override Task WriteAttributesAsync(XmlReader reader, bool defattr)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x000207BF File Offset: 0x0001E9BF
		public override Task WriteNodeAsync(XmlReader reader, bool defattr)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x000207D0 File Offset: 0x0001E9D0
		public override Task WriteNodeAsync(XPathNavigator navigator, bool defattr)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x000207E1 File Offset: 0x0001E9E1
		internal virtual Task WriteXmlDeclarationAsync(XmlStandalone standalone)
		{
			return AsyncHelper.DoneTask;
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x000207E8 File Offset: 0x0001E9E8
		internal virtual Task WriteXmlDeclarationAsync(string xmldecl)
		{
			return AsyncHelper.DoneTask;
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x000207EF File Offset: 0x0001E9EF
		internal virtual Task StartElementContentAsync()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x000207F6 File Offset: 0x0001E9F6
		internal virtual Task WriteEndElementAsync(string prefix, string localName, string ns)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x000207FD File Offset: 0x0001E9FD
		internal virtual Task WriteFullEndElementAsync(string prefix, string localName, string ns)
		{
			return this.WriteEndElementAsync(prefix, localName, ns);
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x00020808 File Offset: 0x0001EA08
		internal virtual async Task WriteQualifiedNameAsync(string prefix, string localName, string ns)
		{
			if (prefix.Length != 0)
			{
				await this.WriteStringAsync(prefix).ConfigureAwait(false);
				await this.WriteStringAsync(":").ConfigureAwait(false);
			}
			await this.WriteStringAsync(localName).ConfigureAwait(false);
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x0002085B File Offset: 0x0001EA5B
		internal virtual Task WriteNamespaceDeclarationAsync(string prefix, string ns)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x00020862 File Offset: 0x0001EA62
		internal virtual Task WriteStartNamespaceDeclarationAsync(string prefix)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x00020869 File Offset: 0x0001EA69
		internal virtual Task WriteEndNamespaceDeclarationAsync()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x00020870 File Offset: 0x0001EA70
		internal virtual Task WriteEndBase64Async()
		{
			return this.base64Encoder.FlushAsync();
		}

		// Token: 0x04000332 RID: 818
		protected XmlRawWriterBase64Encoder base64Encoder;

		// Token: 0x04000333 RID: 819
		protected IXmlNamespaceResolver resolver;
	}
}
