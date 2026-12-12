using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Security.Permissions;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Provides a component editor for embedded mail object collections in a <see cref="T:System.Web.UI.WebControls.MailDefinition" /> object.</summary>
	// Token: 0x020000C7 RID: 199
	[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	public class EmbeddedMailObjectCollectionEditor : CollectionEditor
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.Design.WebControls.EmbeddedMailObjectCollectionEditor" /> class.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> of the collection to edit.</param>
		// Token: 0x06000690 RID: 1680 RVA: 0x00023ABB File Offset: 0x00021CBB
		public EmbeddedMailObjectCollectionEditor(Type type)
			: base(type)
		{
		}

		/// <summary>Edits the value of the specified object using the specified service provider and context.</summary>
		/// <param name="context">An <see cref="T:System.ComponentModel.ITypeDescriptorContext" /> that is used to gain additional context information.</param>
		/// <param name="provider">An object implementing the <see cref="T:System.IServiceProvider" /> through which editing services can be obtained.</param>
		/// <param name="value">The object to edit the value for.</param>
		/// <returns>The new <paramref name="value" />; otherwise, if the value of the object has not changed, <paramref name="value" /> unchanged.</returns>
		// Token: 0x06000691 RID: 1681 RVA: 0x00023AC4 File Offset: 0x00021CC4
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			object obj;
			try
			{
				context.OnComponentChanging();
				obj = base.EditValue(context, provider, value);
			}
			finally
			{
				context.OnComponentChanged();
			}
			return obj;
		}
	}
}
