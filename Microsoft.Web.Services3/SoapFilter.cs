using System;
using System.Xml;
using Microsoft.Web.Services3.Configuration;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000048 RID: 72
	public abstract class SoapFilter
	{
		// Token: 0x060002AC RID: 684 RVA: 0x0000AD7C File Offset: 0x00009D7C
		public virtual T GetBehavior<T>()
		{
			return default(T);
		}

		// Token: 0x060002AD RID: 685
		public abstract SoapFilterResult ProcessMessage(SoapEnvelope envelope);

		// Token: 0x060002AE RID: 686 RVA: 0x0000AD94 File Offset: 0x00009D94
		internal static XmlElement CreateTraceEntry(Type processor, string description, XmlNode content)
		{
			XmlElement xmlElement = SoapFilter.doc.CreateElement("processingStep");
			if (processor != null)
			{
				xmlElement.SetAttribute("processor", processor.ToString());
			}
			if (description != null)
			{
				xmlElement.SetAttribute("description", description);
			}
			if (content != null)
			{
				xmlElement.AppendChild(SoapFilter.doc.ImportNode(content, true));
			}
			return xmlElement;
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000ADEB File Offset: 0x00009DEB
		private void TraceEntry(XmlElement entry)
		{
			if (WebServicesConfiguration.DiagnosticsConfiguration.TraceEnabled && SoapContext.Current != null)
			{
				SoapContext.Current.TraceEntries.Add(entry);
			}
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000AE10 File Offset: 0x00009E10
		protected internal void Trace(string description)
		{
			if (description == null)
			{
				throw new ArgumentNullException("description");
			}
			this.TraceEntry(SoapFilter.CreateTraceEntry(base.GetType(), description, null));
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000AE33 File Offset: 0x00009E33
		protected internal void Trace(XmlElement content)
		{
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			this.TraceEntry(SoapFilter.CreateTraceEntry(base.GetType(), null, content));
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000AE56 File Offset: 0x00009E56
		protected internal void Trace(string description, XmlElement content)
		{
			if (description == null)
			{
				throw new ArgumentNullException("description");
			}
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			this.TraceEntry(SoapFilter.CreateTraceEntry(base.GetType(), description, content));
		}

		// Token: 0x040003C5 RID: 965
		private static XmlDocument doc = new XmlDocument();
	}
}
