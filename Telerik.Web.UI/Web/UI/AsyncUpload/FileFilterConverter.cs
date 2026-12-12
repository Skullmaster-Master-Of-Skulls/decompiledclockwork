using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;

namespace Telerik.Web.UI.AsyncUpload
{
	/// <summary>
	/// This class converts the file filtering information.
	/// </summary>
	// Token: 0x0200006C RID: 108
	public class FileFilterConverter : JavaScriptConverter
	{
		/// <summary>
		/// Deserializes the specified dictionary.
		/// </summary>
		/// <param name="dictionary">The dictionary.</param>
		/// <param name="type">The type.</param>
		/// <param name="serializer">The serializer.</param>
		/// <returns></returns>
		// Token: 0x06000471 RID: 1137 RVA: 0x0000B847 File Offset: 0x00009A47
		public override object Deserialize(IDictionary<string, object> dictionary, Type type, JavaScriptSerializer serializer)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// When overridden in a derived class, builds a dictionary of name/value
		/// pairs.
		/// </summary>
		/// <param name="obj">The object to serialize.</param>
		/// <param name="serializer">The object that is responsible for the serialization.</param>
		/// <returns>
		/// An object that contains key/value pairs that represent the object’s
		/// data.
		/// </returns>
		// Token: 0x06000472 RID: 1138 RVA: 0x0000B850 File Offset: 0x00009A50
		public override IDictionary<string, object> Serialize(object obj, JavaScriptSerializer serializer)
		{
			FileFilterCollection fileFilterCollection = obj as FileFilterCollection;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			Stack<Dictionary<string, object>> stack = new Stack<Dictionary<string, object>>();
			foreach (object obj2 in fileFilterCollection)
			{
				FileFilter fileFilter = (FileFilter)obj2;
				stack.Push(new Dictionary<string, object>
				{
					{ "Description", fileFilter.Description },
					{
						"Extensions",
						FileFilter.GetFilter(fileFilter.Extensions, false)
					}
				});
			}
			dictionary["values"] = stack;
			return dictionary;
		}

		/// <summary>
		/// When overridden in a derived class, gets a collection of the supported
		/// types.
		/// </summary>
		/// <returns>An object that implements <see cref="T:System.Collections.Generic.IEnumerable`1" />
		/// that represents the types supported by the converter.</returns>
		/// <value></value>
		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x0000B900 File Offset: 0x00009B00
		public override IEnumerable<Type> SupportedTypes
		{
			get
			{
				return new Type[] { typeof(FileFilterCollection) };
			}
		}
	}
}
