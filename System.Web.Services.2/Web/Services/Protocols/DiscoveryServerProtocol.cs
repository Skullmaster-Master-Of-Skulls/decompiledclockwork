using System;
using System.IO;
using System.Text;
using System.Web.Services.Description;
using System.Xml.Schema;

namespace System.Web.Services.Protocols
{
	// Token: 0x020000CE RID: 206
	internal sealed class DiscoveryServerProtocol : ServerProtocol
	{
		// Token: 0x0600073D RID: 1853 RVA: 0x00037CCC File Offset: 0x00035ECC
		internal override bool Initialize()
		{
			if ((this.serverType = (DiscoveryServerType)base.GetFromCache(typeof(DiscoveryServerProtocol), base.Type)) == null && (this.serverType = (DiscoveryServerType)base.GetFromCache(typeof(DiscoveryServerProtocol), base.Type, true)) == null)
			{
				object internalSyncObject = ServerProtocol.InternalSyncObject;
				lock (internalSyncObject)
				{
					if ((this.serverType = (DiscoveryServerType)base.GetFromCache(typeof(DiscoveryServerProtocol), base.Type)) == null && (this.serverType = (DiscoveryServerType)base.GetFromCache(typeof(DiscoveryServerProtocol), base.Type, true)) == null)
					{
						bool flag2 = base.IsCacheUnderPressure(typeof(DiscoveryServerProtocol), base.Type);
						string text = RuntimeUtils.EscapeUri(base.Request.Url);
						this.serverType = new DiscoveryServerType(base.Type, text, flag2);
						base.AddToCache(typeof(DiscoveryServerProtocol), base.Type, this.serverType, flag2);
					}
				}
			}
			return true;
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x0600073E RID: 1854 RVA: 0x00037E04 File Offset: 0x00036004
		internal override ServerType ServerType
		{
			get
			{
				return this.serverType;
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x0600073F RID: 1855 RVA: 0x00007222 File Offset: 0x00005422
		internal override bool IsOneWay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000740 RID: 1856 RVA: 0x00037E0C File Offset: 0x0003600C
		internal override LogicalMethodInfo MethodInfo
		{
			get
			{
				return this.serverType.MethodInfo;
			}
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x00037E19 File Offset: 0x00036019
		internal override object[] ReadParameters()
		{
			return new object[0];
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x00037E24 File Offset: 0x00036024
		internal override void WriteReturns(object[] returnValues, Stream outputStream)
		{
			string text = base.Request.QueryString["schema"];
			Encoding encoding = new UTF8Encoding(false);
			if (text != null)
			{
				XmlSchema schema = this.serverType.GetSchema(text);
				if (schema == null)
				{
					throw new InvalidOperationException(Res.GetString("WebSchemaNotFound"));
				}
				base.Response.ContentType = ContentType.Compose("text/xml", encoding);
				schema.Write(new StreamWriter(outputStream, encoding));
				return;
			}
			else
			{
				text = base.Request.QueryString["wsdl"];
				if (text != null)
				{
					ServiceDescription serviceDescription = this.serverType.GetServiceDescription(text);
					if (serviceDescription == null)
					{
						throw new InvalidOperationException(Res.GetString("ServiceDescriptionWasNotFound0"));
					}
					base.Response.ContentType = ContentType.Compose("text/xml", encoding);
					if (this.serverType.UriFixups == null)
					{
						serviceDescription.Write(new StreamWriter(outputStream, encoding));
						return;
					}
					object obj = this.syncRoot;
					lock (obj)
					{
						this.RunUriFixups();
						serviceDescription.Write(new StreamWriter(outputStream, encoding));
					}
					return;
				}
				else
				{
					string text2 = base.Request.QueryString[null];
					if (text2 != null && string.Compare(text2, "wsdl", StringComparison.OrdinalIgnoreCase) == 0)
					{
						base.Response.ContentType = ContentType.Compose("text/xml", encoding);
						if (this.serverType.UriFixups == null)
						{
							this.serverType.Description.Write(new StreamWriter(outputStream, encoding));
							return;
						}
						object obj2 = this.syncRoot;
						lock (obj2)
						{
							this.RunUriFixups();
							this.serverType.Description.Write(new StreamWriter(outputStream, encoding));
						}
						return;
					}
					else
					{
						if (text2 == null || string.Compare(text2, "disco", StringComparison.OrdinalIgnoreCase) != 0)
						{
							throw new InvalidOperationException(Res.GetString("internalError0"));
						}
						base.Response.ContentType = ContentType.Compose("text/xml", encoding);
						if (this.serverType.UriFixups == null)
						{
							this.serverType.Disco.Write(new StreamWriter(outputStream, encoding));
							return;
						}
						object obj3 = this.syncRoot;
						lock (obj3)
						{
							this.RunUriFixups();
							this.serverType.Disco.Write(new StreamWriter(outputStream, encoding));
						}
						return;
					}
				}
			}
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x000380A4 File Offset: 0x000362A4
		internal override bool WriteException(Exception e, Stream outputStream)
		{
			base.Response.Clear();
			base.Response.ClearHeaders();
			base.Response.ContentType = ContentType.Compose("text/plain", Encoding.UTF8);
			base.Response.StatusCode = 500;
			base.Response.StatusDescription = HttpWorkerRequest.GetStatusDescription(base.Response.StatusCode);
			StreamWriter streamWriter = new StreamWriter(outputStream, new UTF8Encoding(false));
			streamWriter.WriteLine(base.GenerateFaultString(e, true));
			streamWriter.Flush();
			return true;
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x0000722D File Offset: 0x0000542D
		internal void Discover()
		{
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x00038130 File Offset: 0x00036330
		private void RunUriFixups()
		{
			foreach (Action<Uri> action in this.serverType.UriFixups)
			{
				action(base.Context.Request.Url);
			}
		}

		// Token: 0x040004DF RID: 1247
		private DiscoveryServerType serverType;

		// Token: 0x040004E0 RID: 1248
		private object syncRoot = new object();
	}
}
