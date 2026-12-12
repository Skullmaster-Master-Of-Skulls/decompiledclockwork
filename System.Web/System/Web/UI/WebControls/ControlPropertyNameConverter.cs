using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides a type converter that retrieves a list of property names for the current control.</summary>
	// Token: 0x0200036D RID: 877
	public class ControlPropertyNameConverter : StringConverter
	{
		// Token: 0x0600286B RID: 10347 RVA: 0x000829E0 File Offset: 0x00080BE0
		private string[] GetPropertyNames(Control control)
		{
			ArrayList arrayList = new ArrayList();
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(control.GetType());
			foreach (object obj in properties)
			{
				PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
				arrayList.Add(propertyDescriptor.Name);
			}
			arrayList.Sort(Comparer.Default);
			return (string[])arrayList.ToArray(typeof(string));
		}

		/// <summary>Returns a collection of property names for the control within a designer that implements <see cref="T:System.ComponentModel.Design.IDesignerHost" /> when provided with a format context.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides a format context that can be used to extract additional information about the environment from which this converter is invoked. This parameter or properties of this parameter can be <see langword="null" />.</param>
		/// <returns>A <see cref="T:System.ComponentModel.TypeConverter.StandardValuesCollection" /> that contains a set of strings representing property names for the current control. If the current control is <see langword="null" />, an empty collection is returned. If the <paramref name="context" /> parameter is <see langword="null" />, <see langword="null" /> is returned.</returns>
		// Token: 0x0600286C RID: 10348 RVA: 0x00082A70 File Offset: 0x00080C70
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			if (context == null)
			{
				return null;
			}
			ControlParameter controlParameter = (ControlParameter)context.Instance;
			string controlID = controlParameter.ControlID;
			if (string.IsNullOrEmpty(controlID))
			{
				return null;
			}
			IDesignerHost designerHost = (IDesignerHost)context.GetService(typeof(IDesignerHost));
			if (designerHost == null)
			{
				return null;
			}
			ComponentCollection components = designerHost.Container.Components;
			Control control = components[controlID] as Control;
			if (control == null)
			{
				return null;
			}
			string[] propertyNames = this.GetPropertyNames(control);
			return new TypeConverter.StandardValuesCollection(propertyNames);
		}

		/// <summary>Returns a value that indicates whether the collection of standard values returned by the <see cref="Overload:System.Web.UI.WebControls.ControlPropertyNameConverter.GetStandardValues" /> method is an exclusive list of possible values, using the specified context.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides a format context that can be used to extract additional information about the environment from which this converter is invoked. This parameter or properties of this parameter can be <see langword="null" />.</param>
		/// <returns>
		///     <see langword="false" /> in all cases, which indicates that the list is not exclusive.</returns>
		// Token: 0x0600286D RID: 10349 RVA: 0x00007722 File Offset: 0x00005922
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return false;
		}

		/// <summary>Returns a value that indicates whether this object supports a standard set of values that can be chosen from a list, using the specified context.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that provides a format context that can be used to extract additional information about the environment from which this converter is invoked. This parameter or properties of this parameter can be <see langword="null" />.</param>
		/// <returns>
		///     <see langword="true" /> if the <paramref name="context" /> parameter is not <see langword="null" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600286E RID: 10350 RVA: 0x000829D2 File Offset: 0x00080BD2
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return context != null;
		}
	}
}
