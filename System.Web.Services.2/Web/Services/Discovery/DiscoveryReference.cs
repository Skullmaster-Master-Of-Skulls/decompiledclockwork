using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Web.Services.Diagnostics;
using System.Xml.Serialization;

namespace System.Web.Services.Discovery
{
	/// <summary>The base class for discoverable references using XML Web services discovery.</summary>
	// Token: 0x020000B4 RID: 180
	public abstract class DiscoveryReference
	{
		/// <summary>Gets or sets the instance of <see cref="T:System.Web.Services.Discovery.DiscoveryClientProtocol" /> used in a discovery process.</summary>
		/// <returns>An instance of <see cref="T:System.Web.Services.Discovery.DiscoveryClientProtocol" /> used in a discovery process </returns>
		// Token: 0x170001AF RID: 431
		// (get) Token: 0x0600065B RID: 1627 RVA: 0x00034D38 File Offset: 0x00032F38
		// (set) Token: 0x0600065C RID: 1628 RVA: 0x00034D40 File Offset: 0x00032F40
		[XmlIgnore]
		public DiscoveryClientProtocol ClientProtocol
		{
			get
			{
				return this.clientProtocol;
			}
			set
			{
				this.clientProtocol = value;
			}
		}

		/// <summary>Gets the name of the default file to use when saving the referenced discovery document, XSD schema, or Service Description.</summary>
		/// <returns>Name of the default file to use when saving the referenced document.</returns>
		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x0600065D RID: 1629 RVA: 0x00034D49 File Offset: 0x00032F49
		[XmlIgnore]
		public virtual string DefaultFilename
		{
			get
			{
				return DiscoveryReference.FilenameFromUrl(this.Url);
			}
		}

		/// <summary>When overridden in a derived class, writes the document to a <see cref="T:System.IO.Stream" />.</summary>
		/// <param name="document">The document to write into a <see cref="T:System.IO.Stream" />. </param>
		/// <param name="stream">The <see cref="T:System.IO.Stream" /> into which the <paramref name="document" /> is written. </param>
		// Token: 0x0600065E RID: 1630
		public abstract void WriteDocument(object document, Stream stream);

		/// <summary>Reads the passed <see cref="T:System.IO.Stream" /> and returns an instance of the class representing the type of referenced document.</summary>
		/// <param name="stream">
		///       <see cref="T:System.IO.Stream" /> containing the reference document. </param>
		/// <returns>An <see cref="T:System.Object" /> with an underlying type matching the type of referenced document.</returns>
		// Token: 0x0600065F RID: 1631
		public abstract object ReadDocument(Stream stream);

		/// <summary>Gets or sets the URL of the referenced document.</summary>
		/// <returns>The URL of the referenced document.</returns>
		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000660 RID: 1632
		// (set) Token: 0x06000661 RID: 1633
		[XmlIgnore]
		public abstract string Url { get; set; }

		// Token: 0x06000662 RID: 1634 RVA: 0x0000722D File Offset: 0x0000542D
		internal virtual void LoadExternals(Hashtable loadedExternals)
		{
		}

		/// <summary>Returns a file name based on the passed URL.</summary>
		/// <param name="url">The URL on which the name of the file is based. </param>
		/// <returns>Name of the file based on the passed URL.</returns>
		// Token: 0x06000663 RID: 1635 RVA: 0x00034D58 File Offset: 0x00032F58
		public static string FilenameFromUrl(string url)
		{
			int num = url.LastIndexOf('/', url.Length - 1);
			if (num >= 0)
			{
				url = url.Substring(num + 1);
			}
			int num2 = url.IndexOf('.');
			if (num2 >= 0)
			{
				url = url.Substring(0, num2);
			}
			int num3 = url.IndexOf('?');
			if (num3 >= 0)
			{
				url = url.Substring(0, num3);
			}
			if (url == null || url.Length == 0)
			{
				return "item";
			}
			return DiscoveryReference.MakeValidFilename(url);
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x00034DCC File Offset: 0x00032FCC
		private static bool FindChar(char ch, char[] chars)
		{
			for (int i = 0; i < chars.Length; i++)
			{
				if (ch == chars[i])
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x00034DF0 File Offset: 0x00032FF0
		internal static string MakeValidFilename(string filename)
		{
			if (filename == null)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder(filename.Length);
			foreach (char c in filename)
			{
				if (!DiscoveryReference.FindChar(c, Path.InvalidPathChars))
				{
					stringBuilder.Append(c);
				}
			}
			string text = stringBuilder.ToString();
			if (text.Length == 0)
			{
				text = "item";
			}
			return Path.GetFileName(text);
		}

		/// <summary>Downloads the referenced document at <see cref="P:System.Web.Services.Discovery.DiscoveryReference.Url" /> to resolve whether the referenced document is valid.</summary>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Web.Services.Discovery.DiscoveryReference.ClientProtocol" /> property is <see langword="null" />. </exception>
		// Token: 0x06000666 RID: 1638 RVA: 0x00034E58 File Offset: 0x00033058
		public void Resolve()
		{
			if (this.ClientProtocol == null)
			{
				throw new InvalidOperationException(Res.GetString("WebResolveMissingClientProtocol"));
			}
			if (this.ClientProtocol.Documents[this.Url] != null)
			{
				return;
			}
			if (this.ClientProtocol.InlinedSchemas[this.Url] != null)
			{
				return;
			}
			string url = this.Url;
			string url2 = this.Url;
			string text = null;
			Stream stream = this.ClientProtocol.Download(ref url, ref text);
			if (this.ClientProtocol.Documents[url] != null)
			{
				this.Url = url;
				return;
			}
			try
			{
				this.Url = url;
				this.Resolve(text, stream);
			}
			catch
			{
				this.Url = url2;
				throw;
			}
			finally
			{
				stream.Close();
			}
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x00034F2C File Offset: 0x0003312C
		internal Exception AttemptResolve(string contentType, Stream stream)
		{
			Exception ex;
			try
			{
				this.Resolve(contentType, stream);
				ex = null;
			}
			catch (Exception ex2)
			{
				if (ex2 is ThreadAbortException || ex2 is StackOverflowException || ex2 is OutOfMemoryException)
				{
					throw;
				}
				if (Tracing.On)
				{
					Tracing.ExceptionCatch(TraceEventType.Warning, this, "AttemptResolve", ex2);
				}
				ex = ex2;
			}
			return ex;
		}

		/// <summary>Resolves whether the referenced document is valid.</summary>
		/// <param name="contentType">The MIME type of <paramref name="stream" />. </param>
		/// <param name="stream">The <see cref="T:System.IO.Stream" /> containing the referenced document. </param>
		// Token: 0x06000668 RID: 1640
		protected internal abstract void Resolve(string contentType, Stream stream);

		// Token: 0x06000669 RID: 1641 RVA: 0x00034F8C File Offset: 0x0003318C
		internal static string UriToString(string baseUrl, string relUrl)
		{
			return new Uri(new Uri(baseUrl), relUrl).GetComponents(UriComponents.AbsoluteUri, UriFormat.SafeUnescaped);
		}

		// Token: 0x0400048B RID: 1163
		private DiscoveryClientProtocol clientProtocol;
	}
}
