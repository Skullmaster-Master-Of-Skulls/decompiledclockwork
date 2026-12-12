using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using TechnoPro.ClockWorkServer.Common.Services.Impl.Adapters;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO;
using TechnoPro.ClockWorkServer.Contracts.DTO.MailMergeEntities;
using TechnoPro.Common.Core.MailMerging;
using TechnoPro.Common.Core.Mappers.MailMergeEntities;
using TechnoPro.Common.ICore.MailMerging;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities.MailMergeEntities;

namespace TechnoPro.ClockWorkServer.Common.Services.Impl
{
	// Token: 0x0200006A RID: 106
	public class MailMergingServiceManager : IMailMerging, IService
	{
		// Token: 0x060003E8 RID: 1000 RVA: 0x00012A4C File Offset: 0x00010C4C
		public LookupCodeValuesResp LookupCodeValues(LookupCodeValuesReq Request)
		{
			IMailMergingManager mailMergingManager = new MailMergingManager(Request.GetOperationContext());
			IEnumerable<string> enumerable = Request.CodesNoTags.Select<string, string>((string g) => (g.StartsWith("#<") && g.EndsWith(">#")) ? g : ("#<" + g + ">#"));
			IList<MailMergeCode> list = mailMergingManager.ExtractCodes(string.Join(Environment.NewLine, enumerable.ToArray<string>()));
			IList<MailMergeCode> list2 = mailMergingManager.LookupCodeValues(Request.ContextWithCustomDictionary.ToDomainObject(), list);
			LookupCodeValuesResp lookupCodeValuesResp = new LookupCodeValuesResp();
			IList<MailMergeCodeDTO> list3;
			if (list2 == null)
			{
				list3 = null;
			}
			else
			{
				list3 = list2.ToList<MailMergeCode>().ConvertAll<MailMergeCodeDTO>((MailMergeCode f) => f.ToDTO());
			}
			lookupCodeValuesResp.Codes = list3;
			return lookupCodeValuesResp;
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00012B00 File Offset: 0x00010D00
		public OutputTextResp OutputText(OutputTextReq Request)
		{
			IMailMergingManager mailMergingManager = new MailMergingManager(Request.GetOperationContext());
			List<MailMergeCodeDTO> list = Request.Codes.ToList<MailMergeCodeDTO>();
			IList<string> list2 = mailMergingManager.OutputText(list.ConvertAll<MailMergeCode>((MailMergeCodeDTO f) => f.ToDomainObject()), Request.Template, Request.OutputFormat);
			return new OutputTextResp
			{
				MergedTexts = list2
			};
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x00012B70 File Offset: 0x00010D70
		public ExtractCodesResp ExtractCodes(ExtractCodesReq Request)
		{
			IMailMergingManager mailMergingManager = new MailMergingManager(Request.GetOperationContext());
			IList<MailMergeCode> list = mailMergingManager.ExtractCodes(Request.Template);
			ExtractCodesResp extractCodesResp = new ExtractCodesResp();
			extractCodesResp.Codes = list.ToList<MailMergeCode>().ConvertAll<MailMergeCodeDTO>((MailMergeCode f) => f.ToDTO());
			return extractCodesResp;
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00012BD4 File Offset: 0x00010DD4
		public MailMergeTextResp MailMergeText(MailMergeTextReq Request)
		{
			IMailMergingManager mailMergingManager = new MailMergingManager(Request.GetOperationContext());
			IList<string> list = mailMergingManager.MailMerge(Request.ContextWithCustomDictionary.ToDomainObject(), Request.Template, Request.MailMergeDocumentOutputFormat);
			return new MailMergeTextResp
			{
				MergedTexts = list
			};
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x00012C20 File Offset: 0x00010E20
		public GetMailMergeCodeDefinitionsForDisplayResp GetMailMergeCodeDefinitionsForDisplay(GetMailMergeCodeDefinitionsForDisplayReq Request)
		{
			IMailMergingManager mailMergingManager = new MailMergingManager(Request.GetOperationContext());
			string mailMergeCodeDefinitionsForDisplay = mailMergingManager.GetMailMergeCodeDefinitionsForDisplay();
			return new GetMailMergeCodeDefinitionsForDisplayResp
			{
				DisplayString = mailMergeCodeDefinitionsForDisplay
			};
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x00012C54 File Offset: 0x00010E54
		public TestAllMailMergeCodesResp TestAllMailMergeCodes(TestAllMailMergeCodesReq Request)
		{
			IMailMergingManager mailMergingManager = new MailMergingManager(Request.GetOperationContext());
			IList<MailMergeCode> list2;
			IList<string> list = ((Request.StartingContext == null) ? mailMergingManager.TestAllMailMergeCodes(Request.StartingContextString, Request.TemplateHeaderText, Request.CustomMailMergeCodes, out list2) : mailMergingManager.TestAllMailMergeCodes((Request.StartingContext == null) ? null : Request.StartingContext.ToDomainObject(), Request.TemplateHeaderText, Request.CustomMailMergeCodes, out list2));
			bool flag = list2 != null;
			if (flag)
			{
				List<MailMergeCodeDTO> list3 = list2.ToList<MailMergeCode>().ConvertAll<MailMergeCodeDTO>((MailMergeCode g) => g.ToDTO());
				IList<byte[]> list4 = SerializerGeneric.Serialize<MailMergeCodeDTO>(list3);
				IList<MailMergeCodeDTO> list5 = SerializerGeneric.Deserialize<MailMergeCodeDTO>(list4);
				bool flag2 = list5 == null || list5.Count != list2.Count;
				if (flag2)
				{
					throw new SerializationException("Common.Services.Impl.MailMergingServiceManager:TestAllMailMergeCodes:Failed serialization test for codesWithValues because counts are different");
				}
			}
			return new TestAllMailMergeCodesResp
			{
				Text = list
			};
		}
	}
}
