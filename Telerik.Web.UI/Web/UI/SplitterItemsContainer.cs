using System;
using System.ComponentModel;
using System.Web.UI;

namespace Telerik.Web.UI
{
	// Token: 0x0200088F RID: 2191
	[PersistChildren(true)]
	[ParseChildren(false)]
	public abstract class SplitterItemsContainer : RadWebControl
	{
		/// <summary>
		/// Gets the collection of child items in the <strong>RadSplitter</strong>
		/// control.
		/// </summary>
		/// <value>
		///     A <see cref="T:Telerik.Web.UI.SplitterItemsCollection">SplitterItemsCollection</see> that represents the children within
		///     the <strong>RadSplitter</strong> control. The default is empty collection.
		/// </value>
		/// <remarks>
		/// Use this property to retrieve the child items of the <strong>RadSplitter</strong>
		/// control. You can also use it to programmatically add or remove items.
		/// </remarks>
		/// <example>
		///     The following example demonstrates how to programmatically add items. 
		///     <code lang="CS">
		/// void Page_Load(object sender, EventArgs e)
		/// {
		///     if (!Page.IsPostBack)
		///     {
		///         RadPane pane1 = new RadPane();
		///         RadSplitter1.Items.Add(pane1);
		///
		///         RadSplitbar splitBar1 = new RadSplitBar();
		///         RadSplitter1.Items.Add(splitBar1);
		///
		///         RadPane pane2 = new RadPane();
		///         RadSplitter1.Items.Add(pane2);
		///     }
		/// }
		///     </code>
		/// 	<code lang="VB">
		/// Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
		///     If Not Page.IsPostBack Then
		///         Dim pane1 As RadPane = New RadPane()
		///         RadSplitter1.Items.Add(pane1)
		///
		///         Dim splitBar1 As RadSplitbar = New RadSplitBar()
		///         RadSplitter1.Items.Add(splitBar1)
		///
		///         Dim pane2 As RadPane = New RadPane()
		///         RadSplitter1.Items.Add(pane2)
		///
		///     End If
		/// End Sub
		///     </code>
		/// </example>
		// Token: 0x17001AB4 RID: 6836
		// (get) Token: 0x06005162 RID: 20834 RVA: 0x000FD4C0 File Offset: 0x000FB6C0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("The collection of items in the splitter")]
		public SplitterItemsCollection Items
		{
			get
			{
				return (SplitterItemsCollection)this.Controls;
			}
		}

		// Token: 0x06005163 RID: 20835 RVA: 0x000FD4D0 File Offset: 0x000FB6D0
		public RadPane GetParentPane()
		{
			Control control = this.Parent;
			RadPane radPane = control as RadPane;
			while (control != null && radPane == null)
			{
				control = control.Parent;
				radPane = control as RadPane;
			}
			return radPane;
		}

		// Token: 0x06005164 RID: 20836 RVA: 0x000FD504 File Offset: 0x000FB704
		public SplitterItem GetItemById(string itemId)
		{
			foreach (object obj in this.Items)
			{
				SplitterItem splitterItem = (SplitterItem)obj;
				if (splitterItem.ID.Equals(itemId))
				{
					return splitterItem;
				}
			}
			return null;
		}

		// Token: 0x06005165 RID: 20837 RVA: 0x000FD56C File Offset: 0x000FB76C
		protected override ControlCollection CreateControlCollection()
		{
			return new SplitterItemsCollection(this);
		}

		// Token: 0x06005166 RID: 20838 RVA: 0x000FD574 File Offset: 0x000FB774
		protected override void AddParsedSubObject(object obj)
		{
			SplitterItem splitterItem = obj as SplitterItem;
			if (splitterItem != null)
			{
				this.Items.Add(splitterItem);
			}
		}

		// Token: 0x06005167 RID: 20839
		protected abstract void RegisterInitializeScriptWithScriptManager();

		// Token: 0x06005168 RID: 20840 RVA: 0x000FD598 File Offset: 0x000FB798
		protected virtual void Page_PreRenderComplete(object sender, EventArgs e)
		{
			if (this.Page != null && this.Page.Form != null && this.RegisterWithScriptManager && base.ScriptManager != null && !base.ScriptManager.LoadScriptsBeforeUI)
			{
				this.RegisterInitializeScriptWithScriptManager();
				foreach (object obj in this.Items)
				{
					SplitterItem splitterItem = (SplitterItem)obj;
					if (splitterItem != null)
					{
						splitterItem.RegisterInitializeScriptWithScriptManager();
					}
				}
			}
		}
	}
}
