using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides a type converter that retrieves a list of control IDs in the current container.</summary>
	// Token: 0x0200036C RID: 876
	public class ControlIDConverter : StringConverter
	{
		/// <summary>Returns a value indicating whether the control ID of the specified control is added to the <see cref="T:System.ComponentModel.TypeConverter.StandardValuesCollection" /> that is returned by the <see cref="M:System.Web.UI.WebControls.ControlIDConverter.GetStandardValues(System.ComponentModel.ITypeDescriptorContext)" /> method.</summary>
		/// <param name="control">The control instance to test for inclusion in the <see cref="T:System.ComponentModel.TypeConverter.StandardValuesCollection" />. </param>
		/// <returns>
		///     <see langword="true" /> in all cases.</returns>
		// Token: 0x06002865 RID: 10341 RVA: 0x000097B7 File Offset: 0x000079B7
		protected virtual bool FilterControl(Control control)
		{
			return true;
		}

		// Token: 0x06002866 RID: 10342 RVA: 0x00082894 File Offset: 0x00080A94
		private string[] GetControls(IDesignerHost host, object instance)
		{
			IContainer container = host.Container;
			IComponent component = instance as IComponent;
			if (component != null && component.Site != null)
			{
				container = component.Site.Container;
			}
			if (container == null)
			{
				return null;
			}
			ComponentCollection components = container.Components;
			ArrayList arrayList = new ArrayList();
			foreach (object obj in ((IEnumerable)components))
			{
				IComponent component2 = (IComponent)obj;
				Control control = component2 as Control;
				if (control != null && control != instance && control != host.RootComponent && control.ID != null && control.ID.Length > 0 && this.FilterControl(control))
				{
					arrayList.Add(control.ID);
				}
			}
			arrayList.Sort(Comparer.Default);
			return (string[])arrayList.ToArray(typeof(string));
		}

		/// <summary>Returns a collection of control IDs from the container within the <see cref="T:System.ComponentModel.Design.IDesignerHost" /> when provided with a format context.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides a format context that can be used to extract additional information about the environment from which this converter is invoked. This parameter or properties of this parameter can be <see langword="null" />. </param>
		/// <returns>A <see cref="T:System.ComponentModel.TypeConverter.StandardValuesCollection" /> that holds a set of strings representing the control IDs of the controls in the current container. If no controls are currently contained, an empty collection is returned. If the context is <see langword="null" /> or there is no current container, then <see langword="null" /> is returned.</returns>
		// Token: 0x06002867 RID: 10343 RVA: 0x0008298C File Offset: 0x00080B8C
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			if (context == null)
			{
				return null;
			}
			IDesignerHost designerHost = (IDesignerHost)context.GetService(typeof(IDesignerHost));
			if (designerHost == null)
			{
				return null;
			}
			string[] controls = this.GetControls(designerHost, context.Instance);
			if (controls == null)
			{
				return null;
			}
			return new TypeConverter.StandardValuesCollection(controls);
		}

		/// <summary>Returns a value indicating whether the collection of standard values returned by the <see cref="M:System.Web.UI.WebControls.ControlIDConverter.GetStandardValues(System.ComponentModel.ITypeDescriptorContext)" /> method is an exclusive list of possible values, using the specified context.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides a format context. </param>
		/// <returns>
		///     <see langword="false" /> in all cases.</returns>
		// Token: 0x06002868 RID: 10344 RVA: 0x00007722 File Offset: 0x00005922
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return false;
		}

		/// <summary>Returns a value indicating whether this object supports a standard set of control ID values that can be picked from a list, using the specified context.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides a format context. </param>
		/// <returns>
		///     <see langword="true" /> if <see cref="M:System.Web.UI.WebControls.ControlIDConverter.GetStandardValues(System.ComponentModel.ITypeDescriptorContext)" /> should be called to find a common set of control ID values the object supports; otherwise, <see langword="false" />. This implementation returns <see langword="true" /> if the context is not <see langword="null" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002869 RID: 10345 RVA: 0x000829D2 File Offset: 0x00080BD2
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return context != null;
		}
	}
}
