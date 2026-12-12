using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Common.Services.Impl.Adapters;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.CustomForms.Form;
using TechnoPro.Common.Core.CustomForms;
using TechnoPro.Common.Core.Mappers.CustomForms.Form;
using TechnoPro.Common.ICore.CustomForms;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities.CustomForms.Form;

namespace TechnoPro.ClockWorkServer.Common.Services.Impl
{
	// Token: 0x02000034 RID: 52
	public class CustomFormServiceManager : ICustomForm, IService
	{
		// Token: 0x06000211 RID: 529 RVA: 0x0000A374 File Offset: 0x00008574
		public async Task<LoadFormByIdResp> LoadFormByIdAsync(LoadFormByIdReq Request)
		{
			ICustomFormManager cfm = new CustomFormManager(Request.GetOperationContext());
			CustomForm customForm = await cfm.LoadFormByIdAsync(Request.FormId);
			CustomForm frm = customForm;
			customForm = null;
			LoadFormByIdResp loadFormByIdResp = new LoadFormByIdResp();
			CustomForm customForm2 = frm;
			loadFormByIdResp.Form = ((customForm2 != null) ? customForm2.ToDTO() : null);
			return loadFormByIdResp;
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0000A3C0 File Offset: 0x000085C0
		public LoadFormByIdResp LoadFormById(LoadFormByIdReq Request)
		{
			ICustomFormManager customFormManager = new CustomFormManager(Request.GetOperationContext());
			CustomForm customForm = customFormManager.LoadFormById(Request.FormId);
			return new LoadFormByIdResp
			{
				Form = ((customForm != null) ? customForm.ToDTO() : null)
			};
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0000A404 File Offset: 0x00008604
		public async Task<CreateCustomFormResp> CreateCustomFormAsync(CreateCustomFormReq Request)
		{
			ICustomFormManager cfm = new CustomFormManager(Request.GetOperationContext());
			Guid guid = await cfm.CreateFormAsync(Request.Form.ToDomainObject());
			Guid formId = guid;
			guid = default(Guid);
			return new CreateCustomFormResp
			{
				FormId = formId
			};
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000A450 File Offset: 0x00008650
		public async Task<DeleteCustomFormResp> DeleteCustomFormAsync(DeleteCustomFormReq Request)
		{
			ICustomFormManager cfm = new CustomFormManager(Request.GetOperationContext());
			await cfm.DeleteFormAsync(Request.FormId);
			return new DeleteCustomFormResp();
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0000A49C File Offset: 0x0000869C
		public async Task<UpdateCustomFormResp> UpdateCustomFormAsync(UpdateCustomFormReq Request)
		{
			ICustomFormManager cfm = new CustomFormManager(Request.GetOperationContext());
			await cfm.UpdateFormAsync(Request.Form.ToDomainObject());
			return new UpdateCustomFormResp();
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0000A4E8 File Offset: 0x000086E8
		public async Task<LoadAllCustomFormsResp> LoadAllCustomFormsAsync(LoadAllCustomFormsReq Request)
		{
			ICustomFormManager cfm = new CustomFormManager(Request.GetOperationContext());
			IList<CustomForm> list = await cfm.LoadAllCustomForms();
			IList<CustomForm> forms = list;
			list = null;
			LoadAllCustomFormsResp loadAllCustomFormsResp = new LoadAllCustomFormsResp();
			IList<CustomForm> list2 = forms;
			IList<CustomFormDTO> list3;
			if (list2 == null)
			{
				list3 = null;
			}
			else
			{
				list3 = list2.Select<CustomForm, CustomFormDTO>((CustomForm g) => g.ToDTO()).ToList<CustomFormDTO>();
			}
			loadAllCustomFormsResp.Forms = list3;
			return loadAllCustomFormsResp;
		}
	}
}
