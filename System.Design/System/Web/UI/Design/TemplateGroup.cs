using System;
using System.Collections;
using System.Web.UI.WebControls;

namespace System.Web.UI.Design
{
	/// <summary>A collection of <see cref="T:System.Web.UI.Design.TemplateDefinition" /> objects representing the template elements in a Web server control at design time.</summary>
	// Token: 0x02000071 RID: 113
	public class TemplateGroup
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.TemplateGroup" /> class, using the provided name.</summary>
		/// <param name="groupName">The name of the group.</param>
		// Token: 0x06000387 RID: 903 RVA: 0x00011D7A File Offset: 0x0000FF7A
		public TemplateGroup(string groupName)
			: this(groupName, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.TemplateGroup" /> class, using the provided name and style.</summary>
		/// <param name="groupName">The name of the group</param>
		/// <param name="groupStyle">A <see cref="T:System.Web.UI.WebControls.Style" /> object to be applied to templates in the group.</param>
		// Token: 0x06000388 RID: 904 RVA: 0x00011D84 File Offset: 0x0000FF84
		public TemplateGroup(string groupName, Style groupStyle)
		{
			this._groupName = groupName;
			this._groupStyle = groupStyle;
		}

		/// <summary>Gets a value indicating whether there are any templates in the group.</summary>
		/// <returns>
		///   <see langword="true" /> if there are no templates in the group; otherwise <see langword="false" />.</returns>
		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000389 RID: 905 RVA: 0x00011D9A File Offset: 0x0000FF9A
		public bool IsEmpty
		{
			get
			{
				return this._templates == null || this._templates.Count == 0;
			}
		}

		/// <summary>Gets the name of the group.</summary>
		/// <returns>The name of the group.</returns>
		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x0600038A RID: 906 RVA: 0x00011DB4 File Offset: 0x0000FFB4
		public string GroupName
		{
			get
			{
				return this._groupName;
			}
		}

		/// <summary>Gets the current style for the group.</summary>
		/// <returns>The <see cref="T:System.Web.UI.WebControls.Style" /> for the group if set; otherwise, <see langword="null" />.</returns>
		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x0600038B RID: 907 RVA: 0x00011DBC File Offset: 0x0000FFBC
		public Style GroupStyle
		{
			get
			{
				return this._groupStyle;
			}
		}

		/// <summary>Gets an array of all template definitions in the group.</summary>
		/// <returns>An array of <see cref="T:System.Web.UI.Design.TemplateDefinition" /> objects.</returns>
		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x0600038C RID: 908 RVA: 0x00011DC4 File Offset: 0x0000FFC4
		public TemplateDefinition[] Templates
		{
			get
			{
				if (this._templates == null)
				{
					return TemplateGroup.emptyTemplateDefinitionArray;
				}
				return (TemplateDefinition[])this._templates.ToArray(typeof(TemplateDefinition));
			}
		}

		/// <summary>Adds the provided <see cref="T:System.Web.UI.Design.TemplateDefinition" /> to the group.</summary>
		/// <param name="templateDefinition">A <see cref="T:System.Web.UI.Design.TemplateDefinition" />.</param>
		// Token: 0x0600038D RID: 909 RVA: 0x00011DEE File Offset: 0x0000FFEE
		public void AddTemplateDefinition(TemplateDefinition templateDefinition)
		{
			if (this._templates == null)
			{
				this._templates = new ArrayList();
			}
			this._templates.Add(templateDefinition);
		}

		// Token: 0x0400018F RID: 399
		private static TemplateDefinition[] emptyTemplateDefinitionArray = new TemplateDefinition[0];

		// Token: 0x04000190 RID: 400
		private string _groupName;

		// Token: 0x04000191 RID: 401
		private Style _groupStyle;

		// Token: 0x04000192 RID: 402
		private ArrayList _templates;
	}
}
