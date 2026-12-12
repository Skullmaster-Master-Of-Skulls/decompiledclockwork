using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Security.Policy;
using System.Web.Services.Description;
using System.Web.Services.Diagnostics;
using System.Xml.Serialization;

namespace System.Web.Services.Protocols
{
	/// <summary>Represents the attributes and metadata for an XML Web service method. This class cannot be inherited.</summary>
	// Token: 0x02000130 RID: 304
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public sealed class SoapServerMethod
	{
		/// <summary>Creates a new <see cref="T:System.Web.Services.Protocols.SoapServerMethod" />.</summary>
		// Token: 0x06000A25 RID: 2597 RVA: 0x000020FD File Offset: 0x000002FD
		public SoapServerMethod()
		{
		}

		/// <summary>Creates a new <see cref="T:System.Web.Services.Protocols.SoapServerMethod" />.</summary>
		/// <param name="serverType">The <see cref="T:System.Type" /> to which this method belongs.</param>
		/// <param name="methodInfo">The <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" /> with which to initialize this <see cref="T:System.Web.Services.Protocols.SoapServerMethod" />.</param>
		// Token: 0x06000A26 RID: 2598 RVA: 0x00045774 File Offset: 0x00043974
		public SoapServerMethod(Type serverType, LogicalMethodInfo methodInfo)
		{
			this.methodInfo = methodInfo;
			WebServiceAttribute attribute = WebServiceReflector.GetAttribute(serverType);
			string @namespace = attribute.Namespace;
			bool flag = SoapReflector.ServiceDefaultIsEncoded(serverType);
			SoapReflectionImporter soapReflectionImporter = SoapReflector.CreateSoapImporter(@namespace, flag);
			XmlReflectionImporter xmlReflectionImporter = SoapReflector.CreateXmlImporter(@namespace, flag);
			SoapReflector.IncludeTypes(methodInfo, soapReflectionImporter);
			WebMethodReflector.IncludeTypes(methodInfo, xmlReflectionImporter);
			SoapReflectedMethod soapReflectedMethod = SoapReflector.ReflectMethod(methodInfo, false, xmlReflectionImporter, soapReflectionImporter, @namespace);
			this.ImportReflectedMethod(soapReflectedMethod);
			this.ImportSerializers(soapReflectedMethod, this.GetServerTypeEvidence(serverType));
			this.ImportHeaderSerializers(soapReflectedMethod);
		}

		/// <summary>Gets the <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" /> associated with this XML Web service method.</summary>
		/// <returns>The <see cref="T:System.Web.Services.Protocols.LogicalMethodInfo" /> associated with this XML Web service method.</returns>
		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000A27 RID: 2599 RVA: 0x000457EF File Offset: 0x000439EF
		public LogicalMethodInfo MethodInfo
		{
			get
			{
				return this.methodInfo;
			}
		}

		/// <summary>Gets the <see cref="T:System.Xml.Serialization.XmlSerializer" /> used with return values from this Web service method.</summary>
		/// <returns>The <see cref="T:System.Xml.Serialization.XmlSerializer" /> used with return values from this Web service method.</returns>
		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000A28 RID: 2600 RVA: 0x000457F7 File Offset: 0x000439F7
		public XmlSerializer ReturnSerializer
		{
			get
			{
				return this.returnSerializer;
			}
		}

		/// <summary>Gets the <see cref="T:System.Xml.Serialization.XmlSerializer" /> used with parameters that are passed to this Web service method.</summary>
		/// <returns>The <see cref="T:System.Xml.Serialization.XmlSerializer" /> used with parameters that are passed to this Web service method.</returns>
		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000A29 RID: 2601 RVA: 0x000457FF File Offset: 0x000439FF
		public XmlSerializer ParameterSerializer
		{
			get
			{
				return this.parameterSerializer;
			}
		}

		/// <summary>Gets the <see cref="T:System.Xml.Serialization.XmlSerializer" /> used with SOAP requests to this Web service method.</summary>
		/// <returns>The <see cref="T:System.Xml.Serialization.XmlSerializer" /> used with SOAP requests to this Web service method.</returns>
		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000A2A RID: 2602 RVA: 0x00045807 File Offset: 0x00043A07
		public XmlSerializer InHeaderSerializer
		{
			get
			{
				return this.inHeaderSerializer;
			}
		}

		/// <summary>Gets the <see cref="T:System.Xml.Serialization.XmlSerializer" /> used with SOAP responses from this Web service method.</summary>
		/// <returns>The <see cref="T:System.Xml.Serialization.XmlSerializer" /> used with SOAP responses from this Web service method.</returns>
		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000A2B RID: 2603 RVA: 0x0004580F File Offset: 0x00043A0F
		public XmlSerializer OutHeaderSerializer
		{
			get
			{
				return this.outHeaderSerializer;
			}
		}

		/// <summary>Gets the <see cref="T:System.Xml.Serialization.XmlMembersMapping" /> used with SOAP requests to this Web service method.</summary>
		/// <returns>The <see cref="T:System.Xml.Serialization.XmlMembersMapping" /> used with SOAP requests to this Web service method.</returns>
		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000A2C RID: 2604 RVA: 0x00045817 File Offset: 0x00043A17
		public SoapHeaderMapping[] InHeaderMappings
		{
			get
			{
				return this.inHeaderMappings;
			}
		}

		/// <summary>Gets the <see cref="T:System.Xml.Serialization.XmlMembersMapping" /> used with SOAP responses from this Web service method.</summary>
		/// <returns>The <see cref="T:System.Xml.Serialization.XmlMembersMapping" /> used with SOAP responses from this Web service method.</returns>
		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000A2D RID: 2605 RVA: 0x0004581F File Offset: 0x00043A1F
		public SoapHeaderMapping[] OutHeaderMappings
		{
			get
			{
				return this.outHeaderMappings;
			}
		}

		/// <summary>Gets the <see langword="SOAPAction" /> HTTP header field of SOAP requests that are sent to this XML Web service method.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains the <see langword="SOAPAction" /> HTTP header field of SOAP requests that are sent to this XML Web service method.</returns>
		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000A2E RID: 2606 RVA: 0x00045827 File Offset: 0x00043A27
		public string Action
		{
			get
			{
				return this.action;
			}
		}

		/// <summary>Gets a <see cref="T:System.Boolean" /> that indicates whether an XML Web service client waits for the Web server to finish processing this XML Web service method.</summary>
		/// <returns>
		///     <see langword="true" /> if the XML Web service client does not wait for the Web server to completely process this XML Web service method; otherwise, <see langword="false" />.</returns>
		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000A2F RID: 2607 RVA: 0x0004582F File Offset: 0x00043A2F
		public bool OneWay
		{
			get
			{
				return this.oneWay;
			}
		}

		/// <summary>Gets a <see cref="T:System.Boolean" /> that indicates whether SOAP messages sent to and from this XML Web service method use RPC formatting.</summary>
		/// <returns>
		///     <see langword="true" /> if SOAP messages sent to and from this XML Web service method use RPC formatting; otherwise, <see langword="false" />.</returns>
		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000A30 RID: 2608 RVA: 0x00045837 File Offset: 0x00043A37
		public bool Rpc
		{
			get
			{
				return this.rpc;
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.Services.Description.SoapBindingUse" /> value that specifies whether the parts of SOAP messages sent to this XML Web service method are encoded as abstract type definitions or concrete schema definitions.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Description.SoapBindingUse" /> value that specifies whether the parts of SOAP messages sent to this XML Web service method are encoded as abstract type definitions or concrete schema definitions.</returns>
		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000A31 RID: 2609 RVA: 0x0004583F File Offset: 0x00043A3F
		public SoapBindingUse BindingUse
		{
			get
			{
				return this.use;
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.Services.Protocols.SoapParameterStyle" /> object that specifies how parameters are formatted in SOAP messages sent to this XML Web service method.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Protocols.SoapParameterStyle" /> that specifies how parameters are formatted in SOAP messages sent to this XML Web service method.</returns>
		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000A32 RID: 2610 RVA: 0x00045847 File Offset: 0x00043A47
		public SoapParameterStyle ParameterStyle
		{
			get
			{
				return this.paramStyle;
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.Services.WsiProfiles" /> value that indicates the Web Services Interoperability (WSI) specification to which this Web service claims to conform.</summary>
		/// <returns>A <see cref="T:System.Web.Services.WsiProfiles" /> value that indicates the Web Services Interoperability (WSI) specification to which this Web service claims to conform.</returns>
		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000A33 RID: 2611 RVA: 0x0004584F File Offset: 0x00043A4F
		public WsiProfiles WsiClaims
		{
			get
			{
				return this.wsiClaims;
			}
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x00045857 File Offset: 0x00043A57
		[SecurityPermission(SecurityAction.Assert, ControlEvidence = true)]
		private Evidence GetServerTypeEvidence(Type type)
		{
			return type.Assembly.Evidence;
		}

		// Token: 0x06000A35 RID: 2613 RVA: 0x00045864 File Offset: 0x00043A64
		private List<XmlMapping> GetXmlMappingsForMethod(SoapReflectedMethod soapMethod)
		{
			List<XmlMapping> list = new List<XmlMapping>();
			list.Add(soapMethod.requestMappings);
			if (soapMethod.responseMappings != null)
			{
				list.Add(soapMethod.responseMappings);
			}
			list.Add(soapMethod.inHeaderMappings);
			if (soapMethod.outHeaderMappings != null)
			{
				list.Add(soapMethod.outHeaderMappings);
			}
			return list;
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x000458B8 File Offset: 0x00043AB8
		private void ImportReflectedMethod(SoapReflectedMethod soapMethod)
		{
			this.action = soapMethod.action;
			this.extensions = soapMethod.extensions;
			this.extensionInitializers = SoapReflectedExtension.GetInitializers(this.methodInfo, soapMethod.extensions);
			this.oneWay = soapMethod.oneWay;
			this.rpc = soapMethod.rpc;
			this.use = soapMethod.use;
			this.paramStyle = soapMethod.paramStyle;
			this.wsiClaims = ((soapMethod.binding == null) ? WsiProfiles.None : soapMethod.binding.ConformsTo);
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x00045940 File Offset: 0x00043B40
		private void ImportHeaderSerializers(SoapReflectedMethod soapMethod)
		{
			List<SoapHeaderMapping> list = new List<SoapHeaderMapping>();
			List<SoapHeaderMapping> list2 = new List<SoapHeaderMapping>();
			for (int i = 0; i < soapMethod.headers.Length; i++)
			{
				SoapHeaderMapping soapHeaderMapping = new SoapHeaderMapping();
				SoapReflectedHeader soapReflectedHeader = soapMethod.headers[i];
				soapHeaderMapping.memberInfo = soapReflectedHeader.memberInfo;
				soapHeaderMapping.repeats = soapReflectedHeader.repeats;
				soapHeaderMapping.custom = soapReflectedHeader.custom;
				soapHeaderMapping.direction = soapReflectedHeader.direction;
				soapHeaderMapping.headerType = soapReflectedHeader.headerType;
				if (soapHeaderMapping.direction == SoapHeaderDirection.In)
				{
					list.Add(soapHeaderMapping);
				}
				else if (soapHeaderMapping.direction == SoapHeaderDirection.Out)
				{
					list2.Add(soapHeaderMapping);
				}
				else
				{
					list.Add(soapHeaderMapping);
					list2.Add(soapHeaderMapping);
				}
			}
			this.inHeaderMappings = list.ToArray();
			if (this.outHeaderSerializer != null)
			{
				this.outHeaderMappings = list2.ToArray();
			}
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x00045A18 File Offset: 0x00043C18
		private void ImportSerializers(SoapReflectedMethod soapMethod, Evidence serverEvidence)
		{
			List<XmlMapping> xmlMappingsForMethod = this.GetXmlMappingsForMethod(soapMethod);
			XmlMapping[] array = xmlMappingsForMethod.ToArray();
			TraceMethod traceMethod = (Tracing.On ? new TraceMethod(this, "ImportSerializers", new object[0]) : null);
			if (Tracing.On)
			{
				Tracing.Enter(Tracing.TraceId("TraceCreateSerializer"), traceMethod, new TraceMethod(typeof(XmlSerializer), "FromMappings", new object[] { array, serverEvidence }));
			}
			XmlSerializer[] array2;
			if (AppDomain.CurrentDomain.IsHomogenous)
			{
				array2 = XmlSerializer.FromMappings(array);
			}
			else
			{
				array2 = XmlSerializer.FromMappings(array, serverEvidence);
			}
			if (Tracing.On)
			{
				Tracing.Exit(Tracing.TraceId("TraceCreateSerializer"), traceMethod);
			}
			int num = 0;
			this.parameterSerializer = array2[num++];
			if (soapMethod.responseMappings != null)
			{
				this.returnSerializer = array2[num++];
			}
			this.inHeaderSerializer = array2[num++];
			if (soapMethod.outHeaderMappings != null)
			{
				this.outHeaderSerializer = array2[num++];
			}
		}

		// Token: 0x040005FC RID: 1532
		internal LogicalMethodInfo methodInfo;

		// Token: 0x040005FD RID: 1533
		internal XmlSerializer returnSerializer;

		// Token: 0x040005FE RID: 1534
		internal XmlSerializer parameterSerializer;

		// Token: 0x040005FF RID: 1535
		internal XmlSerializer inHeaderSerializer;

		// Token: 0x04000600 RID: 1536
		internal XmlSerializer outHeaderSerializer;

		// Token: 0x04000601 RID: 1537
		internal SoapHeaderMapping[] inHeaderMappings;

		// Token: 0x04000602 RID: 1538
		internal SoapHeaderMapping[] outHeaderMappings;

		// Token: 0x04000603 RID: 1539
		internal SoapReflectedExtension[] extensions;

		// Token: 0x04000604 RID: 1540
		internal object[] extensionInitializers;

		// Token: 0x04000605 RID: 1541
		internal string action;

		// Token: 0x04000606 RID: 1542
		internal bool oneWay;

		// Token: 0x04000607 RID: 1543
		internal bool rpc;

		// Token: 0x04000608 RID: 1544
		internal SoapBindingUse use;

		// Token: 0x04000609 RID: 1545
		internal SoapParameterStyle paramStyle;

		// Token: 0x0400060A RID: 1546
		internal WsiProfiles wsiClaims;
	}
}
