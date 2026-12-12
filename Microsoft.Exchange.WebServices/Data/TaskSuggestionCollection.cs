using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a collection of TaskSuggestion objects.
	/// </summary>
	// Token: 0x0200008C RID: 140
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class TaskSuggestionCollection : ComplexPropertyCollection<TaskSuggestion>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.TaskSuggestionCollection" /> class.
		/// </summary>
		// Token: 0x0600063E RID: 1598 RVA: 0x0001537F File Offset: 0x0001437F
		internal TaskSuggestionCollection()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.TaskSuggestionCollection" /> class.
		/// </summary>
		/// <param name="collection">The collection of objects to include.</param>
		// Token: 0x0600063F RID: 1599 RVA: 0x00015387 File Offset: 0x00014387
		internal TaskSuggestionCollection(IEnumerable<TaskSuggestion> collection)
		{
			if (collection != null)
			{
				collection.ForEach<TaskSuggestion>(new Action<TaskSuggestion>(base.InternalAdd));
			}
		}

		/// <summary>
		/// Creates the complex property.
		/// </summary>
		/// <param name="xmlElementName">Name of the XML element.</param>
		/// <returns>TaskSuggestion.</returns>
		// Token: 0x06000640 RID: 1600 RVA: 0x000153A4 File Offset: 0x000143A4
		internal override TaskSuggestion CreateComplexProperty(string xmlElementName)
		{
			return new TaskSuggestion();
		}

		/// <summary>
		/// Creates the default complex property.
		/// </summary>
		/// <returns>TaskSuggestion.</returns>
		// Token: 0x06000641 RID: 1601 RVA: 0x000153AB File Offset: 0x000143AB
		internal override TaskSuggestion CreateDefaultComplexProperty()
		{
			return new TaskSuggestion();
		}

		/// <summary>
		/// Gets the name of the collection item XML element.
		/// </summary>
		/// <param name="complexProperty">The complex property.</param>
		/// <returns>XML element name.</returns>
		// Token: 0x06000642 RID: 1602 RVA: 0x000153B2 File Offset: 0x000143B2
		internal override string GetCollectionItemXmlElementName(TaskSuggestion complexProperty)
		{
			return "TaskSuggestion";
		}
	}
}
