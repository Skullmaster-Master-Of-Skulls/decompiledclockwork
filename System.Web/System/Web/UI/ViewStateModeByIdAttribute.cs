using System;
using System.Collections;
using System.ComponentModel;

namespace System.Web.UI
{
	/// <summary>Defines the metadata attribute that ASP.NET server controls use to specify whether they participate in loading view-state information by <see cref="P:System.Web.UI.Control.ID" />. This class cannot be inherited.</summary>
	// Token: 0x0200032C RID: 812
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class ViewStateModeByIdAttribute : Attribute
	{
		// Token: 0x060025D8 RID: 9688 RVA: 0x0007C910 File Offset: 0x0007AB10
		internal static bool IsEnabled(Type type)
		{
			if (!ViewStateModeByIdAttribute._viewStateIdTypes.ContainsKey(type))
			{
				AttributeCollection attributes = TypeDescriptor.GetAttributes(type);
				ViewStateModeByIdAttribute viewStateModeByIdAttribute = (ViewStateModeByIdAttribute)attributes[typeof(ViewStateModeByIdAttribute)];
				ViewStateModeByIdAttribute._viewStateIdTypes[type] = viewStateModeByIdAttribute != null;
			}
			return (bool)ViewStateModeByIdAttribute._viewStateIdTypes[type];
		}

		// Token: 0x04001D9F RID: 7583
		private static Hashtable _viewStateIdTypes = Hashtable.Synchronized(new Hashtable());
	}
}
