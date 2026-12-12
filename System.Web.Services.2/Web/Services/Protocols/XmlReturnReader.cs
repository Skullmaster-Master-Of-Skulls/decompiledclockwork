using System;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Services.Diagnostics;
using System.Xml.Serialization;

namespace System.Web.Services.Protocols
{
	/// <summary>Reads return values from XML that is encoded in the body of incoming responses for Web service clients implemented using HTTP but without SOAP.</summary>
	// Token: 0x0200012E RID: 302
	public class XmlReturnReader : MimeReturnReader
	{
		/// <summary>Initializes an instance.</summary>
		/// <param name="o">An <see cref="T:System.Xml.Serialization.XmlSerializer" /> for the return type of the Web method being invoked.</param>
		// Token: 0x06000A1B RID: 2587 RVA: 0x000455B3 File Offset: 0x000437B3
		public override void Initialize(object o)
		{
			this.xmlSerializer = (XmlSerializer)o;
		}

		/// <summary>Returns an array of initializer objects corresponding to an input array of method definitions.</summary>
		/// <param name="methodInfos">An array of type <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" /> that specifies the Web methods for which the initializers are obtained.</param>
		/// <returns>An array of initializer objects corresponding to an input array of method definitions.</returns>
		// Token: 0x06000A1C RID: 2588 RVA: 0x000455C1 File Offset: 0x000437C1
		public override object[] GetInitializers(LogicalMethodInfo[] methodInfos)
		{
			return XmlReturn.GetInitializers(methodInfos);
		}

		/// <summary>Returns an initializer for the specified method.</summary>
		/// <param name="methodInfo">A <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" /> that specifies the Web method for which the initializer is obtained.</param>
		/// <returns>An initializer for the specified method.</returns>
		// Token: 0x06000A1D RID: 2589 RVA: 0x000455C9 File Offset: 0x000437C9
		public override object GetInitializer(LogicalMethodInfo methodInfo)
		{
			return XmlReturn.GetInitializer(methodInfo);
		}

		/// <summary>Gets a return value deserialized from an XML document contained in the HTTP response.</summary>
		/// <param name="response">An <see cref="T:System.Web.HttpRequest" /> object containing the output message for an operation.</param>
		/// <param name="responseStream">A <see cref="T:System.IO.Stream" /> whose content is the body of the HTTP response represented by the <paramref name="response" /> parameter.</param>
		/// <returns>A return value deserialized from an XML document contained in the HTTP response.</returns>
		// Token: 0x06000A1E RID: 2590 RVA: 0x000455D4 File Offset: 0x000437D4
		public override object Read(WebResponse response, Stream responseStream)
		{
			object obj2;
			try
			{
				if (response == null)
				{
					throw new ArgumentNullException("response");
				}
				if (!ContentType.MatchesBase(response.ContentType, "text/xml"))
				{
					throw new InvalidOperationException(Res.GetString("WebResultNotXml"));
				}
				Encoding encoding = RequestResponseUtils.GetEncoding(response.ContentType);
				StreamReader streamReader = new StreamReader(responseStream, encoding, true);
				TraceMethod traceMethod = (Tracing.On ? new TraceMethod(this, "Read", new object[0]) : null);
				if (Tracing.On)
				{
					Tracing.Enter(Tracing.TraceId("TraceReadResponse"), traceMethod, new TraceMethod(this.xmlSerializer, "Deserialize", new object[] { streamReader }));
				}
				object obj = this.xmlSerializer.Deserialize(streamReader);
				if (Tracing.On)
				{
					Tracing.Exit(Tracing.TraceId("TraceReadResponse"), traceMethod);
				}
				obj2 = obj;
			}
			finally
			{
				response.Close();
			}
			return obj2;
		}

		// Token: 0x040005FA RID: 1530
		private XmlSerializer xmlSerializer;
	}
}
