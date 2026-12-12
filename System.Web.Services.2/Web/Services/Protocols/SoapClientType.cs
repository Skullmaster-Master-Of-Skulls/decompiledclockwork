using System;
using System.Collections;
using System.Reflection;
using System.Web.Services.Configuration;
using System.Web.Services.Diagnostics;
using System.Xml.Serialization;

namespace System.Web.Services.Protocols
{
	// Token: 0x020000FB RID: 251
	internal class SoapClientType
	{
		// Token: 0x06000875 RID: 2165 RVA: 0x0003D5B4 File Offset: 0x0003B7B4
		internal SoapClientType(Type type)
		{
			this.binding = WebServiceBindingReflector.GetAttribute(type);
			if (this.binding == null)
			{
				throw new InvalidOperationException(Res.GetString("WebClientBindingAttributeRequired"));
			}
			this.serviceNamespace = this.binding.Namespace;
			this.serviceDefaultIsEncoded = SoapReflector.ServiceDefaultIsEncoded(type);
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			SoapClientType.GenerateXmlMappings(type, arrayList, this.serviceNamespace, this.serviceDefaultIsEncoded, arrayList2);
			XmlMapping[] array = (XmlMapping[])arrayList2.ToArray(typeof(XmlMapping));
			TraceMethod traceMethod = (Tracing.On ? new TraceMethod(this, ".ctor", new object[] { type }) : null);
			if (Tracing.On)
			{
				Tracing.Enter(Tracing.TraceId("TraceCreateSerializer"), traceMethod, new TraceMethod(typeof(XmlSerializer), "FromMappings", new object[] { array, type }));
			}
			XmlSerializer[] array2 = XmlSerializer.FromMappings(array, type);
			if (Tracing.On)
			{
				Tracing.Exit(Tracing.TraceId("TraceCreateSerializer"), traceMethod);
			}
			SoapExtensionTypeElementCollection soapExtensionTypes = WebServicesSection.Current.SoapExtensionTypes;
			ArrayList arrayList3 = new ArrayList();
			ArrayList arrayList4 = new ArrayList();
			for (int i = 0; i < soapExtensionTypes.Count; i++)
			{
				SoapExtensionTypeElement soapExtensionTypeElement = soapExtensionTypes[i];
				SoapReflectedExtension soapReflectedExtension = new SoapReflectedExtension(soapExtensionTypes[i].Type, null, soapExtensionTypes[i].Priority);
				if (soapExtensionTypes[i].Group == PriorityGroup.High)
				{
					arrayList3.Add(soapReflectedExtension);
				}
				else
				{
					arrayList4.Add(soapReflectedExtension);
				}
			}
			this.HighPriExtensions = (SoapReflectedExtension[])arrayList3.ToArray(typeof(SoapReflectedExtension));
			this.LowPriExtensions = (SoapReflectedExtension[])arrayList4.ToArray(typeof(SoapReflectedExtension));
			Array.Sort<SoapReflectedExtension>(this.HighPriExtensions);
			Array.Sort<SoapReflectedExtension>(this.LowPriExtensions);
			this.HighPriExtensionInitializers = SoapReflectedExtension.GetInitializers(type, this.HighPriExtensions);
			this.LowPriExtensionInitializers = SoapReflectedExtension.GetInitializers(type, this.LowPriExtensions);
			int num = 0;
			for (int j = 0; j < arrayList.Count; j++)
			{
				SoapReflectedMethod soapReflectedMethod = (SoapReflectedMethod)arrayList[j];
				SoapClientMethod soapClientMethod = new SoapClientMethod();
				soapClientMethod.parameterSerializer = array2[num++];
				if (soapReflectedMethod.responseMappings != null)
				{
					soapClientMethod.returnSerializer = array2[num++];
				}
				soapClientMethod.inHeaderSerializer = array2[num++];
				if (soapReflectedMethod.outHeaderMappings != null)
				{
					soapClientMethod.outHeaderSerializer = array2[num++];
				}
				soapClientMethod.action = soapReflectedMethod.action;
				soapClientMethod.oneWay = soapReflectedMethod.oneWay;
				soapClientMethod.rpc = soapReflectedMethod.rpc;
				soapClientMethod.use = soapReflectedMethod.use;
				soapClientMethod.paramStyle = soapReflectedMethod.paramStyle;
				soapClientMethod.methodInfo = soapReflectedMethod.methodInfo;
				soapClientMethod.extensions = soapReflectedMethod.extensions;
				soapClientMethod.extensionInitializers = SoapReflectedExtension.GetInitializers(soapClientMethod.methodInfo, soapReflectedMethod.extensions);
				ArrayList arrayList5 = new ArrayList();
				ArrayList arrayList6 = new ArrayList();
				for (int k = 0; k < soapReflectedMethod.headers.Length; k++)
				{
					SoapHeaderMapping soapHeaderMapping = new SoapHeaderMapping();
					SoapReflectedHeader soapReflectedHeader = soapReflectedMethod.headers[k];
					soapHeaderMapping.memberInfo = soapReflectedHeader.memberInfo;
					soapHeaderMapping.repeats = soapReflectedHeader.repeats;
					soapHeaderMapping.custom = soapReflectedHeader.custom;
					soapHeaderMapping.direction = soapReflectedHeader.direction;
					soapHeaderMapping.headerType = soapReflectedHeader.headerType;
					if ((soapHeaderMapping.direction & SoapHeaderDirection.In) != (SoapHeaderDirection)0)
					{
						arrayList5.Add(soapHeaderMapping);
					}
					if ((soapHeaderMapping.direction & (SoapHeaderDirection.Out | SoapHeaderDirection.Fault)) != (SoapHeaderDirection)0)
					{
						arrayList6.Add(soapHeaderMapping);
					}
				}
				soapClientMethod.inHeaderMappings = (SoapHeaderMapping[])arrayList5.ToArray(typeof(SoapHeaderMapping));
				if (soapClientMethod.outHeaderSerializer != null)
				{
					soapClientMethod.outHeaderMappings = (SoapHeaderMapping[])arrayList6.ToArray(typeof(SoapHeaderMapping));
				}
				this.methods.Add(soapReflectedMethod.name, soapClientMethod);
			}
		}

		// Token: 0x06000876 RID: 2166 RVA: 0x0003D9C8 File Offset: 0x0003BBC8
		internal static void GenerateXmlMappings(Type type, ArrayList soapMethodList, string serviceNamespace, bool serviceDefaultIsEncoded, ArrayList mappings)
		{
			LogicalMethodInfo[] array = LogicalMethodInfo.Create(type.GetMethods(BindingFlags.Instance | BindingFlags.Public), LogicalMethodTypes.Sync);
			SoapReflectionImporter soapReflectionImporter = SoapReflector.CreateSoapImporter(serviceNamespace, serviceDefaultIsEncoded);
			XmlReflectionImporter xmlReflectionImporter = SoapReflector.CreateXmlImporter(serviceNamespace, serviceDefaultIsEncoded);
			WebMethodReflector.IncludeTypes(array, xmlReflectionImporter);
			SoapReflector.IncludeTypes(array, soapReflectionImporter);
			foreach (LogicalMethodInfo logicalMethodInfo in array)
			{
				SoapReflectedMethod soapReflectedMethod = SoapReflector.ReflectMethod(logicalMethodInfo, true, xmlReflectionImporter, soapReflectionImporter, serviceNamespace);
				if (soapReflectedMethod != null)
				{
					soapMethodList.Add(soapReflectedMethod);
					mappings.Add(soapReflectedMethod.requestMappings);
					if (soapReflectedMethod.responseMappings != null)
					{
						mappings.Add(soapReflectedMethod.responseMappings);
					}
					mappings.Add(soapReflectedMethod.inHeaderMappings);
					if (soapReflectedMethod.outHeaderMappings != null)
					{
						mappings.Add(soapReflectedMethod.outHeaderMappings);
					}
				}
			}
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x0003DA7D File Offset: 0x0003BC7D
		internal SoapClientMethod GetMethod(string name)
		{
			return (SoapClientMethod)this.methods[name];
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000878 RID: 2168 RVA: 0x0003DA90 File Offset: 0x0003BC90
		internal WebServiceBindingAttribute Binding
		{
			get
			{
				return this.binding;
			}
		}

		// Token: 0x04000543 RID: 1347
		private Hashtable methods = new Hashtable();

		// Token: 0x04000544 RID: 1348
		private WebServiceBindingAttribute binding;

		// Token: 0x04000545 RID: 1349
		internal SoapReflectedExtension[] HighPriExtensions;

		// Token: 0x04000546 RID: 1350
		internal SoapReflectedExtension[] LowPriExtensions;

		// Token: 0x04000547 RID: 1351
		internal object[] HighPriExtensionInitializers;

		// Token: 0x04000548 RID: 1352
		internal object[] LowPriExtensionInitializers;

		// Token: 0x04000549 RID: 1353
		internal string serviceNamespace;

		// Token: 0x0400054A RID: 1354
		internal bool serviceDefaultIsEncoded;
	}
}
