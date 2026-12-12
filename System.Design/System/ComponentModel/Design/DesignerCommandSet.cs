using System;
using System.Collections;

namespace System.ComponentModel.Design
{
	/// <summary>Represents a base class for design-time tools, not derived from <see cref="T:System.ComponentModel.Design.ComponentDesigner" />, that provide smart tag or designer verb capabilities.</summary>
	// Token: 0x020001AE RID: 430
	public class DesignerCommandSet
	{
		/// <summary>Returns a collection of command objects.</summary>
		/// <param name="name">The type of collection to return, indicating either a <see cref="T:System.ComponentModel.Design.DesignerActionListCollection" /> or a <see cref="T:System.ComponentModel.Design.DesignerVerbCollection" />.</param>
		/// <returns>A collection that contains the specified type - either <see cref="T:System.ComponentModel.Design.DesignerActionList" /> or <see cref="T:System.ComponentModel.Design.DesignerVerb" /> - of command objects. The base implementation always returns <see langword="null" />.</returns>
		// Token: 0x06000FC5 RID: 4037 RVA: 0x00003598 File Offset: 0x00001798
		public virtual ICollection GetCommands(string name)
		{
			return null;
		}

		/// <summary>Gets the collection of all the designer verbs associated with the designed component.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.Design.DesignerVerbCollection" /> that contains the designer verbs for the associated designed component.</returns>
		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000FC6 RID: 4038 RVA: 0x00059D68 File Offset: 0x00057F68
		public DesignerVerbCollection Verbs
		{
			get
			{
				return (DesignerVerbCollection)this.GetCommands("Verbs");
			}
		}

		/// <summary>Gets the collection of all the smart tags associated with the designed component.</summary>
		/// <returns>A <see cref="T:System.ComponentModel.Design.DesignerActionListCollection" /> that contains the smart tags for the associated designed component.</returns>
		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000FC7 RID: 4039 RVA: 0x00059D7A File Offset: 0x00057F7A
		public DesignerActionListCollection ActionLists
		{
			get
			{
				return (DesignerActionListCollection)this.GetCommands("ActionLists");
			}
		}
	}
}
