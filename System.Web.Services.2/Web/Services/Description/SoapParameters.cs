using System;
using System.Collections;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	// Token: 0x02000092 RID: 146
	internal class SoapParameters
	{
		// Token: 0x0600050C RID: 1292 RVA: 0x0002B160 File Offset: 0x00029360
		internal SoapParameters(XmlMembersMapping request, XmlMembersMapping response, string[] parameterOrder, CodeIdentifiers identifiers)
		{
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			SoapParameters.AddMappings(arrayList, request);
			if (response != null)
			{
				SoapParameters.AddMappings(arrayList2, response);
			}
			if (parameterOrder != null)
			{
				foreach (string text in parameterOrder)
				{
					XmlMemberMapping xmlMemberMapping = SoapParameters.FindMapping(arrayList, text);
					SoapParameter soapParameter = new SoapParameter();
					if (xmlMemberMapping != null)
					{
						if (SoapParameters.RemoveByRefMapping(arrayList2, xmlMemberMapping))
						{
							soapParameter.codeFlags = CodeFlags.IsByRef;
						}
						soapParameter.mapping = xmlMemberMapping;
						arrayList.Remove(xmlMemberMapping);
						this.AddParameter(soapParameter);
					}
					else
					{
						XmlMemberMapping xmlMemberMapping2 = SoapParameters.FindMapping(arrayList2, text);
						if (xmlMemberMapping2 != null)
						{
							soapParameter.codeFlags = CodeFlags.IsOut;
							soapParameter.mapping = xmlMemberMapping2;
							arrayList2.Remove(xmlMemberMapping2);
							this.AddParameter(soapParameter);
						}
					}
				}
			}
			foreach (object obj in arrayList)
			{
				XmlMemberMapping xmlMemberMapping3 = (XmlMemberMapping)obj;
				SoapParameter soapParameter2 = new SoapParameter();
				if (SoapParameters.RemoveByRefMapping(arrayList2, xmlMemberMapping3))
				{
					soapParameter2.codeFlags = CodeFlags.IsByRef;
				}
				soapParameter2.mapping = xmlMemberMapping3;
				this.AddParameter(soapParameter2);
			}
			if (arrayList2.Count > 0)
			{
				if (!((XmlMemberMapping)arrayList2[0]).CheckSpecified)
				{
					this.ret = (XmlMemberMapping)arrayList2[0];
					arrayList2.RemoveAt(0);
				}
				foreach (object obj2 in arrayList2)
				{
					XmlMemberMapping xmlMemberMapping4 = (XmlMemberMapping)obj2;
					this.AddParameter(new SoapParameter
					{
						mapping = xmlMemberMapping4,
						codeFlags = CodeFlags.IsOut
					});
				}
			}
			foreach (object obj3 in this.parameters)
			{
				SoapParameter soapParameter3 = (SoapParameter)obj3;
				soapParameter3.name = identifiers.MakeUnique(CodeIdentifier.MakeValid(soapParameter3.mapping.MemberName));
			}
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x0002B3B4 File Offset: 0x000295B4
		private void AddParameter(SoapParameter parameter)
		{
			this.parameters.Add(parameter);
			if (parameter.mapping.CheckSpecified)
			{
				this.checkSpecifiedCount++;
			}
			if (parameter.IsByRef)
			{
				this.inParameters.Add(parameter);
				this.outParameters.Add(parameter);
				if (parameter.mapping.CheckSpecified)
				{
					this.inCheckSpecifiedCount++;
					this.outCheckSpecifiedCount++;
					return;
				}
			}
			else if (parameter.IsOut)
			{
				this.outParameters.Add(parameter);
				if (parameter.mapping.CheckSpecified)
				{
					this.outCheckSpecifiedCount++;
					return;
				}
			}
			else
			{
				this.inParameters.Add(parameter);
				if (parameter.mapping.CheckSpecified)
				{
					this.inCheckSpecifiedCount++;
				}
			}
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x0002B490 File Offset: 0x00029690
		private static bool RemoveByRefMapping(ArrayList responseList, XmlMemberMapping requestMapping)
		{
			XmlMemberMapping xmlMemberMapping = SoapParameters.FindMapping(responseList, requestMapping.ElementName);
			if (xmlMemberMapping == null)
			{
				return false;
			}
			if (requestMapping.TypeFullName != xmlMemberMapping.TypeFullName)
			{
				return false;
			}
			if (requestMapping.Namespace != xmlMemberMapping.Namespace)
			{
				return false;
			}
			if (requestMapping.MemberName != xmlMemberMapping.MemberName)
			{
				return false;
			}
			responseList.Remove(xmlMemberMapping);
			return true;
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x0002B4F8 File Offset: 0x000296F8
		private static void AddMappings(ArrayList mappingsList, XmlMembersMapping mappings)
		{
			for (int i = 0; i < mappings.Count; i++)
			{
				mappingsList.Add(mappings[i]);
			}
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x0002B524 File Offset: 0x00029724
		private static XmlMemberMapping FindMapping(ArrayList mappingsList, string elementName)
		{
			foreach (object obj in mappingsList)
			{
				XmlMemberMapping xmlMemberMapping = (XmlMemberMapping)obj;
				if (xmlMemberMapping.ElementName == elementName)
				{
					return xmlMemberMapping;
				}
			}
			return null;
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000511 RID: 1297 RVA: 0x0002B588 File Offset: 0x00029788
		internal XmlMemberMapping Return
		{
			get
			{
				return this.ret;
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000512 RID: 1298 RVA: 0x0002B590 File Offset: 0x00029790
		internal IList Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000513 RID: 1299 RVA: 0x0002B598 File Offset: 0x00029798
		internal IList InParameters
		{
			get
			{
				return this.inParameters;
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000514 RID: 1300 RVA: 0x0002B5A0 File Offset: 0x000297A0
		internal IList OutParameters
		{
			get
			{
				return this.outParameters;
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000515 RID: 1301 RVA: 0x0002B5A8 File Offset: 0x000297A8
		internal int CheckSpecifiedCount
		{
			get
			{
				return this.checkSpecifiedCount;
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000516 RID: 1302 RVA: 0x0002B5B0 File Offset: 0x000297B0
		internal int InCheckSpecifiedCount
		{
			get
			{
				return this.inCheckSpecifiedCount;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000517 RID: 1303 RVA: 0x0002B5B8 File Offset: 0x000297B8
		internal int OutCheckSpecifiedCount
		{
			get
			{
				return this.outCheckSpecifiedCount;
			}
		}

		// Token: 0x0400041F RID: 1055
		private XmlMemberMapping ret;

		// Token: 0x04000420 RID: 1056
		private ArrayList parameters = new ArrayList();

		// Token: 0x04000421 RID: 1057
		private ArrayList inParameters = new ArrayList();

		// Token: 0x04000422 RID: 1058
		private ArrayList outParameters = new ArrayList();

		// Token: 0x04000423 RID: 1059
		private int checkSpecifiedCount;

		// Token: 0x04000424 RID: 1060
		private int inCheckSpecifiedCount;

		// Token: 0x04000425 RID: 1061
		private int outCheckSpecifiedCount;
	}
}
