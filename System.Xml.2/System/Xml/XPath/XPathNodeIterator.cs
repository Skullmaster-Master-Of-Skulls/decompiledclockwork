using System;
using System.Collections;
using System.Diagnostics;
using System.Text;

namespace System.Xml.XPath
{
	/// <summary>Provides an iterator over a selected set of nodes.</summary>
	// Token: 0x020002EF RID: 751
	[DebuggerDisplay("Position={CurrentPosition}, Current={debuggerDisplayProxy}")]
	public abstract class XPathNodeIterator : ICloneable, IEnumerable
	{
		/// <summary>Creates a new object that is a copy of the current instance.</summary>
		/// <returns>A new object that is a copy of this instance.</returns>
		// Token: 0x06002D40 RID: 11584 RVA: 0x000EC0F4 File Offset: 0x000EA2F4
		object ICloneable.Clone()
		{
			return this.Clone();
		}

		/// <summary>When overridden in a derived class, returns a clone of this <see cref="T:System.Xml.XPath.XPathNodeIterator" /> object.</summary>
		/// <returns>A new <see cref="T:System.Xml.XPath.XPathNodeIterator" /> object clone of this <see cref="T:System.Xml.XPath.XPathNodeIterator" /> object.</returns>
		// Token: 0x06002D41 RID: 11585
		public abstract XPathNodeIterator Clone();

		/// <summary>When overridden in a derived class, moves the <see cref="T:System.Xml.XPath.XPathNavigator" /> object returned by the <see cref="P:System.Xml.XPath.XPathNodeIterator.Current" /> property to the next node in the selected node set.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Xml.XPath.XPathNavigator" /> object moved to the next node; <see langword="false" /> if there are no more selected nodes.</returns>
		// Token: 0x06002D42 RID: 11586
		public abstract bool MoveNext();

		/// <summary>When overridden in a derived class, gets the <see cref="T:System.Xml.XPath.XPathNavigator" /> object for this <see cref="T:System.Xml.XPath.XPathNodeIterator" />, positioned on the current context node.</summary>
		/// <returns>An <see cref="T:System.Xml.XPath.XPathNavigator" /> object positioned on the context node from which the node set was selected. The <see cref="M:System.Xml.XPath.XPathNodeIterator.MoveNext" /> method must be called to move the <see cref="T:System.Xml.XPath.XPathNodeIterator" /> to the first node in the selected set.</returns>
		// Token: 0x170009F9 RID: 2553
		// (get) Token: 0x06002D43 RID: 11587
		public abstract XPathNavigator Current { get; }

		/// <summary>When overridden in a derived class, gets the index of the current position in the selected set of nodes.</summary>
		/// <returns>The index of the current position.</returns>
		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x06002D44 RID: 11588
		public abstract int CurrentPosition { get; }

		/// <summary>Gets the index of the last node in the selected set of nodes.</summary>
		/// <returns>The index of the last node in the selected set of nodes, or 0 if there are no selected nodes.</returns>
		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x06002D45 RID: 11589 RVA: 0x000EC0FC File Offset: 0x000EA2FC
		public virtual int Count
		{
			get
			{
				if (this.count == -1)
				{
					XPathNodeIterator xpathNodeIterator = this.Clone();
					while (xpathNodeIterator.MoveNext())
					{
					}
					this.count = xpathNodeIterator.CurrentPosition;
				}
				return this.count;
			}
		}

		/// <summary>Returns an <see cref="T:System.Collections.IEnumerator" /> object to iterate through the selected node set.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> object to iterate through the selected node set.</returns>
		// Token: 0x06002D46 RID: 11590 RVA: 0x000EC133 File Offset: 0x000EA333
		public virtual IEnumerator GetEnumerator()
		{
			return new XPathNodeIterator.Enumerator(this);
		}

		// Token: 0x170009FC RID: 2556
		// (get) Token: 0x06002D47 RID: 11591 RVA: 0x000EC13B File Offset: 0x000EA33B
		private object debuggerDisplayProxy
		{
			get
			{
				if (this.Current != null)
				{
					return new XPathNavigator.DebuggerDisplayProxy(this.Current);
				}
				return null;
			}
		}

		// Token: 0x0400137A RID: 4986
		internal int count = -1;

		// Token: 0x020004BF RID: 1215
		private class Enumerator : IEnumerator
		{
			// Token: 0x060031A8 RID: 12712 RVA: 0x00120EF4 File Offset: 0x0011F0F4
			public Enumerator(XPathNodeIterator original)
			{
				this.original = original.Clone();
			}

			// Token: 0x17000A79 RID: 2681
			// (get) Token: 0x060031A9 RID: 12713 RVA: 0x00120F08 File Offset: 0x0011F108
			public virtual object Current
			{
				get
				{
					if (!this.iterationStarted)
					{
						throw new InvalidOperationException(Res.GetString("Sch_EnumNotStarted", new object[] { string.Empty }));
					}
					if (this.current == null)
					{
						throw new InvalidOperationException(Res.GetString("Sch_EnumFinished", new object[] { string.Empty }));
					}
					return this.current.Current.Clone();
				}
			}

			// Token: 0x060031AA RID: 12714 RVA: 0x00120F74 File Offset: 0x0011F174
			public virtual bool MoveNext()
			{
				if (!this.iterationStarted)
				{
					this.current = this.original.Clone();
					this.iterationStarted = true;
				}
				if (this.current == null || !this.current.MoveNext())
				{
					this.current = null;
					return false;
				}
				return true;
			}

			// Token: 0x060031AB RID: 12715 RVA: 0x00120FC0 File Offset: 0x0011F1C0
			public virtual void Reset()
			{
				this.iterationStarted = false;
			}

			// Token: 0x04001F99 RID: 8089
			private XPathNodeIterator original;

			// Token: 0x04001F9A RID: 8090
			private XPathNodeIterator current;

			// Token: 0x04001F9B RID: 8091
			private bool iterationStarted;
		}

		// Token: 0x020004C0 RID: 1216
		private struct DebuggerDisplayProxy
		{
			// Token: 0x060031AC RID: 12716 RVA: 0x00120FC9 File Offset: 0x0011F1C9
			public DebuggerDisplayProxy(XPathNodeIterator nodeIterator)
			{
				this.nodeIterator = nodeIterator;
			}

			// Token: 0x060031AD RID: 12717 RVA: 0x00120FD4 File Offset: 0x0011F1D4
			public override string ToString()
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("Position=");
				stringBuilder.Append(this.nodeIterator.CurrentPosition);
				stringBuilder.Append(", Current=");
				if (this.nodeIterator.Current == null)
				{
					stringBuilder.Append("null");
				}
				else
				{
					stringBuilder.Append('{');
					stringBuilder.Append(new XPathNavigator.DebuggerDisplayProxy(this.nodeIterator.Current).ToString());
					stringBuilder.Append('}');
				}
				return stringBuilder.ToString();
			}

			// Token: 0x04001F9C RID: 8092
			private XPathNodeIterator nodeIterator;
		}
	}
}
