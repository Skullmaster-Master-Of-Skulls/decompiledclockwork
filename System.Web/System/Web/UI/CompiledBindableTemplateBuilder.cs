using System;
using System.Collections.Specialized;

namespace System.Web.UI
{
	/// <summary>Provides the default implementation of an <see cref="T:System.Web.UI.IBindableTemplate" /> object, which ASP.NET uses whenever it parses two-way data-binding within the templated content of an ASP.NET control such as <see cref="T:System.Web.UI.WebControls.FormView" />. This class cannot be inherited.</summary>
	// Token: 0x0200024C RID: 588
	public sealed class CompiledBindableTemplateBuilder : IBindableTemplate, ITemplate
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.CompiledBindableTemplateBuilder" /> class.</summary>
		/// <param name="buildTemplateMethod">A delegate used to handle the <see cref="M:System.Web.UI.CompiledBindableTemplateBuilder.InstantiateIn(System.Web.UI.Control)" /> method call.</param>
		/// <param name="extractTemplateValuesMethod">A delegate used to handle the <see cref="M:System.Web.UI.CompiledBindableTemplateBuilder.ExtractValues(System.Web.UI.Control)" /> method call.</param>
		// Token: 0x06001B11 RID: 6929 RVA: 0x00054F4B File Offset: 0x0005314B
		public CompiledBindableTemplateBuilder(BuildTemplateMethod buildTemplateMethod, ExtractTemplateValuesMethod extractTemplateValuesMethod)
		{
			this._buildTemplateMethod = buildTemplateMethod;
			this._extractTemplateValuesMethod = extractTemplateValuesMethod;
		}

		/// <summary>Retrieves a set of name/value pairs for values bound using two-way ASP.NET data-binding syntax within the templated content.</summary>
		/// <param name="container">The <see cref="T:System.Web.UI.Control" /> from which to extract name/value pairs, which are passed by the data-bound control to an associated data source control in two-way data-binding scenarios.</param>
		/// <returns>An <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> of name/value pairs. The name represents the name of the data item field specified as the first parameter to bind within templated content. The value is the current value of a property value bound using two-way ASP.NET data-binding syntax.</returns>
		// Token: 0x06001B12 RID: 6930 RVA: 0x00054F61 File Offset: 0x00053161
		public IOrderedDictionary ExtractValues(Control container)
		{
			if (this._extractTemplateValuesMethod != null)
			{
				return this._extractTemplateValuesMethod(container);
			}
			return new OrderedDictionary();
		}

		/// <summary>Defines the <see cref="T:System.Web.UI.Control" /> object that child controls and templates belong to. These child controls are in turn defined within an inline template.</summary>
		/// <param name="container">The <see cref="T:System.Web.UI.Control" /> to contain the controls that are created from the inline template. </param>
		// Token: 0x06001B13 RID: 6931 RVA: 0x00054F7D File Offset: 0x0005317D
		public void InstantiateIn(Control container)
		{
			this._buildTemplateMethod(container);
		}

		// Token: 0x0400187C RID: 6268
		private BuildTemplateMethod _buildTemplateMethod;

		// Token: 0x0400187D RID: 6269
		private ExtractTemplateValuesMethod _extractTemplateValuesMethod;
	}
}
