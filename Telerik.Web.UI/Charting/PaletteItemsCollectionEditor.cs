using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Diagnostics.CodeAnalysis;

namespace Telerik.Charting
{
	/// <summary>
	/// Supporting class for Visual Studio design mode.
	/// Used for palette items collection changes
	/// </summary>
	// Token: 0x02001759 RID: 5977
	internal class PaletteItemsCollectionEditor : CollectionEditor
	{
		/// <summary>
		/// Create new instance of FiguresEditor class
		/// </summary>
		/// <param name="type">Type</param>
		// Token: 0x0600E8F9 RID: 59641 RVA: 0x003454A0 File Offset: 0x003436A0
		[SuppressMessage("Microsoft.Security", "CA2116:AptcaMethodsShouldOnlyCallAptcaMethods")]
		public PaletteItemsCollectionEditor(Type type)
			: base(type)
		{
		}

		/// <summary>
		/// Call when value change
		/// </summary>
		/// <param name="context">Object which provide contextual information about a component</param>
		/// <param name="isp">Object which define a mechanism for retrieving a service object</param>
		/// <param name="value">Value</param>
		/// <returns>New value</returns>
		// Token: 0x0600E8FA RID: 59642 RVA: 0x003454A9 File Offset: 0x003436A9
		[SuppressMessage("Microsoft.Security", "CA2116:AptcaMethodsShouldOnlyCallAptcaMethods")]
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider isp, object value)
		{
			this._palette = (Palette)context.Instance;
			return base.EditValue(context, isp, value);
		}

		/// <summary>
		/// Return collection to previous state
		/// </summary>
		/// <returns>Custom figures collection </returns>
		// Token: 0x0600E8FB RID: 59643 RVA: 0x003454C8 File Offset: 0x003436C8
		protected override object CreateInstance(Type itemType)
		{
			int num = 1;
			bool flag;
			do
			{
				flag = true;
				foreach (PaletteItem paletteItem in this._palette.Items)
				{
					if (object.Equals(paletteItem.Name, "PaletteItem " + num))
					{
						flag = false;
						num++;
						break;
					}
				}
			}
			while (!flag);
			return new PaletteItem
			{
				Name = "PaletteItem " + num
			};
		}

		/// <summary>
		/// Palette for changing
		/// </summary>
		// Token: 0x04004305 RID: 17157
		private Palette _palette;
	}
}
