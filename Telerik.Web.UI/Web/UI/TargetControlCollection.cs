using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// A collection of TargetControl instances.
	/// </summary>
	// Token: 0x02000EFF RID: 3839
	public class TargetControlCollection : StronglyTypedStateManagedCollection<TargetControl>
	{
		/// <summary>
		/// Adds a passed Target control reference to the collection.
		/// </summary>
		/// <param name="control">A TargetControl object to add to the collection.</param>
		// Token: 0x060091C2 RID: 37314 RVA: 0x0020CCD5 File Offset: 0x0020AED5
		public new virtual void Add(TargetControl control)
		{
			base.Add(control);
		}

		/// <summary>
		/// Adds a TargetControl with the provided string ID to the collection.
		/// </summary>
		/// <param name="id">A string representing the control ID.</param>
		// Token: 0x060091C3 RID: 37315 RVA: 0x0020CCE0 File Offset: 0x0020AEE0
		public virtual void Add(string id)
		{
			TargetControl targetControl = new TargetControl(id);
			base.Add(targetControl);
		}

		/// <summary>
		/// Adds a TargetControl with the provided string ID to the collection and sets it a Skin value.
		/// </summary>
		/// <param name="id">A string representing the control ID.</param>
		/// <param name="value">A string representing the applied Skin.</param>
		// Token: 0x060091C4 RID: 37316 RVA: 0x0020CCFC File Offset: 0x0020AEFC
		public virtual void Add(string id, string value)
		{
			TargetControl targetControl = new TargetControl(id, value);
			base.Add(targetControl);
		}

		/// <summary>
		/// Adds a TargetControl with the provided string ID to the collection and sets it a Skin value.
		/// </summary>
		/// <param name="id">A string representing the control ID.</param>
		/// <param name="value">A string representing the applied Skin.</param>
		/// <param name="enabled">A boolean value indicating whether skinning should be enabled.</param>
		// Token: 0x060091C5 RID: 37317 RVA: 0x0020CD18 File Offset: 0x0020AF18
		public virtual void Add(string id, string value, bool enabled)
		{
			TargetControl targetControl = new TargetControl(id, value, enabled);
			base.Add(targetControl);
		}

		/// <summary>
		/// Adds a TargetControl to the collection providing the type of RadControls that will be skinned
		/// along with a string value representing the Skin value.
		/// </summary>
		/// <param name="type">A ControlTypeToApplySkin value, representing the type of controls that will be skinned.</param>
		/// <param name="skin">A string representing the applied Skin.</param>
		// Token: 0x060091C6 RID: 37318 RVA: 0x0020CD38 File Offset: 0x0020AF38
		public virtual void Add(ControlTypeToApplySkin type, string skin)
		{
			TargetControl targetControl = new TargetControl(type, skin);
			base.Add(targetControl);
		}

		/// <summary>
		/// Returns a string value representing the skin to be applied to a given type of control.
		/// </summary>
		/// <param name="skinnableControl">An ISkinnableControl to check the skin for.</param>
		/// <returns>A string representing the resolved skin.</returns>
		// Token: 0x060091C7 RID: 37319 RVA: 0x0020CD54 File Offset: 0x0020AF54
		public string ContainsType(ISkinnableControl skinnableControl)
		{
			string text = string.Empty;
			foreach (object obj in base.List)
			{
				TargetControl targetControl = (TargetControl)obj;
				text = targetControl.ShouldApplySkinToControlType(skinnableControl);
				if (!string.IsNullOrEmpty(text))
				{
					break;
				}
			}
			return text;
		}

		// Token: 0x060091C8 RID: 37320 RVA: 0x0020CDC0 File Offset: 0x0020AFC0
		protected override void SetDirtyObject(object o)
		{
			if (o is TargetControl)
			{
				((StateManager)o).SetDirty();
			}
		}
	}
}
