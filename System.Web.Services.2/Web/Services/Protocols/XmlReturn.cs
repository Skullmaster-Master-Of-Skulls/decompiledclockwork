using System;
using System.Collections;
using System.Security.Permissions;
using System.Security.Policy;
using System.Web.Services.Diagnostics;
using System.Xml.Serialization;

namespace System.Web.Services.Protocols
{
	// Token: 0x0200012D RID: 301
	internal class XmlReturn
	{
		// Token: 0x06000A16 RID: 2582 RVA: 0x000020FD File Offset: 0x000002FD
		private XmlReturn()
		{
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x000453B0 File Offset: 0x000435B0
		internal static object[] GetInitializers(LogicalMethodInfo[] methodInfos)
		{
			if (methodInfos.Length == 0)
			{
				return new object[0];
			}
			WebServiceAttribute attribute = WebServiceReflector.GetAttribute(methodInfos);
			bool flag = SoapReflector.ServiceDefaultIsEncoded(WebServiceReflector.GetMostDerivedType(methodInfos));
			XmlReflectionImporter xmlReflectionImporter = SoapReflector.CreateXmlImporter(attribute.Namespace, flag);
			WebMethodReflector.IncludeTypes(methodInfos, xmlReflectionImporter);
			ArrayList arrayList = new ArrayList();
			bool[] array = new bool[methodInfos.Length];
			for (int i = 0; i < methodInfos.Length; i++)
			{
				LogicalMethodInfo logicalMethodInfo = methodInfos[i];
				Type returnType = logicalMethodInfo.ReturnType;
				if (XmlReturn.IsSupported(returnType) && HttpServerProtocol.AreUrlParametersSupported(logicalMethodInfo))
				{
					XmlAttributes xmlAttributes = new XmlAttributes(logicalMethodInfo.ReturnTypeCustomAttributeProvider);
					XmlTypeMapping xmlTypeMapping = xmlReflectionImporter.ImportTypeMapping(returnType, xmlAttributes.XmlRoot);
					xmlTypeMapping.SetKey(logicalMethodInfo.GetKey() + ":Return");
					arrayList.Add(xmlTypeMapping);
					array[i] = true;
				}
			}
			if (arrayList.Count == 0)
			{
				return new object[0];
			}
			XmlMapping[] array2 = (XmlMapping[])arrayList.ToArray(typeof(XmlMapping));
			Evidence evidenceForType = XmlReturn.GetEvidenceForType(methodInfos[0].DeclaringType);
			TraceMethod traceMethod = (Tracing.On ? new TraceMethod(typeof(XmlReturn), "GetInitializers", methodInfos) : null);
			if (Tracing.On)
			{
				Tracing.Enter(Tracing.TraceId("TraceCreateSerializer"), traceMethod, new TraceMethod(typeof(XmlSerializer), "FromMappings", new object[] { array2, evidenceForType }));
			}
			XmlSerializer[] array3;
			if (AppDomain.CurrentDomain.IsHomogenous)
			{
				array3 = XmlSerializer.FromMappings(array2);
			}
			else
			{
				array3 = XmlSerializer.FromMappings(array2, evidenceForType);
			}
			if (Tracing.On)
			{
				Tracing.Exit(Tracing.TraceId("TraceCreateSerializer"), traceMethod);
			}
			object[] array4 = new object[methodInfos.Length];
			int num = 0;
			for (int j = 0; j < array4.Length; j++)
			{
				if (array[j])
				{
					array4[j] = array3[num++];
				}
			}
			return array4;
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x00045583 File Offset: 0x00043783
		private static bool IsSupported(Type returnType)
		{
			return returnType != typeof(void);
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x00045595 File Offset: 0x00043795
		internal static object GetInitializer(LogicalMethodInfo methodInfo)
		{
			return XmlReturn.GetInitializers(new LogicalMethodInfo[] { methodInfo });
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x000455A6 File Offset: 0x000437A6
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		private static Evidence GetEvidenceForType(Type type)
		{
			return type.Assembly.Evidence;
		}
	}
}
