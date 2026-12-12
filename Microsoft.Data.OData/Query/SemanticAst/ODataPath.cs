using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// A representation of the path portion of an OData URI which is made up of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.ODataPathSegment" />s.
	/// </summary>
	// Token: 0x0200004A RID: 74
	public class ODataPath : ODataAnnotatable, IEnumerable<ODataPathSegment>, IEnumerable
	{
		/// <summary>
		/// Creates a new instance of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.ODataPath" /> containing the given segments.
		/// </summary>
		/// <param name="segments">The segments that make up the path.</param>
		/// <exception cref="M:Microsoft.Data.OData.Error.ArgumentNull(System.String)">Throws if input segments is null.</exception>
		// Token: 0x060001EA RID: 490 RVA: 0x00007A14 File Offset: 0x00005C14
		public ODataPath(IEnumerable<ODataPathSegment> segments)
		{
			ExceptionUtils.CheckArgumentNotNull<IEnumerable<ODataPathSegment>>(segments, "segments");
			this.segments = segments.ToList<ODataPathSegment>();
			if (this.segments.Any<ODataPathSegment>((ODataPathSegment s) => s == null))
			{
				throw Error.ArgumentNull("segments");
			}
		}

		/// <summary>
		/// Creates a new instance of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.ODataPath" /> containing the given segments.
		/// </summary>
		/// <param name="segments">The segments that make up the path.</param>
		/// <exception cref="M:Microsoft.Data.OData.Error.ArgumentNull(System.String)">Throws if input segments is null.</exception>
		// Token: 0x060001EB RID: 491 RVA: 0x00007A73 File Offset: 0x00005C73
		public ODataPath(params ODataPathSegment[] segments)
			: this((IEnumerable<ODataPathSegment>)segments)
		{
		}

		/// <summary>
		/// Gets the first segment in the path. Returns null if the path is empty.
		/// </summary>
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060001EC RID: 492 RVA: 0x00007A81 File Offset: 0x00005C81
		public ODataPathSegment FirstSegment
		{
			get
			{
				if (this.segments.Count != 0)
				{
					return this.segments[0];
				}
				return null;
			}
		}

		/// <summary>
		/// Get the last segment in the path. Returns null if the path is empty.
		/// </summary>
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060001ED RID: 493 RVA: 0x00007A9E File Offset: 0x00005C9E
		public ODataPathSegment LastSegment
		{
			get
			{
				if (this.segments.Count != 0)
				{
					return this.segments[this.segments.Count - 1];
				}
				return null;
			}
		}

		/// <summary>
		/// Get the number of segments in this path.
		/// </summary>
		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060001EE RID: 494 RVA: 0x00007AC7 File Offset: 0x00005CC7
		public int Count
		{
			get
			{
				return this.segments.Count;
			}
		}

		/// <summary>
		/// Get the segments enumerator
		/// </summary>
		/// <returns>The segments enumerator</returns>
		// Token: 0x060001EF RID: 495 RVA: 0x00007AD4 File Offset: 0x00005CD4
		public IEnumerator<ODataPathSegment> GetEnumerator()
		{
			return this.segments.GetEnumerator();
		}

		/// <summary>
		/// get the segments enumerator
		/// </summary>
		/// <returns>The segments enumerator.</returns>
		// Token: 0x060001F0 RID: 496 RVA: 0x00007AE1 File Offset: 0x00005CE1
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		/// <summary>
		/// Walk this path using a translator
		/// </summary>
		/// <typeparam name="T">the return type of the translator</typeparam>
		/// <param name="translator">a user defined translation path</param>
		/// <returns>an enumerable containing user defined objects for each segment</returns>
		// Token: 0x060001F1 RID: 497 RVA: 0x00007B00 File Offset: 0x00005D00
		public IEnumerable<T> WalkWith<T>(PathSegmentTranslator<T> translator)
		{
			return this.segments.Select<ODataPathSegment, T>((ODataPathSegment segment) => segment.Translate<T>(translator));
		}

		/// <summary>
		/// Walk this path using a handler
		/// </summary>
		/// <param name="handler">the handler that will be applied to each segment</param>
		// Token: 0x060001F2 RID: 498 RVA: 0x00007B34 File Offset: 0x00005D34
		public void WalkWith(PathSegmentHandler handler)
		{
			foreach (ODataPathSegment odataPathSegment in this.segments)
			{
				odataPathSegment.Handle(handler);
			}
		}

		/// <summary>
		/// Checks if this path is equal to another path.
		/// </summary>
		/// <param name="other">The other path to compare it to</param>
		/// <returns>True if the two paths are equal</returns>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input other is null.</exception>
		// Token: 0x060001F3 RID: 499 RVA: 0x00007BA8 File Offset: 0x00005DA8
		internal bool Equals(ODataPath other)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataPath>(other, "other");
			return this.segments.Count == other.segments.Count && !this.segments.Where<ODataPathSegment>((ODataPathSegment t, int i) => !t.Equals(other.segments[i])).Any<ODataPathSegment>();
		}

		/// <summary>
		/// Add a segment to this path.
		/// </summary>
		/// <param name="newSegment">the segment to add</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input newSegment is null.</exception>
		// Token: 0x060001F4 RID: 500 RVA: 0x00007C10 File Offset: 0x00005E10
		internal void Add(ODataPathSegment newSegment)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataPathSegment>(newSegment, "newSegment");
			this.segments.Add(newSegment);
		}

		/// <summary>
		/// The segments that make up this path.
		/// </summary>
		// Token: 0x04000081 RID: 129
		private readonly IList<ODataPathSegment> segments;
	}
}
