using System;
using System.Collections;
using System.ComponentModel;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Telerik.Web.UI
{
	/// <summary>
	/// AjaxSettings collection. 
	/// See <a href="http://docs.telerik.com/devtools/aspnet-ajax/controls/ajax/radajaxmanager/how-to/add-ajaxsettings-programmatically">AjaxSettings</a> for more information.
	/// </summary>
	// Token: 0x02000FCD RID: 4045
	[TypeConverter(typeof(ExpandableObjectConverter))]
	[PersistChildren(false)]
	[ParseChildren(true)]
	public class AjaxSettingsCollection : CollectionBase
	{
		// Token: 0x06009D0A RID: 40202 RVA: 0x0022F248 File Offset: 0x0022D448
		internal string SerializeToJavascript(RadAjaxManager manager)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			int count = base.Count;
			foreach (object obj in this)
			{
				AjaxSetting ajaxSetting = (AjaxSetting)obj;
				stringBuilder.AppendFormat("{0}", ajaxSetting.SerializeToJavascript(manager));
				if (count-- > 1)
				{
					stringBuilder.Append(",");
				}
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		/// <exclude />
		/// <excludetoc />
		// Token: 0x06009D0B RID: 40203 RVA: 0x0022F2EC File Offset: 0x0022D4EC
		public override string ToString()
		{
			return string.Empty;
		}

		/// <summary>
		/// This method adds a new AjaxSetting to the collection by building one from its
		/// parameters.
		/// </summary>
		/// <param name="ajaxifiedControl">The web control to be ajaxified (the initiator of the AJAX request)</param>
		/// <param name="updatedControl">The web control that has to be updated.</param>
		// Token: 0x06009D0C RID: 40204 RVA: 0x0022F2F3 File Offset: 0x0022D4F3
		public void AddAjaxSetting(Control ajaxifiedControl, Control updatedControl)
		{
			this.AddAjaxSetting(ajaxifiedControl, updatedControl, null);
		}

		/// <summary>
		/// This method adds a new AjaxSetting to the collection by building one from its
		/// parameters.
		/// </summary>
		/// <param name="ajaxifiedControl">The web control to be ajaxified (the initiator of the AJAX request).</param>
		/// <param name="updatedControl">The web control that has to be updated.</param>
		/// <param name="loadingPanel">The loading panel which will be shown during the ajax request.</param>
		// Token: 0x06009D0D RID: 40205 RVA: 0x0022F2FE File Offset: 0x0022D4FE
		public void AddAjaxSetting(Control ajaxifiedControl, Control updatedControl, RadAjaxLoadingPanel loadingPanel)
		{
			this.AddAjaxSetting(ajaxifiedControl, updatedControl, loadingPanel, UpdatePanelRenderMode.Block);
		}

		/// <summary>
		/// This method adds a new AjaxSetting to the collection by building one from its
		/// parameters.
		/// </summary>
		/// <param name="ajaxifiedControl">The web control to be ajaxified (the initiator of the AJAX request).</param>
		/// <param name="updatedControl">The web control that has to be updated.</param>
		/// <param name="loadingPanel">The loading panel which will be shown during the ajax request.</param>
		/// <param name="renderMode">The render mode which determines if the rendered content will be 
		/// inside of &lt;div&gt; or &lt;span&gt; HTML element.</param>
		// Token: 0x06009D0E RID: 40206 RVA: 0x0022F30A File Offset: 0x0022D50A
		public void AddAjaxSetting(Control ajaxifiedControl, Control updatedControl, RadAjaxLoadingPanel loadingPanel, UpdatePanelRenderMode renderMode)
		{
			this.AddAjaxSetting(ajaxifiedControl, updatedControl, loadingPanel, renderMode, Unit.Empty);
		}

		/// <summary>
		/// This method adds a new AjaxSetting to the collection by building one from its
		/// parameters.
		/// </summary>
		/// <param name="ajaxifiedControl">The web control to be ajaxified (the initiator of the AJAX request).</param>
		/// <param name="updatedControl">The web control that has to be updated.</param>
		/// <param name="loadingPanel">The loading panel.</param>
		/// <param name="renderMode">The render mode which determines if the rendered content will be 
		/// inside of &lt;div&gt; or &lt;span&gt; HTML element.</param>
		/// <param name="updatePanelHeight">Determines the height of the update panel.</param>
		// Token: 0x06009D0F RID: 40207 RVA: 0x0022F31C File Offset: 0x0022D51C
		public void AddAjaxSetting(Control ajaxifiedControl, Control updatedControl, RadAjaxLoadingPanel loadingPanel, UpdatePanelRenderMode renderMode, Unit updatePanelHeight)
		{
			AjaxSetting ajaxSetting = new AjaxSetting();
			ajaxSetting.AjaxControlID = ajaxifiedControl.UniqueID;
			AjaxUpdatedControl ajaxUpdatedControl = new AjaxUpdatedControl();
			ajaxUpdatedControl.ControlID = updatedControl.UniqueID;
			ajaxUpdatedControl.UpdatePanelRenderMode = renderMode;
			ajaxUpdatedControl.UpdatePanelHeight = updatePanelHeight;
			if (loadingPanel != null)
			{
				ajaxUpdatedControl.LoadingPanelID = loadingPanel.UniqueID;
			}
			else
			{
				ajaxUpdatedControl.LoadingPanelID = string.Empty;
			}
			ajaxSetting.UpdatedControls.Add(ajaxUpdatedControl);
			RadAjaxManager.GetCurrent(ajaxifiedControl.Page).AddedSetting(ajaxifiedControl, updatedControl);
			this.Add(ajaxSetting);
		}

		/// <summary>Default indexer for the collection.</summary>
		// Token: 0x170031B8 RID: 12728
		public AjaxSetting this[int index]
		{
			get
			{
				return base.List[index] as AjaxSetting;
			}
			set
			{
				base.List[index] = value;
			}
		}

		/// <summary>Adds an item to the collection.</summary>
		/// <param name="ajaxSetting">An instance of <see cref="T:Telerik.Web.UI.AjaxSetting">AjaxSetting</see> to be added.</param>
		// Token: 0x06009D12 RID: 40210 RVA: 0x0022F3C2 File Offset: 0x0022D5C2
		public int Add(AjaxSetting ajaxSetting)
		{
			return base.List.Add(ajaxSetting);
		}

		/// <summary>Removes an item from the collection.</summary>
		/// <param name="ajaxSetting">An instance of <see cref="T:Telerik.Web.UI.AjaxSetting">AjaxSetting</see> to be removed</param>
		// Token: 0x06009D13 RID: 40211 RVA: 0x0022F3D0 File Offset: 0x0022D5D0
		public void Remove(AjaxSetting ajaxSetting)
		{
			base.List.Remove(ajaxSetting);
		}

		/// <summary>Checks wether the item is present in the collection.</summary>
		/// <param name="ajaxSetting">An instance of <see cref="T:Telerik.Web.UI.AjaxSetting">AjaxSetting</see></param>
		// Token: 0x06009D14 RID: 40212 RVA: 0x0022F3DE File Offset: 0x0022D5DE
		public bool Contains(AjaxSetting ajaxSetting)
		{
			return base.List.Contains(ajaxSetting);
		}

		/// <summary>Determines the index of the specified item.</summary>
		/// <param name="ajaxSetting">An instance of <see cref="T:Telerik.Web.UI.AjaxSetting">AjaxSetting</see></param>
		// Token: 0x06009D15 RID: 40213 RVA: 0x0022F3EC File Offset: 0x0022D5EC
		public int IndexOf(AjaxSetting ajaxSetting)
		{
			return base.List.IndexOf(ajaxSetting);
		}

		/// <summary>Inserts an item at the specificed index in the collection.</summary>
		/// <param name="index">The index at which the setting will be inserted</param>
		/// <param name="ajaxSetting">An instance of <see cref="T:Telerik.Web.UI.AjaxSetting">AjaxSetting</see></param>
		// Token: 0x06009D16 RID: 40214 RVA: 0x0022F3FA File Offset: 0x0022D5FA
		public void Insert(int index, AjaxSetting ajaxSetting)
		{
			base.List.Insert(index, ajaxSetting);
		}
	}
}
