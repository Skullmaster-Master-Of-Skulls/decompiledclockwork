using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	/// <summary>Creates an instance of a particular type of property from a drop-down box within the <see cref="T:System.Windows.Forms.PropertyGrid" />.</summary>
	// Token: 0x0200056B RID: 1387
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public abstract class InstanceCreationEditor
	{
		/// <summary>Gets the specified text.</summary>
		/// <returns>The specified text.</returns>
		// Token: 0x17000CA1 RID: 3233
		// (get) Token: 0x060033A5 RID: 13221 RVA: 0x000E370C File Offset: 0x000E190C
		public virtual string Text
		{
			get
			{
				return SR.GetString("InstanceCreationEditorDefaultText");
			}
		}

		/// <summary>When overridden in a derived class, returns an instance of the specified type.</summary>
		/// <param name="context">The context information.</param>
		/// <param name="instanceType">The specified type.</param>
		/// <returns>An instance of the specified type or <see langword="null" />.</returns>
		// Token: 0x060033A6 RID: 13222
		public abstract object CreateInstance(ITypeDescriptorContext context, Type instanceType);
	}
}
