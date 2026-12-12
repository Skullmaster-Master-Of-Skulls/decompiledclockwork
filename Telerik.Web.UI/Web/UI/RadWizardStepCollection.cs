using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Web.UI;

namespace Telerik.Web.UI
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x0200099F RID: 2463
	public class RadWizardStepCollection : ControlCollection
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Telerik.Web.UI.RadWizardStepCollection" /> class.
		/// </summary>
		/// <param name="wizard">The wizard.</param>
		// Token: 0x06005DF7 RID: 24055 RVA: 0x0011F4F5 File Offset: 0x0011D6F5
		public RadWizardStepCollection(RadWizard wizard)
			: base(wizard)
		{
		}

		/// <summary>
		/// Adds the specified wizard step.
		/// </summary>
		/// <param name="wizardStep">The wizard step.</param>
		// Token: 0x06005DF8 RID: 24056 RVA: 0x0011F4FE File Offset: 0x0011D6FE
		public void Add(RadWizardStep wizardStep)
		{
			base.Add(wizardStep);
		}

		/// <summary>
		/// Inserts the specified index.
		/// </summary>
		/// <param name="index">The index.</param>
		/// <param name="wizardStep">The wizard step.</param>
		// Token: 0x06005DF9 RID: 24057 RVA: 0x0011F507 File Offset: 0x0011D707
		public void Insert(int index, RadWizardStep wizardStep)
		{
			base.AddAt(index, wizardStep);
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x06005DFA RID: 24058 RVA: 0x0011F514 File Offset: 0x0011D714
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override void Add(Control child)
		{
			RadWizardStep radWizardStep = child as RadWizardStep;
			if (radWizardStep == null)
			{
				throw new ArgumentException("RadWizardStepCollection must contain WizardStep objects");
			}
			this.Add(radWizardStep);
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x06005DFB RID: 24059 RVA: 0x0011F540 File Offset: 0x0011D740
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override void AddAt(int index, Control child)
		{
			RadWizardStep radWizardStep = child as RadWizardStep;
			if (radWizardStep == null)
			{
				throw new ArgumentException("RadWizardStepCollection must contain WizardStep objects");
			}
			this.Insert(index, radWizardStep);
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x06005DFC RID: 24060 RVA: 0x0011F56A File Offset: 0x0011D76A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int IndexOf(Control value)
		{
			return base.IndexOf(value);
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x06005DFD RID: 24061 RVA: 0x0011F573 File Offset: 0x0011D773
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override void Remove(Control value)
		{
			base.Remove(value);
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x06005DFE RID: 24062 RVA: 0x0011F57C File Offset: 0x0011D77C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Contains(Control c)
		{
			return base.Contains(c);
		}

		/// <summary>
		/// Removes the specified wizard step.
		/// </summary>
		/// <param name="wizardStep">The wizard step.</param>
		// Token: 0x06005DFF RID: 24063 RVA: 0x0011F585 File Offset: 0x0011D785
		public void Remove(RadWizardStep wizardStep)
		{
			base.Remove(wizardStep);
		}

		/// <summary>
		/// Removes the <see cref="T:Telerik.Web.UI.RadWizardStep" /> object at the specified index 
		/// from the current <see cref="T:Telerik.Web.UI.RadWizardStepCollection" />.
		/// </summary>
		/// <param name="index">The zero-based index of the item to remove.</param>
		// Token: 0x06005E00 RID: 24064 RVA: 0x0011F58E File Offset: 0x0011D78E
		public new void RemoveAt(int index)
		{
			this.Remove(this[index]);
		}

		/// <summary>
		/// Indexes the of.
		/// </summary>
		/// <param name="wizardStep">The wizard step.</param>
		/// <returns></returns>
		// Token: 0x06005E01 RID: 24065 RVA: 0x0011F59D File Offset: 0x0011D79D
		public int IndexOf(RadWizardStep wizardStep)
		{
			return base.IndexOf(wizardStep);
		}

		/// <summary>
		///     Gets the <see cref="T:Telerik.Web.UI.RadWizardStep">RadWizardStep</see> at the specified index in the
		///     collection.
		/// </summary>
		/// <remarks>
		/// 	Use this indexer to get a <see cref="T:Telerik.Web.UI.RadWizardStep">RadWizardStep</see> from the collection at
		///     the specified index, using array notation.
		/// </remarks>
		/// <param name="index">
		/// 	The zero-based index of the <see cref="T:Telerik.Web.UI.RadWizardStep">RadWizardStep</see> to retrieve from the
		/// 	collection.
		/// </param>
		// Token: 0x17001EF8 RID: 7928
		public RadWizardStep this[int index]
		{
			[DebuggerStepThrough]
			get
			{
				return (RadWizardStep)base[index];
			}
		}
	}
}
