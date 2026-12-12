using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TechnoPro.ClockWorkServer.Client.ServiceFactory;
using TechnoPro.ClockWorkServer.Contracts;
using TechnoPro.ClockWorkServer.Contracts.DTO.CustomForms.Controls;
using TechnoPro.ClockWorkServer.Contracts.DTO.CustomForms.Form;
using TechnoPro.Common.ClientManager.ICore;
using TechnoPro.Common.ClientManager.ICore.CustomForms;
using TechnoPro.Common.Converter.CustomFormControls;
using TechnoPro.Common.DataStructure.Tree;
using TechnoPro.Common.Public;
using TechnoPro.Common.Unity.IoC;

namespace TechnoPro.Common.ClientManager.Core.CustomForms
{
	// Token: 0x02000071 RID: 113
	public class CustomFormClientManager : ICustomFormClientManager, IWebService
	{
		// Token: 0x06000418 RID: 1048 RVA: 0x00012624 File Offset: 0x00010824
		public async Task<CustomFormDTO> LoadFormByIdAsync(Guid formId)
		{
			LoadFormByIdReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadFormByIdReq>();
			request.FormId = formId;
			LoadFormByIdResp loadFormByIdResp = await ClientServiceFactory.GetClientInstance<ICustomForm>().LoadFormByIdAsync(request).ConfigureAwait(false);
			LoadFormByIdResp result = loadFormByIdResp;
			loadFormByIdResp = null;
			return result.Form;
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x00012670 File Offset: 0x00010870
		public CustomFormDTO LoadFormById(Guid formId)
		{
			LoadFormByIdReq loadFormByIdReq = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadFormByIdReq>();
			loadFormByIdReq.FormId = formId;
			return ClientServiceFactory.GetClientInstance<ICustomForm>().LoadFormById(loadFormByIdReq).Form;
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x000126A8 File Offset: 0x000108A8
		public Forest<CustomControlBaseDTO> LoadFormForestById(Guid formId)
		{
			CustomFormDTO customFormDTO = this.LoadFormById(formId);
			string text = ((customFormDTO != null) ? customFormDTO.Xml : null) ?? "";
			Guid guid;
			return text.ExtractControlForest(out guid);
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x000126E0 File Offset: 0x000108E0
		public async Task<Forest<CustomControlBaseDTO>> LoadFormForestByIdAsync(Guid formId)
		{
			CustomFormDTO customFormDTO = await this.LoadFormByIdAsync(formId);
			CustomFormDTO form = customFormDTO;
			customFormDTO = null;
			CustomFormDTO customFormDTO2 = form;
			string xml = ((customFormDTO2 != null) ? customFormDTO2.Xml : null) ?? "";
			Guid formid;
			return xml.ExtractControlForest(out formid);
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x0001272C File Offset: 0x0001092C
		public async Task<Guid> CreateFormAsync(CustomFormDTO form)
		{
			CreateCustomFormReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<CreateCustomFormReq>();
			request.Form = form;
			CreateCustomFormResp createCustomFormResp = await ClientServiceFactory.GetClientInstance<ICustomForm>().CreateCustomFormAsync(request).ConfigureAwait(false);
			CreateCustomFormResp result = createCustomFormResp;
			createCustomFormResp = null;
			return result.FormId;
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00012778 File Offset: 0x00010978
		public async Task DeleteFormAsync(Guid formId)
		{
			DeleteCustomFormReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<DeleteCustomFormReq>();
			request.FormId = formId;
			await ClientServiceFactory.GetClientInstance<ICustomForm>().DeleteCustomFormAsync(request).ConfigureAwait(false);
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x000127C4 File Offset: 0x000109C4
		public async Task UpdateFormAsync(CustomFormDTO form)
		{
			CreateCustomFormReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<CreateCustomFormReq>();
			request.Form = form;
			await ClientServiceFactory.GetClientInstance<ICustomForm>().CreateCustomFormAsync(request).ConfigureAwait(false);
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x00012810 File Offset: 0x00010A10
		public async Task<IList<CustomFormDTO>> LoadAllCustomFormsAsync()
		{
			LoadAllCustomFormsReq request = ObjectFactory.Resolve<IRequestBuilderClientManager>().CreateRequest<LoadAllCustomFormsReq>();
			LoadAllCustomFormsResp loadAllCustomFormsResp = await ClientServiceFactory.GetClientInstance<ICustomForm>().LoadAllCustomFormsAsync(request).ConfigureAwait(false);
			LoadAllCustomFormsResp forms = loadAllCustomFormsResp;
			loadAllCustomFormsResp = null;
			LoadAllCustomFormsResp loadAllCustomFormsResp2 = forms;
			return (loadAllCustomFormsResp2 != null) ? loadAllCustomFormsResp2.Forms : null;
		}
	}
}
