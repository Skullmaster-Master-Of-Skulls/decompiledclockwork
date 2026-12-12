using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel.Design;
using System.Web.Util;

namespace System.Web.UI
{
	/// <summary>Supports page parsing of data-bound controls that automatically bind to an ASP.NET data source control within templated content sections. This class cannot be inherited.</summary>
	// Token: 0x0200024A RID: 586
	public sealed class BindableTemplateBuilder : TemplateBuilder, IBindableTemplate, ITemplate
	{
		// Token: 0x06001B08 RID: 6920 RVA: 0x00054D10 File Offset: 0x00052F10
		private IOrderedDictionary ExtractTemplateValuesMethod(Control container)
		{
			OrderedDictionary orderedDictionary = new OrderedDictionary();
			if (this != null)
			{
				this.ExtractTemplateValuesRecursive(this.SubBuilders, orderedDictionary, container);
			}
			return orderedDictionary;
		}

		// Token: 0x06001B09 RID: 6921 RVA: 0x00054D38 File Offset: 0x00052F38
		private void ExtractTemplateValuesRecursive(ArrayList subBuilders, OrderedDictionary table, Control container)
		{
			foreach (object obj in subBuilders)
			{
				ControlBuilder controlBuilder = obj as ControlBuilder;
				if (controlBuilder != null)
				{
					ICollection collection;
					if (!controlBuilder.HasFilteredBoundEntries)
					{
						collection = controlBuilder.BoundPropertyEntries;
					}
					else
					{
						ServiceContainer serviceContainer = new ServiceContainer();
						serviceContainer.AddService(typeof(IFilterResolutionService), controlBuilder.TemplateControl);
						try
						{
							controlBuilder.SetServiceProvider(serviceContainer);
							collection = controlBuilder.GetFilteredPropertyEntrySet(controlBuilder.BoundPropertyEntries);
						}
						finally
						{
							controlBuilder.SetServiceProvider(null);
						}
					}
					string text = null;
					Control control = null;
					foreach (object obj2 in collection)
					{
						BoundPropertyEntry boundPropertyEntry = (BoundPropertyEntry)obj2;
						if (boundPropertyEntry.TwoWayBound)
						{
							bool flag = string.Compare(text, boundPropertyEntry.ControlID, StringComparison.Ordinal) != 0;
							text = boundPropertyEntry.ControlID;
							if (flag)
							{
								control = container.FindControl(boundPropertyEntry.ControlID);
								if (control == null || !boundPropertyEntry.ControlType.IsInstanceOfType(control))
								{
									continue;
								}
							}
							string text2;
							object obj3 = PropertyMapper.LocatePropertyObject(control, boundPropertyEntry.Name, out text2, base.InDesigner);
							table[boundPropertyEntry.FieldName] = FastPropertyAccessor.GetProperty(obj3, text2, base.InDesigner);
						}
					}
					this.ExtractTemplateValuesRecursive(controlBuilder.SubBuilders, table, container);
				}
			}
		}

		/// <summary>Retrieves a set of name/value pairs for values that are bound using two-way ASP.NET data-binding syntax within the templated content at design-time and in no-compile pages.</summary>
		/// <param name="container">The <see cref="T:System.Web.UI.Control" /> from which to extract name/value pairs, which are passed by the data-bound control to an associated data source control in two-way data-binding scenarios.</param>
		/// <returns>An <see cref="T:System.Collections.Specialized.IOrderedDictionary" /> of name/value pairs, where the name represents the data item field specified as the first parameter to bind within the templated content and the value is the current value of a property value bound using two-way ASP.NET data-binding syntax.</returns>
		// Token: 0x06001B0A RID: 6922 RVA: 0x00054EFC File Offset: 0x000530FC
		public IOrderedDictionary ExtractValues(Control container)
		{
			if (this._extractTemplateValuesMethod != null && !base.InDesigner)
			{
				return this._extractTemplateValuesMethod(container);
			}
			return new OrderedDictionary();
		}

		/// <summary>Notifies the <see cref="T:System.Web.UI.BindableTemplateBuilder" /> object that it is being added to a parent control builder.</summary>
		/// <param name="parentBuilder">The <see cref="T:System.Web.UI.BindableTemplateBuilder" /> to which to add the current builder. </param>
		// Token: 0x06001B0B RID: 6923 RVA: 0x00054F20 File Offset: 0x00053120
		public override void OnAppendToParentBuilder(ControlBuilder parentBuilder)
		{
			base.OnAppendToParentBuilder(parentBuilder);
			if (base.HasTwoWayBoundProperties)
			{
				this._extractTemplateValuesMethod = new ExtractTemplateValuesMethod(this.ExtractTemplateValuesMethod);
			}
		}

		// Token: 0x0400187B RID: 6267
		private ExtractTemplateValuesMethod _extractTemplateValuesMethod;
	}
}
