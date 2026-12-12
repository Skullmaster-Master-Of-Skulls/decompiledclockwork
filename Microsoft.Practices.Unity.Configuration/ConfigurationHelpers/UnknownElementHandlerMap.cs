using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics.CodeAnalysis;
using System.Xml;

namespace Microsoft.Practices.Unity.Configuration.ConfigurationHelpers
{
	/// <summary>
	/// A helper class used to map element tag names to a handler method
	/// used to interpret that element.
	/// </summary>
	/// <typeparam name="TContainingElement"></typeparam>
	// Token: 0x02000018 RID: 24
	[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "Not a collection, only implements IEnumerable to get initialization syntax.")]
	public class UnknownElementHandlerMap<TContainingElement> : IEnumerable<KeyValuePair<string, Action<TContainingElement, XmlReader>>>, IEnumerable where TContainingElement : ConfigurationElement
	{
		/// <summary>
		/// Add method to enable dictionary initializer syntax 
		/// </summary>
		/// <param name="elementName"></param>
		/// <param name="processingAction"></param>
		// Token: 0x060000BA RID: 186 RVA: 0x00004482 File Offset: 0x00002682
		public void Add(string elementName, Action<TContainingElement, XmlReader> processingAction)
		{
			this.elementActionMap.Add(elementName, processingAction);
		}

		/// <summary>
		/// Process an unknown element according to the map entries.
		/// </summary>
		/// <param name="parentElement">Parent element that hit this unknown element.</param>
		/// <param name="elementName">Name of the unknown element.</param>
		/// <param name="reader">XmlReader positioned at start of element.</param>
		/// <returns>true if processed, false if not.</returns>
		// Token: 0x060000BB RID: 187 RVA: 0x00004494 File Offset: 0x00002694
		public bool ProcessElement(TContainingElement parentElement, string elementName, XmlReader reader)
		{
			Action<TContainingElement, XmlReader> action;
			if (this.elementActionMap.TryGetValue(elementName, out action))
			{
				action(parentElement, reader);
				return true;
			}
			return false;
		}

		/// <summary>
		/// Returns an enumerator that iterates through a collection.
		/// </summary>
		/// <returns>
		/// An <see cref="T:System.Collections.IEnumerator" /> object that can be used to iterate through the collection.
		/// </returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x060000BC RID: 188 RVA: 0x000044BC File Offset: 0x000026BC
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		/// <summary>
		/// Returns an enumerator that iterates through the collection.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.Collections.Generic.IEnumerator`1" /> that can be used to iterate through the collection.
		/// </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x060000BD RID: 189 RVA: 0x000044C4 File Offset: 0x000026C4
		public IEnumerator<KeyValuePair<string, Action<TContainingElement, XmlReader>>> GetEnumerator()
		{
			return this.elementActionMap.GetEnumerator();
		}

		// Token: 0x04000029 RID: 41
		private readonly Dictionary<string, Action<TContainingElement, XmlReader>> elementActionMap = new Dictionary<string, Action<TContainingElement, XmlReader>>();
	}
}
