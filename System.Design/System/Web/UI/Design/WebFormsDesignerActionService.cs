using System;
using System.ComponentModel;
using System.ComponentModel.Design;

namespace System.Web.UI.Design
{
	/// <summary>Establishes a design-time service that manages the collection of <see cref="T:System.ComponentModel.Design.DesignerActionItem" /> objects for a component.</summary>
	// Token: 0x02000087 RID: 135
	public class WebFormsDesignerActionService : DesignerActionService
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Web.UI.Design.WebFormsDesignerActionService" /> class using the provided reference to the design host.</summary>
		/// <param name="serviceProvider">A reference to the design host.</param>
		// Token: 0x06000408 RID: 1032 RVA: 0x000134EA File Offset: 0x000116EA
		public WebFormsDesignerActionService(IServiceProvider serviceProvider)
			: base(serviceProvider)
		{
		}

		/// <summary>Gets the smart-tag item lists that are associated with a component.</summary>
		/// <param name="component">A reference to the control associated with the designer.</param>
		/// <param name="actionLists">The <see cref="T:System.ComponentModel.Design.DesignerActionListCollection" /> to add the associated smart tags to.</param>
		// Token: 0x06000409 RID: 1033 RVA: 0x000134F4 File Offset: 0x000116F4
		protected override void GetComponentDesignerActions(IComponent component, DesignerActionListCollection actionLists)
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			if (actionLists == null)
			{
				throw new ArgumentNullException("actionLists");
			}
			IServiceContainer serviceContainer = component.Site as IServiceContainer;
			if (serviceContainer != null)
			{
				DesignerCommandSet designerCommandSet = (DesignerCommandSet)serviceContainer.GetService(typeof(DesignerCommandSet));
				if (designerCommandSet != null)
				{
					DesignerActionListCollection actionLists2 = designerCommandSet.ActionLists;
					if (actionLists2 != null)
					{
						actionLists.AddRange(actionLists2);
					}
				}
				if (actionLists.Count == 0 || (actionLists.Count == 1 && actionLists[0] is ControlDesigner.ControlDesignerActionList))
				{
					DesignerVerbCollection verbs = designerCommandSet.Verbs;
					if (verbs != null && verbs.Count != 0)
					{
						DesignerVerb[] array = new DesignerVerb[verbs.Count];
						verbs.CopyTo(array, 0);
						actionLists.Add(new DesignerActionVerbList(array));
					}
				}
			}
		}
	}
}
