using System;
using System.IO;
using System.Net;
using System.Reflection;
using System.Resources;
using System.Xml;
using Telerik.Web.Apoc.Configuration;
using Telerik.Web.Apoc.Extensions;
using Telerik.Web.Apoc.Fo;
using Telerik.Web.Apoc.Render;

namespace Telerik.Web.Apoc
{
	/// <summary>
	///     ApocDriver provides the client with a single interface to invoking Apoc XSL-FO.
	/// </summary>
	/// <remarks>
	///     The examples belows demonstrate several ways of invoking Apoc XSL-FO.  The 
	///     methodology is the same regardless of how Apoc is embedded in your 
	///     system (ASP.NET, WinForm, Web Service, etc).
	/// </remarks>
	/// <example>
	/// <code lang="csharp">
	/// // This example demonstrates rendering an XSL-FO file to a PDF file.
	/// ApocDriver driver = ApocDriver.Make();
	/// driver.Render(
	///     new FileStream("readme.fo", FileMode.Open), 
	///     new FileStream("readme.pdf", FileMode.Create));
	/// </code>
	/// <code lang="vb">
	/// // This example demonstrates rendering an XSL-FO file to a PDF file.
	/// Dim driver As ApocDriver = ApocDriver.Make
	/// driver.Render( _
	///     New FileStream("readme.fo", FileMode.Open), _
	///     New FileStream("readme.pdf", FileMode.Create))
	/// </code>
	/// <code lang="csharp">
	/// // This example demonstrates rendering the result of an XSLT transformation 
	/// // into a PDF file.
	/// ApocDriver driver = ApocDriver.Make();
	/// driver.Render(
	///     XslTransformer.Transform("readme.xml", "readme.xsl"),
	///     new FileStream("readme.pdf", FileMode.Create));
	/// </code>
	/// <code lang="vb">
	/// // This example demonstrates rendering the result of an XSLT transformation 
	/// // into a PDF file.
	/// Dim driver As ApocDriver = ApocDriver.Make
	/// driver.Render( _
	///     XslTransformer.Transform("readme.xml", "readme.xsl"), _
	///     New FileStream("readme.pdf", FileMode.Create))
	/// </code>
	/// <code lang="csharp">
	/// // This example demonstrates using an XmlDocument as the source of the 
	/// // XSL-FO tree.  The XmlDocument could easily be dynamically generated.
	/// XmlDocument doc = new XmlDocument()
	/// doc.Load("reader.fo");
	///
	/// ApocDriver driver = ApocDriver.Make();
	/// driver.Render(doc, new FileStream("readme.pdf", FileMode.Create));
	/// </code>
	/// <code lang="vb">
	/// // This example demonstrates using an XmlDocument as the source of the 
	/// // XSL-FO tree.  The XmlDocument could easily be dynamically generated.
	/// Dim doc As XmlDocument = New XmlDocument()
	/// doc.Load("reader.fo")
	///
	/// Dim driver As ApocDriver = ApocDriver.Make
	/// driver.Render(doc, New FileStream("readme.pdf", FileMode.Create))
	/// </code>
	/// </example>
	// Token: 0x02001370 RID: 4976
	public class ApocDriver : IDriver
	{
		/// <summary>
		///     A multicast delegate.  The error event Apoc publishes.
		/// </summary>
		/// <remarks>
		///     The method signature for this event handler should match 
		///     the following:
		///     <pre class="code"><span class="lang">
		///     void ApocError(object driver, ApocEventArgs e);
		///     </span></pre>
		///     The first parameter <i>driver</i> will be a reference to the 
		///     active ApocDriver instance.
		/// </remarks>
		/// <example>Subscribing to the 'error' event
		///     <pre class="code"><span class="lang">[C#]</span><br />
		///     {
		///     ApocDriver driver = ApocDriver.Make();
		///     driver.OnError += new ApocDriver.ApocEventHandler(ApocError);
		///     ...
		///     }
		///     </pre>
		/// </example>
		// Token: 0x140001BA RID: 442
		// (add) Token: 0x0600CFB6 RID: 53174 RVA: 0x002E0E70 File Offset: 0x002DF070
		// (remove) Token: 0x0600CFB7 RID: 53175 RVA: 0x002E0EA8 File Offset: 0x002DF0A8
		public event ApocDriver.ApocEventHandler OnError;

		/// <summary>
		///     A multicast delegate.  The warning event Apoc publishes.
		/// </summary>
		/// <remarks>
		///     The method signature for this event handler should match 
		///     the following:
		///     <pre class="code"><span class="lang">
		///     void ApocWarning(object driver, ApocEventArgs e);
		///     </span></pre>
		///     The first parameter <i>driver</i> will be a reference to the 
		///     active ApocDriver instance.
		/// </remarks>
		// Token: 0x140001BB RID: 443
		// (add) Token: 0x0600CFB8 RID: 53176 RVA: 0x002E0EE0 File Offset: 0x002DF0E0
		// (remove) Token: 0x0600CFB9 RID: 53177 RVA: 0x002E0F18 File Offset: 0x002DF118
		public event ApocDriver.ApocEventHandler OnWarning;

		/// <summary>
		///     A multicast delegate.  The info event Apoc publishes.
		/// </summary>
		/// <remarks>
		///     The method signature for this event handler should match 
		///     the following:
		///     <pre class="code"><span class="lang">
		///     void ApocInfo(object driver, ApocEventArgs e);
		///     </span></pre>
		///     The first parameter <i>driver</i> will be a reference to the 
		///     active ApocDriver instance.
		/// </remarks>
		// Token: 0x140001BC RID: 444
		// (add) Token: 0x0600CFBA RID: 53178 RVA: 0x002E0F50 File Offset: 0x002DF150
		// (remove) Token: 0x0600CFBB RID: 53179 RVA: 0x002E0F88 File Offset: 0x002DF188
		public event ApocDriver.ApocEventHandler OnInfo;

		/// <summary>
		///     Constructs a new ApocDriver and registers the newly created 
		///     driver as the active driver.
		/// </summary>
		/// <returns>An instance of ApocDriver</returns>
		// Token: 0x0600CFBC RID: 53180 RVA: 0x002E0FBD File Offset: 0x002DF1BD
		public static ApocDriver Make()
		{
			return new ApocDriver();
		}

		/// <summary>
		///     Sets the the 'baseDir' property in the Configuration class using 
		///     the value returned by Directory.GetCurrentDirectory().
		/// </summary>
		// Token: 0x0600CFBD RID: 53181 RVA: 0x002E0FC4 File Offset: 0x002DF1C4
		public ApocDriver()
		{
			this.BaseDirectory = new DirectoryInfo(Path.GetFullPath(Directory.GetCurrentDirectory()));
			ApocDriver.ActiveDriver = this;
		}

		/// <summary>
		///     Determines if the output stream should be automatically closed 
		///     upon completion of the render process.
		/// </summary>
		// Token: 0x170042C6 RID: 17094
		// (get) Token: 0x0600CFBE RID: 53182 RVA: 0x002E0FF5 File Offset: 0x002DF1F5
		// (set) Token: 0x0600CFBF RID: 53183 RVA: 0x002E0FFD File Offset: 0x002DF1FD
		public bool CloseOnExit
		{
			get
			{
				return this.closeOnExit;
			}
			set
			{
				this.closeOnExit = value;
			}
		}

		/// <summary>
		///     Gets or sets the active <see cref="T:Telerik.Web.Apoc.ApocDriver" />.
		/// </summary>
		/// <value>
		///     An instance of <see cref="T:Telerik.Web.Apoc.ApocDriver" /> created via the factory method 
		///     <see cref="M:Telerik.Web.Apoc.ApocDriver.Make" />.
		/// </value>
		// Token: 0x170042C7 RID: 17095
		// (get) Token: 0x0600CFC0 RID: 53184 RVA: 0x002E1006 File Offset: 0x002DF206
		// (set) Token: 0x0600CFC1 RID: 53185 RVA: 0x002E100D File Offset: 0x002DF20D
		public static ApocDriver ActiveDriver
		{
			get
			{
				return ApocDriver.activeDriver;
			}
			set
			{
				ApocDriver.activeDriver = value;
			}
		}

		/// <summary>
		///     Determines which rendering engine to use.
		/// </summary>
		/// <value>
		///     A value from the <see cref="T:Telerik.Web.Apoc.Render.RendererEngine" /> enumeration.
		/// </value>
		/// <remarks>
		///     The default value is 
		///     <see cref="F:Telerik.Web.Apoc.Render.RendererEngine.PDF" />.
		/// </remarks>
		// Token: 0x170042C8 RID: 17096
		// (get) Token: 0x0600CFC2 RID: 53186 RVA: 0x002E1015 File Offset: 0x002DF215
		// (set) Token: 0x0600CFC3 RID: 53187 RVA: 0x002E101D File Offset: 0x002DF21D
		public RendererEngine Renderer
		{
			get
			{
				return this.renderEngine;
			}
			set
			{
				this.renderEngine = value;
			}
		}

		/// <summary>
		///     Gets or sets the base directory used to locate external 
		///     resourcs such as images.
		/// </summary>
		/// <value>
		///     Defaults to the current working directory.
		/// </value>
		// Token: 0x170042C9 RID: 17097
		// (get) Token: 0x0600CFC4 RID: 53188 RVA: 0x002E1026 File Offset: 0x002DF226
		// (set) Token: 0x0600CFC5 RID: 53189 RVA: 0x002E1037 File Offset: 0x002DF237
		public DirectoryInfo BaseDirectory
		{
			get
			{
				return (DirectoryInfo)Configuration.GetValue("baseDir");
			}
			set
			{
				Configuration.PutValue("baseDir", value.FullName);
			}
		}

		/// <summary>
		///     Gets or sets the handler that is responsible for loading the image
		///     data for external graphics.
		/// </summary>
		/// <remarks>
		///     If null is returned from the image handler, then Apoc will perform 
		///     normal processing.
		/// </remarks>
		// Token: 0x170042CA RID: 17098
		// (get) Token: 0x0600CFC6 RID: 53190 RVA: 0x002E1049 File Offset: 0x002DF249
		// (set) Token: 0x0600CFC7 RID: 53191 RVA: 0x002E1051 File Offset: 0x002DF251
		public ApocDriver.ApocImageHandler ImageHandler
		{
			get
			{
				return this.imageHandler;
			}
			set
			{
				this.imageHandler = value;
			}
		}

		/// <summary>
		///     Gets or sets the time in milliseconds until an HTTP image request 
		///     times out.
		/// </summary>
		/// <remarks>
		///     The default value is 100000 milliseconds.
		/// </remarks>
		/// <value>
		///     The timeout value in milliseconds
		/// </value>
		// Token: 0x170042CB RID: 17099
		// (get) Token: 0x0600CFC8 RID: 53192 RVA: 0x002E105A File Offset: 0x002DF25A
		// (set) Token: 0x0600CFC9 RID: 53193 RVA: 0x002E1066 File Offset: 0x002DF266
		public int Timeout
		{
			get
			{
				return Configuration.GetIntValue("timeout");
			}
			set
			{
				Configuration.PutValue("timeout", value);
			}
		}

		/// <summary>
		///     Gets a reference to a <see cref="T:System.Net.CredentialCache" /> object 
		///     that manages credentials for multiple Internet resources.
		///     <seealso cref="T:System.Net.CredentialCache" />
		/// </summary>
		/// <remarks>
		///     The purpose of this property is to associate a set of credentials against 
		///     an Internet resource.  These credentials are then used by Apoc when 
		///     fetching images from one of the listed resources.
		/// </remarks>
		/// <example>
		///     ApocDriver driver = ApocDriver.Make();
		///
		///     NetworkCredential nc1 = new NetworkCredential("foo", "password");
		///     driver.Credentials.Add(new Uri("http://www.chive.com"), "Basic", nc1);
		///
		///     NetworkCredential nc2 = new NetworkCredential("john", "password", "UK");
		///     driver.Credentials.Add(new Uri("http://www.xyz.com"), "Digest", nc2);
		/// </example>
		// Token: 0x170042CC RID: 17100
		// (get) Token: 0x0600CFCA RID: 53194 RVA: 0x002E1078 File Offset: 0x002DF278
		public CredentialCache Credentials
		{
			get
			{
				if (this.credentials == null)
				{
					this.credentials = new CredentialCache();
				}
				return this.credentials;
			}
		}

		/// <summary>
		///     Write only property that can be used to bypass licenses.licx
		///     and set a product key directly.
		/// </summary>
		// Token: 0x170042CD RID: 17101
		// (set) Token: 0x0600CFCB RID: 53195 RVA: 0x002E1093 File Offset: 0x002DF293
		public static string ProductKey
		{
			set
			{
				ApocDriver.productKey = value;
			}
		}

		/// <summary>
		///     Returns the product key.
		/// </summary>
		// Token: 0x170042CE RID: 17102
		// (get) Token: 0x0600CFCC RID: 53196 RVA: 0x002E109B File Offset: 0x002DF29B
		internal static string InternalProductKey
		{
			get
			{
				return ApocDriver.productKey;
			}
		}

		/// <summary>
		///     Options that are passed to the rendering engine.
		/// </summary>
		/// <value>
		///     An object that implements the <see cref="T:Telerik.Web.Apoc.Render.IRendererOptions" /> marker interface.
		///     The default value is null, in which case all default options will be used.
		/// </value>
		/// <remarks>
		///     An instance of <see cref="T:Telerik.Web.Apoc.Render.Pdf.PdfRendererOptions" />
		///     is typically passed to this property.
		/// </remarks>
		// Token: 0x170042CF RID: 17103
		// (get) Token: 0x0600CFCD RID: 53197 RVA: 0x002E10A2 File Offset: 0x002DF2A2
		// (set) Token: 0x0600CFCE RID: 53198 RVA: 0x002E10AA File Offset: 0x002DF2AA
		public IRendererOptions Options
		{
			get
			{
				return this.renderOptions;
			}
			set
			{
				this.renderOptions = value;
			}
		}

		/// <summary>
		///     Executes the conversion reading the source tree from the supplied 
		///     XmlDocument, converting it to a format dictated by the renderer 
		///     and writing it to the supplied output stream.
		/// </summary>
		/// <param name="doc">
		///     An in-memory representation of an XML document (DOM).
		/// </param>
		/// <param name="outputStream">
		///     Any subclass of the Stream class.
		/// </param>
		/// <remarks>
		///     Any exceptions that occur during the render process are arranged 
		///     into three categories: information, warning and error.  You may 
		///     intercept any or all of theses exceptional states by registering 
		///     an event listener.  See <see cref="E:Telerik.Web.Apoc.ApocDriver.OnError" /> for an 
		///     example of registering an event listener.  If there are no 
		///     registered listeners, the exceptions are dumped to standard out - 
		///     except for the error event which is wrapped in a 
		///     <see cref="T:System.SystemException" />.
		/// </remarks>
		// Token: 0x0600CFCF RID: 53199 RVA: 0x002E10B4 File Offset: 0x002DF2B4
		public virtual void Render(XmlDocument doc, Stream outputStream)
		{
			StringWriter stringWriter = new StringWriter();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
			doc.Save(xmlTextWriter);
			xmlTextWriter.Close();
			this.Render(new StringReader(stringWriter.ToString()), outputStream);
		}

		/// <summary>
		///     Executes the conversion reading the source tree from the input 
		///     reader, converting it to a format dictated by the renderer and 
		///     writing it to the supplied output stream.
		/// </summary>
		/// <param name="inputReader">A character orientated stream</param>
		/// <param name="outputStream">Any subclass of the Stream class</param>
		// Token: 0x0600CFD0 RID: 53200 RVA: 0x002E10ED File Offset: 0x002DF2ED
		public virtual void Render(TextReader inputReader, Stream outputStream)
		{
			this.Render(this.CreateXmlTextReader(inputReader), outputStream);
		}

		/// <summary>
		///     Executes the conversion reading the source tree from the file 
		///     <i>inputFile</i>, converting it to a format dictated by the 
		///     renderer and writing it to the file identified by <i>outputFile</i>.
		/// </summary>
		/// <remarks>
		///     If the file <i>outputFile</i> does not exist, it will created 
		///     otherwise it will be overwritten.  Creating a file may 
		///     generate a variety of exceptions.  See <see cref="T:System.IO.FileStream" />
		///     for a complete list.<br />
		/// </remarks>
		/// <param name="inputFile">Path to an XSL-FO file</param>
		/// <param name="outputFile">Path to a file</param>
		// Token: 0x0600CFD1 RID: 53201 RVA: 0x002E10FD File Offset: 0x002DF2FD
		public virtual void Render(string inputFile, string outputFile)
		{
			this.Render(this.CreateXmlTextReader(inputFile), new FileStream(outputFile, FileMode.Create, FileAccess.Write));
		}

		/// <summary>
		///     Executes the conversion reading the source tree from the file 
		///     <i>inputFile</i>, converting it to a format dictated by the 
		///     renderer and writing it to the supplied output stream.
		/// </summary>
		/// <param name="inputFile">Path to an XSL-FO file</param>
		/// <param name="outputStream">
		///     Any subclass of the Stream class, e.g. FileStream
		/// </param>
		// Token: 0x0600CFD2 RID: 53202 RVA: 0x002E1114 File Offset: 0x002DF314
		public virtual void Render(string inputFile, Stream outputStream)
		{
			this.Render(this.CreateXmlTextReader(inputFile), outputStream);
		}

		/// <summary>
		///     Executes the conversion reading the source tree from the input 
		///     stream, converting it to a format dictated by the render and 
		///     writing it to the supplied output stream.
		/// </summary>
		/// <param name="inputStream">Any subclass of the Stream class, e.g. FileStream</param>
		/// <param name="outputStream">Any subclass of the Stream class, e.g. FileStream</param>
		// Token: 0x0600CFD3 RID: 53203 RVA: 0x002E1124 File Offset: 0x002DF324
		public virtual void Render(Stream inputStream, Stream outputStream)
		{
			this.Render(this.CreateXmlTextReader(inputStream), outputStream);
		}

		/// <summary>
		///     Executes the conversion reading the source tree from the input 
		///     reader, converting it to a format dictated by the render and 
		///     writing it to the supplied output stream.
		/// </summary>
		/// <remarks>
		///     The evaluation copy of this class will output an evaluation
		///     banner to standard out
		/// </remarks>
		/// <param name="inputReader">
		///     Reader that provides fast, non-cached, forward-only access 
		///     to XML data
		/// </param>
		/// <param name="outputStream">
		///     Any subclass of the Stream class, e.g. FileStream
		/// </param>
		// Token: 0x0600CFD4 RID: 53204 RVA: 0x002E1134 File Offset: 0x002DF334
		public void Render(XmlReader inputReader, Stream outputStream)
		{
			try
			{
				IRenderer renderer = RendererFactory.Make(this.renderEngine, outputStream);
				if (this.renderOptions != null)
				{
					renderer.Options = this.renderOptions;
				}
				StreamRenderer streamRenderer = new StreamRenderer(renderer);
				FOTreeBuilder fotreeBuilder = new FOTreeBuilder();
				fotreeBuilder.SetStreamRenderer(streamRenderer);
				StandardElementMapping standardElementMapping = new StandardElementMapping();
				standardElementMapping.AddToBuilder(fotreeBuilder);
				ExtensionElementMapping extensionElementMapping = new ExtensionElementMapping();
				extensionElementMapping.AddToBuilder(fotreeBuilder);
				fotreeBuilder.Parse(inputReader);
			}
			finally
			{
				if (this.CloseOnExit)
				{
					outputStream.Flush();
					outputStream.Close();
				}
			}
		}

		/// <summary>
		///     True if the current license is an evaluation license.
		/// </summary>
		// Token: 0x170042D0 RID: 17104
		// (get) Token: 0x0600CFD5 RID: 53205 RVA: 0x002E11C0 File Offset: 0x002DF3C0
		internal bool IsEvaluation
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		///     Retrieves the string resource with the specific key using the 
		///     default culture
		/// </summary>
		/// <param name="key">A resource key</param>
		/// <returns>
		///     The resource string identified by <code>key</code> from the 
		///     current culture's setting
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException">
		///     The <i>key</i> parameter is a null reference</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///     The value of the specified resource is not a string</exception>
		/// <exception cref="T:System.Resources.MissingManifestResourceException">
		///     No usable set of resources has been found, and there are no 
		///     neutral culture resources
		/// </exception>
		// Token: 0x0600CFD6 RID: 53206 RVA: 0x002E11C3 File Offset: 0x002DF3C3
		internal static string GetString(string key)
		{
			return ApocDriver.rm.GetString(key);
		}

		/// <summary>
		///     Sends an 'error' event to all registered listeners.
		/// </summary>
		/// <remarks>
		///     If there are no listeners, a <see cref="T:System.SystemException" /> is 
		///     thrown immediately halting execution
		/// </remarks>
		/// <param name="message">Any error message, which may be null</param>
		/// <exception cref="T:System.SystemException">
		///     If no listener is registered for this event, a SystemException
		///     will be thrown
		/// </exception>
		// Token: 0x0600CFD7 RID: 53207 RVA: 0x002E11D0 File Offset: 0x002DF3D0
		internal void FireApocError(string message)
		{
			if (this.OnError != null)
			{
				this.OnError(this, new ApocEventArgs(message));
				return;
			}
			throw new SystemException(message);
		}

		/// <summary>
		///     Sends a 'warning' event to all registered listeners
		/// </summary>
		/// <remarks>
		///     If there are no listeners, <i>message</i> is written out 
		///     to the console instead
		/// </remarks>
		/// <param name="message">Any warning message, which may be null</param>
		// Token: 0x0600CFD8 RID: 53208 RVA: 0x002E11F3 File Offset: 0x002DF3F3
		internal void FireApocWarning(string message)
		{
			if (this.OnWarning != null)
			{
				this.OnWarning(this, new ApocEventArgs(message));
				return;
			}
			Console.WriteLine("[WARN] {0}", message);
		}

		/// <summary>
		///     Sends an 'info' event to all registered lisetners
		/// </summary>
		/// <remarks>
		///     If there are no listeners, <i>message</i> is written out 
		///     to the console instead
		/// </remarks>
		/// <param name="message">An info message, which may be null</param>
		// Token: 0x0600CFD9 RID: 53209 RVA: 0x002E121B File Offset: 0x002DF41B
		internal void FireApocInfo(string message)
		{
			if (this.OnInfo != null)
			{
				this.OnInfo(this, new ApocEventArgs(message));
				return;
			}
			Console.WriteLine("[INFO] {0}", message);
		}

		/// <summary>
		///     Utility method that creates an <see cref="T:System.Xml.XmlTextReader" />
		///     for the supplied file
		/// </summary>
		/// <remarks>
		///     The returned <see cref="T:System.Xml.XmlReader" /> interprets all whitespace
		/// </remarks>
		// Token: 0x0600CFDA RID: 53210 RVA: 0x002E1244 File Offset: 0x002DF444
		private XmlReader CreateXmlTextReader(string inputFile)
		{
			return new XmlTextReader(inputFile);
		}

		/// <summary>
		///     Utility method that creates an <see cref="T:System.Xml.XmlTextReader" />
		///     for the supplied file
		/// </summary>
		/// <remarks>
		///     The returned <see cref="T:System.Xml.XmlReader" /> interprets all whitespace
		/// </remarks>
		// Token: 0x0600CFDB RID: 53211 RVA: 0x002E125C File Offset: 0x002DF45C
		private XmlReader CreateXmlTextReader(Stream inputStream)
		{
			return new XmlTextReader(inputStream);
		}

		/// <summary>
		///     Utility method that creates an <see cref="T:System.Xml.XmlTextReader" />
		///     for the supplied file
		/// </summary>
		/// <remarks>
		///     The returned <see cref="T:System.Xml.XmlReader" /> interprets all whitespace
		/// </remarks>
		// Token: 0x0600CFDC RID: 53212 RVA: 0x002E1274 File Offset: 0x002DF474
		private XmlReader CreateXmlTextReader(TextReader inputReader)
		{
			return new XmlTextReader(inputReader);
		}

		/// <summary>
		///     Controls the output format of the renderer.
		/// </summary>
		/// <remarks>
		///     Defaults to PDF.
		/// </remarks>
		// Token: 0x040037AE RID: 14254
		private RendererEngine renderEngine = RendererEngine.PDF;

		/// <summary>
		///     Determines if the output stream passed to <see cref="M:Telerik.Web.Apoc.ApocDriver.Render(System.String,System.IO.Stream)" /> 
		///     should be closed upon completion or if a fatal exception occurs.
		/// </summary>
		// Token: 0x040037AF RID: 14255
		private bool closeOnExit = true;

		/// <summary>
		///     Options to supply to the renderer.
		/// </summary>
		// Token: 0x040037B0 RID: 14256
		private IRendererOptions renderOptions;

		/// <summary>
		///     Maps a set of credentials to an internet resource
		/// </summary>
		// Token: 0x040037B1 RID: 14257
		private CredentialCache credentials;

		/// <summary>
		///     The ResourceManager embedded in the core dll.
		/// </summary>
		// Token: 0x040037B2 RID: 14258
		private static readonly ResourceManager rm = new ResourceManager("Apoc.src.Apoc", Assembly.GetExecutingAssembly());

		/// <summary>
		///     The active driver.
		/// </summary>
		// Token: 0x040037B3 RID: 14259
		[ThreadStatic]
		private static ApocDriver activeDriver;

		/// <summary>
		///     Permits the product key to be specified using code, rather than
		///     the flakey licenses.licx method.
		/// </summary>
		// Token: 0x040037B4 RID: 14260
		private static string productKey;

		/// <summary>
		///     An optional image handler that can be registered to load image
		///     data for external graphic formatting objects.
		/// </summary>
		// Token: 0x040037B8 RID: 14264
		private ApocDriver.ApocImageHandler imageHandler;

		/// <summary>
		///     The delegate subscribers must implement to receive Apoc events.
		/// </summary>
		/// <remarks>
		///     The <paramref name="sender" /> parameter will be a reference to 
		///     the  active ApocDriver.  The <paramref name="e" /> parameter will 
		///     contain a human-readable error message.
		/// </remarks>
		/// <param name="sender">A reference to the active ApocDriver</param>
		/// <param name="e">Encapsulates a human readable error message</param>
		// Token: 0x02001371 RID: 4977
		// (Invoke) Token: 0x0600CFDF RID: 53215
		public delegate void ApocEventHandler(object sender, ApocEventArgs e);

		/// <summary>
		///     The delegat subscribers must implement to handle the loading 
		///     of image data in response to external-graphic formatting objects.
		/// </summary>
		// Token: 0x02001372 RID: 4978
		// (Invoke) Token: 0x0600CFE3 RID: 53219
		public delegate byte[] ApocImageHandler(string src);
	}
}
