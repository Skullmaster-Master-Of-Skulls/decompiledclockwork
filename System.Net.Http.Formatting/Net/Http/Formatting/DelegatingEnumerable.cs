using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace System.Net.Http.Formatting
{
	/// <summary> Helper class to serialize &lt;see cref="T:System.Collections.Generic.IEnumerable`1" /&gt; types by delegating them through a concrete implementation."/&amp;gt;. </summary>
	/// <typeparam name="T">The interface implementing  to proxy.</typeparam>
	// Token: 0x0200003F RID: 63
	public sealed class DelegatingEnumerable<T> : IEnumerable<T>, IEnumerable
	{
		/// <summary> Initialize a DelegatingEnumerable. This constructor is necessary for <see cref="T:System.Runtime.Serialization.DataContractSerializer" /> to work. </summary>
		// Token: 0x06000247 RID: 583 RVA: 0x00008B93 File Offset: 0x00006D93
		public DelegatingEnumerable()
		{
			this._source = Enumerable.Empty<T>();
		}

		/// <summary> Initialize a DelegatingEnumerable with an &lt;see cref="T:System.Collections.Generic.IEnumerable`1" /&gt;. This is a helper class to proxy &lt;see cref="T:System.Collections.Generic.IEnumerable`1" /&gt; interfaces for <see cref="T:System.Xml.Serialization.XmlSerializer" />. </summary>
		/// <param name="source">The &lt;see cref="T:System.Collections.Generic.IEnumerable`1" /&gt; instance to get the enumerator from.</param>
		// Token: 0x06000248 RID: 584 RVA: 0x00008BA6 File Offset: 0x00006DA6
		public DelegatingEnumerable(IEnumerable<T> source)
		{
			if (source == null)
			{
				throw Error.ArgumentNull("source");
			}
			this._source = source;
		}

		/// <summary> Get the enumerator of the associated &lt;see cref="T:System.Collections.Generic.IEnumerable`1" /&gt;. </summary>
		/// <returns>The enumerator of the &lt;see cref="T:System.Collections.Generic.IEnumerable`1" /&gt; source.</returns>
		// Token: 0x06000249 RID: 585 RVA: 0x00008BC3 File Offset: 0x00006DC3
		public IEnumerator<T> GetEnumerator()
		{
			return this._source.GetEnumerator();
		}

		/// <summary> This method is not implemented but is required method for serialization to work. Do not use. </summary>
		/// <param name="item">The item to add. Unused.</param>
		// Token: 0x0600024A RID: 586 RVA: 0x00008BD0 File Offset: 0x00006DD0
		public void Add(object item)
		{
			throw new NotImplementedException();
		}

		/// <summary> Get the enumerator of the associated &lt;see cref="T:System.Collections.Generic.IEnumerable`1" /&gt;. </summary>
		/// <returns>The enumerator of the &lt;see cref="T:System.Collections.Generic.IEnumerable`1" /&gt; source.</returns>
		// Token: 0x0600024B RID: 587 RVA: 0x00008BD7 File Offset: 0x00006DD7
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this._source.GetEnumerator();
		}

		// Token: 0x0400009B RID: 155
		private IEnumerable<T> _source;
	}
}
