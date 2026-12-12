using System;
using System.Collections;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web.Services.Configuration;
using System.Web.Services.Diagnostics;
using System.Web.Services.Protocols;
using System.Xml.Serialization;

namespace System.Web.Services.Discovery
{
	/// <summary>Provides support for programmatically invoking XML Web services discovery.</summary>
	// Token: 0x020000A8 RID: 168
	public class DiscoveryClientProtocol : HttpWebClientProtocol
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Discovery.DiscoveryClientProtocol" /> class.</summary>
		// Token: 0x060005F3 RID: 1523 RVA: 0x0003266C File Offset: 0x0003086C
		public DiscoveryClientProtocol()
		{
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x000326AB File Offset: 0x000308AB
		internal DiscoveryClientProtocol(HttpWebClientProtocol protocol)
			: base(protocol)
		{
		}

		/// <summary>Gets information in addition to references found in the discovery document.</summary>
		/// <returns>An <see cref="T:System.Collections.IList" /> containing additional information found in the discovery document.</returns>
		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060005F5 RID: 1525 RVA: 0x000326EB File Offset: 0x000308EB
		public IList AdditionalInformation
		{
			get
			{
				return this.additionalInformation;
			}
		}

		/// <summary>Gets a collection of discovery documents.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Discovery.DiscoveryClientDocumentCollection" /> representing the collection of discovery documents found.</returns>
		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x000326F3 File Offset: 0x000308F3
		public DiscoveryClientDocumentCollection Documents
		{
			get
			{
				return this.documents;
			}
		}

		/// <summary>Gets a collection of exceptions that occurred during invocation of method from this class.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Discovery.DiscoveryExceptionDictionary" /> of exceptions.</returns>
		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060005F7 RID: 1527 RVA: 0x000326FB File Offset: 0x000308FB
		public DiscoveryExceptionDictionary Errors
		{
			get
			{
				return this.errors;
			}
		}

		/// <summary>A collection of references founds in resolved discovery documents.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Discovery.DiscoveryClientReferenceCollection" /> of references discovered.</returns>
		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x00032703 File Offset: 0x00030903
		public DiscoveryClientReferenceCollection References
		{
			get
			{
				return this.references;
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060005F9 RID: 1529 RVA: 0x0003270B File Offset: 0x0003090B
		internal Hashtable InlinedSchemas
		{
			get
			{
				return this.inlinedSchemas;
			}
		}

		/// <summary>Discovers the supplied URL to determine if it is a discovery document.</summary>
		/// <param name="url">The URL where XML Web services discovery begins. </param>
		/// <returns>A <see cref="T:System.Web.Services.Discovery.DiscoveryDocument" /> containing the results of XML Web services discovery at the supplied URL.</returns>
		/// <exception cref="T:System.Net.WebException">Accessing the supplied URL returned an HTTP status code other than <see cref="F:System.Net.HttpStatusCode.OK" />. </exception>
		/// <exception cref="T:System.InvalidOperationException">The <paramref name="url" /> parameteris a valid URL, but does not point to a valid discovery document. </exception>
		// Token: 0x060005FA RID: 1530 RVA: 0x00032714 File Offset: 0x00030914
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public DiscoveryDocument Discover(string url)
		{
			DiscoveryDocument discoveryDocument = this.Documents[url] as DiscoveryDocument;
			if (discoveryDocument != null)
			{
				return discoveryDocument;
			}
			DiscoveryDocumentReference discoveryDocumentReference = new DiscoveryDocumentReference(url);
			discoveryDocumentReference.ClientProtocol = this;
			this.References[url] = discoveryDocumentReference;
			this.Errors.Clear();
			return discoveryDocumentReference.Document;
		}

		/// <summary>Discovers the supplied URL to determine if it is a discovery document, service description or an XML Schema Definition (XSD) schema.</summary>
		/// <param name="url">The URL where XML Web services discovery begins. </param>
		/// <returns>A <see cref="T:System.Web.Services.Discovery.DiscoveryDocument" /> containing the results of XML Web services discovery at the supplied URL. If the <paramref name="url" /> parameter refers to a service description or an XSD Schema, a <see cref="T:System.Web.Services.Discovery.DiscoveryDocument" /> is created in memory for it.</returns>
		/// <exception cref="T:System.Net.WebException">Accessing the supplied URL returned an HTTP status code other than <see cref="F:System.Net.HttpStatusCode.OK" />. </exception>
		/// <exception cref="T:System.InvalidOperationException">The <paramref name="url" /> parameteris a valid URL, but does not point to a valid discovery document, service description, or XSD schema. </exception>
		// Token: 0x060005FB RID: 1531 RVA: 0x00032764 File Offset: 0x00030964
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public DiscoveryDocument DiscoverAny(string url)
		{
			Type[] discoveryReferenceTypes = WebServicesSection.Current.DiscoveryReferenceTypes;
			DiscoveryReference discoveryReference = null;
			string text = null;
			Stream stream = this.Download(ref url, ref text);
			this.Errors.Clear();
			bool flag = true;
			Exception ex = null;
			ArrayList arrayList = new ArrayList();
			foreach (Type type in discoveryReferenceTypes)
			{
				if (typeof(DiscoveryReference).IsAssignableFrom(type))
				{
					discoveryReference = (DiscoveryReference)Activator.CreateInstance(type);
					discoveryReference.Url = url;
					discoveryReference.ClientProtocol = this;
					stream.Position = 0L;
					Exception ex2 = discoveryReference.AttemptResolve(text, stream);
					if (ex2 == null)
					{
						break;
					}
					this.Errors[type.FullName] = ex2;
					discoveryReference = null;
					InvalidContentTypeException ex3 = ex2 as InvalidContentTypeException;
					if (ex3 == null || !ContentType.MatchesBase(ex3.ContentType, "text/html"))
					{
						flag = false;
					}
					InvalidDocumentContentsException ex4 = ex2 as InvalidDocumentContentsException;
					if (ex4 != null)
					{
						ex = ex2;
						break;
					}
					if (ex2.InnerException != null && ex2.InnerException.InnerException == null)
					{
						arrayList.Add(ex2.InnerException.Message);
					}
				}
			}
			if (discoveryReference == null)
			{
				if (ex != null)
				{
					StringBuilder stringBuilder = new StringBuilder(Res.GetString("TheDocumentWasUnderstoodButContainsErrors"));
					while (ex != null)
					{
						stringBuilder.Append("\n  - ").Append(ex.Message);
						ex = ex.InnerException;
					}
					throw new InvalidOperationException(stringBuilder.ToString());
				}
				if (flag)
				{
					throw new InvalidOperationException(Res.GetString("TheHTMLDocumentDoesNotContainDiscoveryInformation"));
				}
				bool flag2 = arrayList.Count == this.Errors.Count && this.Errors.Count > 0;
				int num = 1;
				while (flag2 && num < arrayList.Count)
				{
					if ((string)arrayList[num - 1] != (string)arrayList[num])
					{
						flag2 = false;
					}
					num++;
				}
				if (flag2)
				{
					throw new InvalidOperationException(Res.GetString("TheDocumentWasNotRecognizedAsAKnownDocumentType", new object[] { arrayList[0] }));
				}
				StringBuilder stringBuilder2 = new StringBuilder(Res.GetString("WebMissingResource", new object[] { url }));
				foreach (object obj in this.Errors)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					Exception ex5 = (Exception)dictionaryEntry.Value;
					string text2 = (string)dictionaryEntry.Key;
					if (string.Compare(text2, typeof(ContractReference).FullName, StringComparison.Ordinal) == 0)
					{
						text2 = Res.GetString("WebContractReferenceName");
					}
					else if (string.Compare(text2, typeof(SchemaReference).FullName, StringComparison.Ordinal) == 0)
					{
						text2 = Res.GetString("WebShemaReferenceName");
					}
					else if (string.Compare(text2, typeof(DiscoveryDocumentReference).FullName, StringComparison.Ordinal) == 0)
					{
						text2 = Res.GetString("WebDiscoveryDocumentReferenceName");
					}
					stringBuilder2.Append("\n- ").Append(Res.GetString("WebDiscoRefReport", new object[] { text2, ex5.Message }));
					while (ex5.InnerException != null)
					{
						stringBuilder2.Append("\n  - ").Append(ex5.InnerException.Message);
						ex5 = ex5.InnerException;
					}
				}
				throw new InvalidOperationException(stringBuilder2.ToString());
			}
			else
			{
				if (discoveryReference is DiscoveryDocumentReference)
				{
					return ((DiscoveryDocumentReference)discoveryReference).Document;
				}
				this.References[discoveryReference.Url] = discoveryReference;
				return new DiscoveryDocument
				{
					References = { discoveryReference }
				};
			}
		}

		/// <summary>Downloads the discovery document at the supplied URL into a <see cref="T:System.IO.Stream" /> object.</summary>
		/// <param name="url">The URL of the discovery document to download. </param>
		/// <returns>A <see cref="T:System.IO.Stream" /> containing the document at the supplied URL.</returns>
		/// <exception cref="T:System.Net.WebException">The download from the supplied URL returned an HTTP status code other than <see cref="F:System.Net.HttpStatusCode.OK" />. </exception>
		// Token: 0x060005FC RID: 1532 RVA: 0x00032B30 File Offset: 0x00030D30
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public Stream Download(ref string url)
		{
			string text = null;
			return this.Download(ref url, ref text);
		}

		/// <summary>Downloads the discovery document at the supplied URL into a <see cref="T:System.IO.Stream" /> object, setting the <paramref name="contentType" /> parameter to the MIME encoding of the discovery document.</summary>
		/// <param name="url">The URL of the discovery document to download. </param>
		/// <param name="contentType">The MIME encoding of the downloaded discovery document. </param>
		/// <returns>A <see cref="T:System.IO.Stream" /> containing the document at the supplied URL.</returns>
		/// <exception cref="T:System.Net.WebException">The download from the supplied URL returned an HTTP status code other than <see cref="F:System.Net.HttpStatusCode.OK" />. </exception>
		// Token: 0x060005FD RID: 1533 RVA: 0x00032B48 File Offset: 0x00030D48
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public Stream Download(ref string url, ref string contentType)
		{
			WebRequest webRequest = this.GetWebRequest(new Uri(url));
			webRequest.Method = "GET";
			WebResponse webResponse = null;
			try
			{
				webResponse = this.GetWebResponse(webRequest);
			}
			catch (Exception ex)
			{
				if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
				{
					throw;
				}
				throw new WebException(Res.GetString("ThereWasAnErrorDownloading0", new object[] { url }), ex);
			}
			HttpWebResponse httpWebResponse = webResponse as HttpWebResponse;
			if (httpWebResponse != null && httpWebResponse.StatusCode != HttpStatusCode.OK)
			{
				string text = RequestResponseUtils.CreateResponseExceptionString(httpWebResponse);
				throw new WebException(Res.GetString("ThereWasAnErrorDownloading0", new object[] { url }), new WebException(text, null, WebExceptionStatus.ProtocolError, webResponse));
			}
			Stream responseStream = webResponse.GetResponseStream();
			Stream stream;
			try
			{
				url = webResponse.ResponseUri.ToString();
				contentType = webResponse.ContentType;
				if (webResponse.ResponseUri.Scheme == Uri.UriSchemeFtp || webResponse.ResponseUri.Scheme == Uri.UriSchemeFile)
				{
					int num = webResponse.ResponseUri.AbsolutePath.LastIndexOf('.');
					if (num != -1)
					{
						string text2 = webResponse.ResponseUri.AbsolutePath.Substring(num + 1).ToLower(CultureInfo.InvariantCulture);
						if (text2 == "xml" || text2 == "wsdl" || text2 == "xsd" || text2 == "disco")
						{
							contentType = "text/xml";
						}
					}
				}
				stream = RequestResponseUtils.StreamToMemoryStream(responseStream);
			}
			finally
			{
				responseStream.Close();
			}
			return stream;
		}

		/// <summary>Instructs the <see cref="T:System.Web.Services.Discovery.DiscoveryClientProtocol" /> object to load any external references.</summary>
		// Token: 0x060005FE RID: 1534 RVA: 0x0000722D File Offset: 0x0000542D
		[Obsolete("This method will be removed from a future version. The method call is no longer required for resource discovery", false)]
		[ComVisible(false)]
		public void LoadExternals()
		{
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x00032CEC File Offset: 0x00030EEC
		internal void FixupReferences()
		{
			foreach (object obj in this.References.Values)
			{
				DiscoveryReference discoveryReference = (DiscoveryReference)obj;
				discoveryReference.LoadExternals(this.InlinedSchemas);
			}
			foreach (object obj2 in this.InlinedSchemas.Keys)
			{
				string text = (string)obj2;
				this.Documents.Remove(text);
			}
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x00032DA4 File Offset: 0x00030FA4
		private static bool IsFilenameInUse(Hashtable filenames, string path)
		{
			return filenames[path.ToLower(CultureInfo.InvariantCulture)] != null;
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x00032DBA File Offset: 0x00030FBA
		private static void AddFilename(Hashtable filenames, string path)
		{
			filenames.Add(path.ToLower(CultureInfo.InvariantCulture), path);
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x00032DD0 File Offset: 0x00030FD0
		private static string GetUniqueFilename(Hashtable filenames, string path)
		{
			if (DiscoveryClientProtocol.IsFilenameInUse(filenames, path))
			{
				string extension = Path.GetExtension(path);
				string text = path.Substring(0, path.Length - extension.Length);
				int num = 0;
				do
				{
					path = text + num.ToString(CultureInfo.InvariantCulture) + extension;
					num++;
				}
				while (DiscoveryClientProtocol.IsFilenameInUse(filenames, path));
			}
			DiscoveryClientProtocol.AddFilename(filenames, path);
			return path;
		}

		/// <summary>Reads in a file containing a map of saved discovery documents populating the <see cref="P:System.Web.Services.Discovery.DiscoveryClientProtocol.Documents" /> and <see cref="P:System.Web.Services.Discovery.DiscoveryClientProtocol.References" /> properties, with discovery documents, XML Schema Definition (XSD) schemas, and service descriptions referenced in the file.</summary>
		/// <param name="topLevelFilename">Name of file to read in, containing the map of saved discovery documents. </param>
		/// <returns>A <see cref="T:System.Web.Services.Discovery.DiscoveryClientResultCollection" /> containing the results found in the file with the map of saved discovery documents. The file format is a <see cref="T:System.Web.Services.Discovery.DiscoveryClientProtocol.DiscoveryClientResultsFile" /> class serialized into XML; however, one would typically create the file using only the <see cref="M:System.Web.Services.Discovery.DiscoveryClientProtocol.WriteAll(System.String,System.String)" /> method or Disco.exe.</returns>
		// Token: 0x06000603 RID: 1539 RVA: 0x00032E30 File Offset: 0x00031030
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public DiscoveryClientResultCollection ReadAll(string topLevelFilename)
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(DiscoveryClientProtocol.DiscoveryClientResultsFile));
			Stream stream = File.OpenRead(topLevelFilename);
			string directoryName = Path.GetDirectoryName(topLevelFilename);
			DiscoveryClientProtocol.DiscoveryClientResultsFile discoveryClientResultsFile = null;
			try
			{
				discoveryClientResultsFile = (DiscoveryClientProtocol.DiscoveryClientResultsFile)xmlSerializer.Deserialize(stream);
				for (int i = 0; i < discoveryClientResultsFile.Results.Count; i++)
				{
					if (discoveryClientResultsFile.Results[i] == null)
					{
						throw new InvalidOperationException(Res.GetString("WebNullRef"));
					}
					string referenceTypeName = discoveryClientResultsFile.Results[i].ReferenceTypeName;
					if (referenceTypeName == null || referenceTypeName.Length == 0)
					{
						throw new InvalidOperationException(Res.GetString("WebRefInvalidAttribute", new object[] { "referenceType" }));
					}
					DiscoveryReference discoveryReference = (DiscoveryReference)Activator.CreateInstance(Type.GetType(referenceTypeName));
					discoveryReference.ClientProtocol = this;
					string url = discoveryClientResultsFile.Results[i].Url;
					if (url == null || url.Length == 0)
					{
						throw new InvalidOperationException(Res.GetString("WebRefInvalidAttribute2", new object[]
						{
							discoveryReference.GetType().FullName,
							"url"
						}));
					}
					discoveryReference.Url = url;
					string filename = discoveryClientResultsFile.Results[i].Filename;
					if (filename == null || filename.Length == 0)
					{
						throw new InvalidOperationException(Res.GetString("WebRefInvalidAttribute2", new object[]
						{
							discoveryReference.GetType().FullName,
							"filename"
						}));
					}
					Stream stream2 = File.OpenRead(Path.Combine(directoryName, discoveryClientResultsFile.Results[i].Filename));
					try
					{
						this.Documents[discoveryReference.Url] = discoveryReference.ReadDocument(stream2);
					}
					finally
					{
						stream2.Close();
					}
					this.References[discoveryReference.Url] = discoveryReference;
				}
				this.ResolveAll();
			}
			finally
			{
				stream.Close();
			}
			return discoveryClientResultsFile.Results;
		}

		/// <summary>Resolves all references to discovery documents, XML Schema Definition (XSD) schemas, and service descriptions in the <see cref="P:System.Web.Services.Discovery.DiscoveryClientProtocol.References" /> property, as well as references found in referenced discovery documents.</summary>
		// Token: 0x06000604 RID: 1540 RVA: 0x0003304C File Offset: 0x0003124C
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public void ResolveAll()
		{
			this.Errors.Clear();
			int num = this.InlinedSchemas.Keys.Count;
			while (num != this.References.Count)
			{
				num = this.References.Count;
				DiscoveryReference[] array = new DiscoveryReference[this.References.Count];
				this.References.Values.CopyTo(array, 0);
				int i = 0;
				while (i < array.Length)
				{
					DiscoveryReference discoveryReference = array[i];
					if (discoveryReference is DiscoveryDocumentReference)
					{
						try
						{
							((DiscoveryDocumentReference)discoveryReference).ResolveAll(true);
							goto IL_0111;
						}
						catch (Exception ex)
						{
							if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
							{
								throw;
							}
							this.Errors[discoveryReference.Url] = ex;
							if (Tracing.On)
							{
								Tracing.ExceptionCatch(TraceEventType.Warning, this, "ResolveAll", ex);
							}
							goto IL_0111;
						}
						goto IL_00BE;
					}
					goto IL_00BE;
					IL_0111:
					i++;
					continue;
					IL_00BE:
					try
					{
						discoveryReference.Resolve();
					}
					catch (Exception ex2)
					{
						if (ex2 is ThreadAbortException || ex2 is StackOverflowException || ex2 is OutOfMemoryException)
						{
							throw;
						}
						this.Errors[discoveryReference.Url] = ex2;
						if (Tracing.On)
						{
							Tracing.ExceptionCatch(TraceEventType.Warning, this, "ResolveAll", ex2);
						}
					}
					goto IL_0111;
				}
			}
			this.FixupReferences();
		}

		/// <summary>Resolves all references to discovery documents, XML Schema Definition (XSD) schemas and service descriptions in <see cref="P:System.Web.Services.Discovery.DiscoveryClientProtocol.References" />, as well as references found in those discovery documents.</summary>
		// Token: 0x06000605 RID: 1541 RVA: 0x000331AC File Offset: 0x000313AC
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public void ResolveOneLevel()
		{
			this.Errors.Clear();
			DiscoveryReference[] array = new DiscoveryReference[this.References.Count];
			this.References.Values.CopyTo(array, 0);
			for (int i = 0; i < array.Length; i++)
			{
				try
				{
					array[i].Resolve();
				}
				catch (Exception ex)
				{
					if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
					{
						throw;
					}
					this.Errors[array[i].Url] = ex;
					if (Tracing.On)
					{
						Tracing.ExceptionCatch(TraceEventType.Warning, this, "ResolveOneLevel", ex);
					}
				}
			}
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x00033258 File Offset: 0x00031458
		private static string GetRelativePath(string fullPath, string relativeTo)
		{
			string text = Path.GetDirectoryName(Path.GetFullPath(relativeTo));
			string text2 = "";
			while (text.Length > 0)
			{
				if (text.Length <= fullPath.Length && string.Compare(text, fullPath.Substring(0, text.Length), StringComparison.OrdinalIgnoreCase) == 0)
				{
					text2 += fullPath.Substring(text.Length);
					if (text2.StartsWith("\\", StringComparison.Ordinal))
					{
						text2 = text2.Substring(1);
					}
					return text2;
				}
				text2 += "..\\";
				if (text.Length < 2)
				{
					break;
				}
				int num = text.LastIndexOf('\\', text.Length - 2);
				text = text.Substring(0, num + 1);
			}
			return fullPath;
		}

		/// <summary>Writes all discovery documents, XML Schema Definition (XSD) schemas, and Service Descriptions in the <see cref="P:System.Web.Services.Discovery.DiscoveryClientProtocol.Documents" /> property to the supplied directory and creates a file in that directory.</summary>
		/// <param name="directory">The directory in which to save all documents currently in the <see cref="P:System.Web.Services.Discovery.DiscoveryClientProtocol.Documents" /> property. </param>
		/// <param name="topLevelFilename">The name of the file to create or overwrite containing a map of all documents saved. </param>
		/// <returns>A <see cref="T:System.Web.Services.Discovery.DiscoveryClientResultCollection" /> containing the results of all files saved.</returns>
		// Token: 0x06000607 RID: 1543 RVA: 0x0003330C File Offset: 0x0003150C
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public DiscoveryClientResultCollection WriteAll(string directory, string topLevelFilename)
		{
			DiscoveryClientProtocol.DiscoveryClientResultsFile discoveryClientResultsFile = new DiscoveryClientProtocol.DiscoveryClientResultsFile();
			Hashtable hashtable = new Hashtable();
			string text = Path.Combine(directory, topLevelFilename);
			DictionaryEntry[] array = new DictionaryEntry[this.Documents.Count + this.InlinedSchemas.Keys.Count];
			int num = 0;
			foreach (object obj in this.Documents)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				array[num++] = dictionaryEntry;
			}
			foreach (object obj2 in this.InlinedSchemas)
			{
				DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
				array[num++] = dictionaryEntry2;
			}
			foreach (DictionaryEntry dictionaryEntry3 in array)
			{
				string text2 = (string)dictionaryEntry3.Key;
				object value = dictionaryEntry3.Value;
				if (value != null)
				{
					DiscoveryReference discoveryReference = this.References[text2];
					string text3 = ((discoveryReference == null) ? DiscoveryReference.FilenameFromUrl(base.Url) : discoveryReference.DefaultFilename);
					text3 = DiscoveryClientProtocol.GetUniqueFilename(hashtable, Path.GetFullPath(Path.Combine(directory, text3)));
					discoveryClientResultsFile.Results.Add(new DiscoveryClientResult((discoveryReference == null) ? null : discoveryReference.GetType(), text2, DiscoveryClientProtocol.GetRelativePath(text3, text)));
					Stream stream = File.Create(text3);
					try
					{
						discoveryReference.WriteDocument(value, stream);
					}
					finally
					{
						stream.Close();
					}
				}
			}
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(DiscoveryClientProtocol.DiscoveryClientResultsFile));
			Stream stream2 = File.Create(text);
			try
			{
				xmlSerializer.Serialize(new StreamWriter(stream2, new UTF8Encoding(false)), discoveryClientResultsFile);
			}
			finally
			{
				stream2.Close();
			}
			return discoveryClientResultsFile.Results;
		}

		// Token: 0x0400046C RID: 1132
		private DiscoveryClientReferenceCollection references = new DiscoveryClientReferenceCollection();

		// Token: 0x0400046D RID: 1133
		private DiscoveryClientDocumentCollection documents = new DiscoveryClientDocumentCollection();

		// Token: 0x0400046E RID: 1134
		private Hashtable inlinedSchemas = new Hashtable();

		// Token: 0x0400046F RID: 1135
		private ArrayList additionalInformation = new ArrayList();

		// Token: 0x04000470 RID: 1136
		private DiscoveryExceptionDictionary errors = new DiscoveryExceptionDictionary();

		/// <summary>Represents the root element of an XML document containing the results of all files written when the <see cref="M:System.Web.Services.Discovery.DiscoveryClientProtocol.WriteAll(System.String,System.String)" /> method is invoked.</summary>
		// Token: 0x02000146 RID: 326
		public sealed class DiscoveryClientResultsFile
		{
			/// <summary>Gets a collection of <see cref="T:System.Web.Services.Discovery.DiscoveryClientResult" /> objects.</summary>
			/// <returns>A <see cref="T:System.Web.Services.Discovery.DiscoveryClientResultCollection" /> containing the results from a <see cref="M:System.Web.Services.Discovery.DiscoveryClientProtocol.ReadAll(System.String)" /> or <see cref="M:System.Web.Services.Discovery.DiscoveryClientProtocol.WriteAll(System.String,System.String)" /> invocation.</returns>
			// Token: 0x170002C0 RID: 704
			// (get) Token: 0x06000A61 RID: 2657 RVA: 0x00045D08 File Offset: 0x00043F08
			public DiscoveryClientResultCollection Results
			{
				get
				{
					return this.results;
				}
			}

			// Token: 0x04000654 RID: 1620
			private DiscoveryClientResultCollection results = new DiscoveryClientResultCollection();
		}
	}
}
