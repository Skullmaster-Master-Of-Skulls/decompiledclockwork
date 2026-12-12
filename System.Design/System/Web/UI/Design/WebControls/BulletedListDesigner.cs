using System;
using System.Collections;

namespace System.Web.UI.Design.WebControls
{
	/// <summary>Used to provide design-time support in a visual designer for the <see cref="T:System.Web.UI.WebControls.BulletedList" /> Web server control.</summary>
	// Token: 0x020000A1 RID: 161
	public class BulletedListDesigner : ListControlDesigner
	{
		/// <summary>Gets a value indicating whether the designer should use a temporary copy rather than the actual control that is associated with the designer to generate the design-time markup.</summary>
		/// <returns>Always <see langword="true" />.</returns>
		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060004F1 RID: 1265 RVA: 0x00003B0F File Offset: 0x00001D0F
		protected override bool UsePreviewControl
		{
			get
			{
				return true;
			}
		}

		/// <summary>Allows the designer to filter the set of events that the associated control will expose at design time.</summary>
		/// <param name="events">The <see cref="T:System.Collections.IDictionary" /> that contains the <see cref="T:System.ComponentModel.EventDescriptor" /> objects representing the events of the control. The keys in the <see cref="T:System.Collections.IDictionary" /> are event names.</param>
		// Token: 0x060004F2 RID: 1266 RVA: 0x00016D68 File Offset: 0x00014F68
		protected override void PostFilterEvents(IDictionary events)
		{
			base.PostFilterEvents(events);
			events.Remove("SelectedIndexChanged");
		}
	}
}
