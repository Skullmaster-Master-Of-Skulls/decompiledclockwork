using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;

namespace Telerik.Web.UI.AsyncUpload
{
	/// <summary>
	/// This Class formats the filter information and
	/// Serializes a FileFilterCollection in a form that
	/// can be directly used with the Flash and Silverlight file dialogs.
	/// </summary>
	// Token: 0x0200006E RID: 110
	public class FilterFormatter : IFilterFormatter
	{
		/// <summary>
		/// Accepts a FileFilterCollection, updates its description field, if the latter is not set,
		/// and returns string array containing the allowed extensions
		/// </summary>
		/// <param name="filters">FileFilterCollection</param>
		/// <returns>Array containing all allowed extensions</returns>
		// Token: 0x06000477 RID: 1143 RVA: 0x0000B92C File Offset: 0x00009B2C
		public string[] Format(FileFilterCollection filters)
		{
			List<string> list = new List<string>();
			foreach (object obj in filters)
			{
				FileFilter fileFilter = (FileFilter)obj;
				if (string.IsNullOrEmpty(fileFilter.Description))
				{
					fileFilter.Description = FileFilter.GetFilter(fileFilter.Extensions, true);
				}
				list.Add(FileFilter.GetFilter(fileFilter.Extensions, false));
			}
			return list.ToArray();
		}

		/// <summary>
		/// Serializes a FileFilterCollection in a form that can be directly used with
		/// the Flash and Silverlight file dialogs.
		/// </summary>
		/// <param name="filters">FileFilterCollection</param>
		/// <param name="format">Boolean value that specifies whether the FileFilterCollection should be formatted first</param>
		/// <returns>Serialized representation of the FileFilterCollection passed as input.</returns>
		// Token: 0x06000478 RID: 1144 RVA: 0x0000B9B8 File Offset: 0x00009BB8
		public string Serialize(FileFilterCollection filters, bool format)
		{
			if (format)
			{
				this.Format(filters);
			}
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			javaScriptSerializer.RegisterConverters(new JavaScriptConverter[]
			{
				new FileFilterConverter()
			});
			return javaScriptSerializer.Serialize(filters);
		}
	}
}
