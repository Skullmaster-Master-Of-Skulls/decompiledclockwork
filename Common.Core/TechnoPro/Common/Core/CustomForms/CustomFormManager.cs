using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Xml.Linq;
using TechnoPro.Common.DAO.CustomForms;
using TechnoPro.Common.DAO.Impl.CustomForms;
using TechnoPro.Common.ICore.CustomForms;
using TechnoPro.Common.Public;
using TechnoPro.Common.Public.Entities;
using TechnoPro.Common.Public.Entities.CustomForms.Form;

namespace TechnoPro.Common.Core.CustomForms
{
	// Token: 0x02000117 RID: 279
	public class CustomFormManager : ICustomFormManager, IOperationContext, IBaseOperationContext<OperationContext>
	{
		// Token: 0x06000BBC RID: 3004 RVA: 0x000532D6 File Offset: 0x000514D6
		public CustomFormManager(OperationContext opContext)
		{
			this.OpContext = opContext;
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000BBD RID: 3005 RVA: 0x000532E8 File Offset: 0x000514E8
		// (set) Token: 0x06000BBE RID: 3006 RVA: 0x000532F0 File Offset: 0x000514F0
		public OperationContext OpContext { get; set; }

		// Token: 0x06000BBF RID: 3007 RVA: 0x000532FC File Offset: 0x000514FC
		public async Task<IList<CustomForm>> LoadAllCustomForms()
		{
			ICustomFormDAO dao = new CustomFormDAO(this.OpContext);
			return await dao.LoadAllCustomFormsAsync();
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x00053340 File Offset: 0x00051540
		public async Task<CustomForm> LoadFormByIdAsync(Guid formId)
		{
			ICustomFormDAO dao = new CustomFormDAO(this.OpContext);
			return await dao.LoadFormByIdAsync(formId);
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x0005338C File Offset: 0x0005158C
		public CustomForm LoadFormById(Guid formId)
		{
			ICustomFormDAO customFormDAO = new CustomFormDAO(this.OpContext);
			return customFormDAO.LoadFormById(formId);
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x000533B4 File Offset: 0x000515B4
		public async Task<Guid> CreateFormAsync(CustomForm form)
		{
			bool flag = form.FormId == Guid.Empty;
			if (flag)
			{
				form.FormId = Guid.NewGuid();
				TextReader tr = new StringReader(form.Xml);
				XDocument xdoc = XDocument.Load(tr);
				XElement frmEle = xdoc.Element("form");
				frmEle.Attribute("id").Value = form.FormId.ToString();
				form.Xml = xdoc.ToString();
				tr = null;
				xdoc = null;
				frmEle = null;
			}
			ICustomFormDAO dao = new CustomFormDAO(this.OpContext);
			return await dao.CreateFormAsync(form);
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x00053400 File Offset: 0x00051600
		public async Task DeleteFormAsync(Guid formId)
		{
			ICustomFormDAO dao = new CustomFormDAO(this.OpContext);
			await dao.DeleteFormAsync(formId);
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x0005344C File Offset: 0x0005164C
		public async Task UpdateFormAsync(CustomForm form)
		{
			ICustomFormDAO dao = new CustomFormDAO(this.OpContext);
			await dao.UpdateFormAsync(form);
		}
	}
}
