using System;
using System.IO;
using System.Reflection;
using System.Text;
using System.Web.Services.Configuration;

namespace System.Web.Services.Protocols
{
	// Token: 0x020000E1 RID: 225
	internal abstract class HttpServerProtocol : ServerProtocol
	{
		// Token: 0x06000789 RID: 1929 RVA: 0x00039498 File Offset: 0x00037698
		protected HttpServerProtocol(bool hasInputPayload)
		{
			this.hasInputPayload = hasInputPayload;
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x000394A8 File Offset: 0x000376A8
		internal override bool Initialize()
		{
			string text = base.Request.PathInfo.Substring(1);
			if ((this.serverType = (HttpServerType)base.GetFromCache(typeof(HttpServerProtocol), base.Type)) == null && (this.serverType = (HttpServerType)base.GetFromCache(typeof(HttpServerProtocol), base.Type, true)) == null)
			{
				object internalSyncObject = ServerProtocol.InternalSyncObject;
				lock (internalSyncObject)
				{
					if ((this.serverType = (HttpServerType)base.GetFromCache(typeof(HttpServerProtocol), base.Type)) == null && (this.serverType = (HttpServerType)base.GetFromCache(typeof(HttpServerProtocol), base.Type, true)) == null)
					{
						bool flag2 = base.IsCacheUnderPressure(typeof(HttpServerProtocol), base.Type);
						this.serverType = new HttpServerType(base.Type);
						base.AddToCache(typeof(HttpServerProtocol), base.Type, this.serverType, flag2);
					}
				}
			}
			this.serverMethod = this.serverType.GetMethod(text);
			if (this.serverMethod == null)
			{
				this.serverMethod = this.serverType.GetMethodIgnoreCase(text);
				if (this.serverMethod != null)
				{
					throw new ArgumentException(Res.GetString("WebInvalidMethodNameCase", new object[]
					{
						text,
						this.serverMethod.name
					}), "methodName");
				}
				string @string = Encoding.UTF8.GetString(Encoding.Default.GetBytes(text));
				this.serverMethod = this.serverType.GetMethod(@string);
				if (this.serverMethod == null)
				{
					throw new InvalidOperationException(Res.GetString("WebInvalidMethodName", new object[] { text }));
				}
			}
			return true;
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x0600078B RID: 1931 RVA: 0x00007222 File Offset: 0x00005422
		internal override bool IsOneWay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x0600078C RID: 1932 RVA: 0x0003968C File Offset: 0x0003788C
		internal override LogicalMethodInfo MethodInfo
		{
			get
			{
				return this.serverMethod.methodInfo;
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x0600078D RID: 1933 RVA: 0x00039699 File Offset: 0x00037899
		internal override ServerType ServerType
		{
			get
			{
				return this.serverType;
			}
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x000396A4 File Offset: 0x000378A4
		internal override object[] ReadParameters()
		{
			if (this.serverMethod.readerTypes == null)
			{
				return new object[0];
			}
			int i = 0;
			while (i < this.serverMethod.readerTypes.Length)
			{
				if (!this.hasInputPayload)
				{
					if (!(this.serverMethod.readerTypes[i] != typeof(UrlParameterReader)))
					{
						goto IL_0061;
					}
				}
				else if (!(this.serverMethod.readerTypes[i] == typeof(UrlParameterReader)))
				{
					goto IL_0061;
				}
				IL_0098:
				i++;
				continue;
				IL_0061:
				MimeParameterReader mimeParameterReader = (MimeParameterReader)MimeFormatter.CreateInstance(this.serverMethod.readerTypes[i], this.serverMethod.readerInitializers[i]);
				object[] array = mimeParameterReader.Read(base.Request);
				if (array != null)
				{
					return array;
				}
				goto IL_0098;
			}
			if (!this.hasInputPayload)
			{
				throw new InvalidOperationException(Res.GetString("WebInvalidRequestFormat"));
			}
			throw new InvalidOperationException(Res.GetString("WebInvalidRequestFormatDetails", new object[] { base.Request.ContentType }));
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x0003979C File Offset: 0x0003799C
		internal override void WriteReturns(object[] returnValues, Stream outputStream)
		{
			if (this.serverMethod.writerType == null)
			{
				return;
			}
			MimeReturnWriter mimeReturnWriter = (MimeReturnWriter)MimeFormatter.CreateInstance(this.serverMethod.writerType, this.serverMethod.writerInitializer);
			mimeReturnWriter.Write(base.Response, outputStream, returnValues[0]);
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x000397F0 File Offset: 0x000379F0
		internal override bool WriteException(Exception e, Stream outputStream)
		{
			base.Response.Clear();
			base.Response.ClearHeaders();
			base.Response.ContentType = ContentType.Compose("text/plain", Encoding.UTF8);
			ServerProtocol.SetHttpResponseStatusCode(base.Response, 500);
			base.Response.StatusDescription = HttpWorkerRequest.GetStatusDescription(base.Response.StatusCode);
			StreamWriter streamWriter = new StreamWriter(outputStream, new UTF8Encoding(false));
			if (WebServicesSection.Current.Diagnostics.SuppressReturningExceptions)
			{
				streamWriter.WriteLine(Res.GetString("WebSuppressedExceptionMessage"));
			}
			else
			{
				streamWriter.WriteLine(base.GenerateFaultString(e, true));
			}
			streamWriter.Flush();
			return true;
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x000398A0 File Offset: 0x00037AA0
		internal static bool AreUrlParametersSupported(LogicalMethodInfo methodInfo)
		{
			if (methodInfo.OutParameters.Length != 0)
			{
				return false;
			}
			foreach (ParameterInfo parameterInfo in methodInfo.InParameters)
			{
				Type parameterType = parameterInfo.ParameterType;
				if (parameterType.IsArray)
				{
					if (!ScalarFormatter.IsTypeSupported(parameterType.GetElementType()))
					{
						return false;
					}
				}
				else if (!ScalarFormatter.IsTypeSupported(parameterType))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x040004FC RID: 1276
		private HttpServerMethod serverMethod;

		// Token: 0x040004FD RID: 1277
		private HttpServerType serverType;

		// Token: 0x040004FE RID: 1278
		private bool hasInputPayload;
	}
}
