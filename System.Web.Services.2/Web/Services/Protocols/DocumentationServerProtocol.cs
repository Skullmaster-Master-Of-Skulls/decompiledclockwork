using System;
using System.IO;
using System.Security.Permissions;
using System.Threading;
using System.Web.Services.Configuration;
using System.Web.Services.Diagnostics;
using System.Web.UI;

namespace System.Web.Services.Protocols
{
	// Token: 0x020000D1 RID: 209
	internal sealed class DocumentationServerProtocol : ServerProtocol
	{
		// Token: 0x06000752 RID: 1874 RVA: 0x000382D4 File Offset: 0x000364D4
		internal override bool Initialize()
		{
			if ((this.serverType = (DocumentationServerType)base.GetFromCache(typeof(DocumentationServerProtocol), base.Type)) == null && (this.serverType = (DocumentationServerType)base.GetFromCache(typeof(DocumentationServerProtocol), base.Type, true)) == null)
			{
				object internalSyncObject = ServerProtocol.InternalSyncObject;
				lock (internalSyncObject)
				{
					if ((this.serverType = (DocumentationServerType)base.GetFromCache(typeof(DocumentationServerProtocol), base.Type)) == null && (this.serverType = (DocumentationServerType)base.GetFromCache(typeof(DocumentationServerProtocol), base.Type, true)) == null)
					{
						bool flag2 = base.IsCacheUnderPressure(typeof(DocumentationServerProtocol), base.Type);
						string text = RuntimeUtils.EscapeUri(base.Request.Url);
						this.serverType = new DocumentationServerType(base.Type, text, flag2);
						base.AddToCache(typeof(DocumentationServerProtocol), base.Type, this.serverType, flag2);
					}
				}
			}
			WebServicesSection webServicesSection = WebServicesSection.Current;
			if (webServicesSection.WsdlHelpGenerator.Href != null && webServicesSection.WsdlHelpGenerator.Href.Length > 0)
			{
				TraceMethod traceMethod = (Tracing.On ? new TraceMethod(this, "Initialize", new object[0]) : null);
				if (Tracing.On)
				{
					Tracing.Enter("ASP.NET", traceMethod, new TraceMethod(typeof(PageParser), "GetCompiledPageInstance", new object[]
					{
						webServicesSection.WsdlHelpGenerator.HelpGeneratorVirtualPath,
						webServicesSection.WsdlHelpGenerator.HelpGeneratorPath,
						base.Context
					}));
				}
				this.handler = this.GetCompiledPageInstance(webServicesSection.WsdlHelpGenerator.HelpGeneratorVirtualPath, webServicesSection.WsdlHelpGenerator.HelpGeneratorPath, base.Context);
				if (Tracing.On)
				{
					Tracing.Exit("ASP.NET", traceMethod);
				}
			}
			return true;
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x000384E4 File Offset: 0x000366E4
		[SecurityPermission(SecurityAction.Assert, Unrestricted = true)]
		[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
		private IHttpHandler GetCompiledPageInstance(string virtualPath, string inputFile, HttpContext context)
		{
			return PageParser.GetCompiledPageInstance(virtualPath, inputFile, context);
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000754 RID: 1876 RVA: 0x000384EE File Offset: 0x000366EE
		internal override ServerType ServerType
		{
			get
			{
				return this.serverType;
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000755 RID: 1877 RVA: 0x00007222 File Offset: 0x00005422
		internal override bool IsOneWay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000756 RID: 1878 RVA: 0x000384F6 File Offset: 0x000366F6
		internal override LogicalMethodInfo MethodInfo
		{
			get
			{
				return this.serverType.MethodInfo;
			}
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x00037E19 File Offset: 0x00036019
		internal override object[] ReadParameters()
		{
			return new object[0];
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x00038504 File Offset: 0x00036704
		internal override void WriteReturns(object[] returnValues, Stream outputStream)
		{
			try
			{
				if (this.handler != null)
				{
					base.Context.Items.Add("wsdls", this.serverType.ServiceDescriptions);
					base.Context.Items.Add("schemas", this.serverType.Schemas);
					if (base.Context.Request.Url.IsLoopback || base.Context.Request.IsLocal)
					{
						base.Context.Items.Add("wsdlsWithPost", this.serverType.ServiceDescriptionsWithPost);
						base.Context.Items.Add("schemasWithPost", this.serverType.SchemasWithPost);
					}
					base.Context.Items.Add("conformanceWarnings", WebServicesSection.Current.EnabledConformanceWarnings);
					base.Response.ContentType = "text/html";
					if (this.serverType.UriFixups == null)
					{
						this.handler.ProcessRequest(base.Context);
					}
					else
					{
						object obj = this.syncRoot;
						lock (obj)
						{
							this.RunUriFixups();
							this.handler.ProcessRequest(base.Context);
						}
					}
				}
			}
			catch (Exception ex)
			{
				if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
				{
					throw;
				}
				throw new InvalidOperationException(Res.GetString("HelpGeneratorInternalError"), ex);
			}
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x00007222 File Offset: 0x00005422
		internal override bool WriteException(Exception e, Stream outputStream)
		{
			return false;
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x0000722D File Offset: 0x0000542D
		internal void Documentation()
		{
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x000386B0 File Offset: 0x000368B0
		private void RunUriFixups()
		{
			foreach (Action<Uri> action in this.serverType.UriFixups)
			{
				action(base.Context.Request.Url);
			}
		}

		// Token: 0x040004E7 RID: 1255
		private DocumentationServerType serverType;

		// Token: 0x040004E8 RID: 1256
		private IHttpHandler handler;

		// Token: 0x040004E9 RID: 1257
		private object syncRoot = new object();

		// Token: 0x040004EA RID: 1258
		private const int MAX_PATH_SIZE = 1024;
	}
}
