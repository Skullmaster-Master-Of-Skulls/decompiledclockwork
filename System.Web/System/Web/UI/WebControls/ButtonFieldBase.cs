using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	/// <summary>Serves as the abstract base class for button fields, such as the <see cref="T:System.Web.UI.WebControls.ButtonField" /> or <see cref="T:System.Web.UI.WebControls.CommandField" /> class. The <see cref="T:System.Web.UI.WebControls.ButtonFieldBase" /> class provides the methods and properties that are common to all button fields.</summary>
	// Token: 0x0200038A RID: 906
	public abstract class ButtonFieldBase : DataControlField
	{
		/// <summary>Gets or sets the button type to display in the button field.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.ButtonType" /> values. The default is <see langword="ButtonType.Link" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value for the <see cref="P:System.Web.UI.WebControls.ButtonFieldBase.ButtonType" /> property is not one of the <see cref="T:System.Web.UI.WebControls.ButtonType" /> values. </exception>
		// Token: 0x17000BBC RID: 3004
		// (get) Token: 0x06002A30 RID: 10800 RVA: 0x000887EC File Offset: 0x000869EC
		// (set) Token: 0x06002A31 RID: 10801 RVA: 0x00088818 File Offset: 0x00086A18
		[WebCategory("Appearance")]
		[DefaultValue(ButtonType.Link)]
		[WebSysDescription("ButtonFieldBase_ButtonType")]
		public virtual ButtonType ButtonType
		{
			get
			{
				object obj = base.ViewState["ButtonType"];
				if (obj != null)
				{
					return (ButtonType)obj;
				}
				return ButtonType.Link;
			}
			set
			{
				if (value < ButtonType.Button || value > ButtonType.Link)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				object obj = base.ViewState["ButtonType"];
				if (obj == null || (ButtonType)obj != value)
				{
					base.ViewState["ButtonType"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether validation is performed when a button in a <see cref="T:System.Web.UI.WebControls.ButtonFieldBase" /> object is clicked.</summary>
		/// <returns>
		///     <see langword="true" /> to perform validation when a button in a <see cref="T:System.Web.UI.WebControls.ButtonFieldBase" /> is clicked; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x06002A32 RID: 10802 RVA: 0x00088874 File Offset: 0x00086A74
		// (set) Token: 0x06002A33 RID: 10803 RVA: 0x000888A0 File Offset: 0x00086AA0
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		[WebSysDescription("ButtonFieldBase_CausesValidation")]
		public virtual bool CausesValidation
		{
			get
			{
				object obj = base.ViewState["CausesValidation"];
				return obj != null && (bool)obj;
			}
			set
			{
				object obj = base.ViewState["CausesValidation"];
				if (obj == null || (bool)obj != value)
				{
					base.ViewState["CausesValidation"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether the header section is displayed in a <see cref="T:System.Web.UI.WebControls.ButtonFieldBase" /> object.</summary>
		/// <returns>
		///     <see langword="true" /> to show the header section; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x06002A34 RID: 10804 RVA: 0x000888E8 File Offset: 0x00086AE8
		// (set) Token: 0x06002A35 RID: 10805 RVA: 0x00088914 File Offset: 0x00086B14
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		[WebSysDescription("DataControlField_ShowHeader")]
		public override bool ShowHeader
		{
			get
			{
				object obj = base.ViewState["ShowHeader"];
				return obj != null && (bool)obj;
			}
			set
			{
				object obj = base.ViewState["ShowHeader"];
				if (obj == null || (bool)obj != value)
				{
					base.ViewState["ShowHeader"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets the name of the group of validation controls to validate when a button in a <see cref="T:System.Web.UI.WebControls.ButtonFieldBase" /> object is clicked.</summary>
		/// <returns>The name of the validation group to validate when a button in a <see cref="T:System.Web.UI.WebControls.ButtonFieldBase" /> is clicked. The default is an empty string (""), which indicates that the <see cref="P:System.Web.UI.WebControls.ButtonFieldBase.ValidationGroup" /> property is not set.</returns>
		// Token: 0x17000BBF RID: 3007
		// (get) Token: 0x06002A36 RID: 10806 RVA: 0x0008895C File Offset: 0x00086B5C
		// (set) Token: 0x06002A37 RID: 10807 RVA: 0x00088989 File Offset: 0x00086B89
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("ButtonFieldBase_ValidationGroup")]
		public virtual string ValidationGroup
		{
			get
			{
				object obj = base.ViewState["ValidationGroup"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (!object.Equals(value, base.ViewState["ValidationGroup"]))
				{
					base.ViewState["ValidationGroup"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Copies the properties of the current object that is derived from the <see cref="T:System.Web.UI.WebControls.ButtonFieldBase" /> class to the specified <see cref="T:System.Web.UI.WebControls.DataControlField" /> object.</summary>
		/// <param name="newField">The <see cref="T:System.Web.UI.WebControls.DataControlField" /> to which to copy the properties of the current <see cref="T:System.Web.UI.WebControls.ButtonFieldBase" />.</param>
		// Token: 0x06002A38 RID: 10808 RVA: 0x000889BA File Offset: 0x00086BBA
		protected override void CopyProperties(DataControlField newField)
		{
			((ButtonFieldBase)newField).ButtonType = this.ButtonType;
			((ButtonFieldBase)newField).CausesValidation = this.CausesValidation;
			((ButtonFieldBase)newField).ValidationGroup = this.ValidationGroup;
			base.CopyProperties(newField);
		}
	}
}
