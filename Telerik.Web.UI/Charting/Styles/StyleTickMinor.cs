using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Web.UI;

namespace Telerik.Charting.Styles
{
	/// <summary>
	/// Minor ticks style
	/// </summary>
	// Token: 0x020017F0 RID: 6128
	[PersistChildren(false)]
	[TypeConverter(typeof(ExpandableObjectConverter))]
	[ParseChildren(true)]
	public class StyleTickMinor : StyleTick
	{
		/// <summary>
		/// Minor ticks count between the two major ticks
		/// </summary>
		// Token: 0x17004831 RID: 18481
		// (get) Token: 0x0600EE82 RID: 61058 RVA: 0x003650EC File Offset: 0x003632EC
		// (set) Token: 0x0600EE83 RID: 61059 RVA: 0x00365111 File Offset: 0x00363311
		[DefaultValue(typeof(int), "3")]
		[NotifyParentProperty(true)]
		public int MinorTickCount
		{
			get
			{
				return (int)(base.ViewState["MinorTickCount"] ?? DefaultValues.DEFAULT_MINOR_TICK_COUNT);
			}
			set
			{
				base.ViewState["MinorTickCount"] = value;
			}
		}

		/// <summary>
		/// Specifies the Length of tick
		/// </summary>
		// Token: 0x17004832 RID: 18482
		// (get) Token: 0x0600EE84 RID: 61060 RVA: 0x00365129 File Offset: 0x00363329
		// (set) Token: 0x0600EE85 RID: 61061 RVA: 0x0036514A File Offset: 0x0036334A
		[DefaultValue(2)]
		[NotifyParentProperty(true)]
		[SkinnableProperty]
		public override int Length
		{
			get
			{
				return (int)(base.ViewState["Length"] ?? 2);
			}
			set
			{
				base.Length = value;
			}
		}

		/// <summary>
		/// Gets the property value by its name
		/// </summary>
		/// <param name="name">Name of the property</param>
		/// <returns>Object or null</returns>
		// Token: 0x17004833 RID: 18483
		internal override object this[StyleProperties name]
		{
			get
			{
				if (name == StyleProperties.MinorTickCount)
				{
					return this.MinorTickCount;
				}
				return base[name];
			}
		}

		/// <summary>
		/// Creates a new class instance
		/// </summary>
		// Token: 0x0600EE87 RID: 61063 RVA: 0x0036517B File Offset: 0x0036337B
		public StyleTickMinor()
		{
		}

		/// <summary>
		/// Creates a new class instance
		/// </summary>
		/// <param name="count">Minor ticks count</param>
		// Token: 0x0600EE88 RID: 61064 RVA: 0x00365183 File Offset: 0x00363383
		public StyleTickMinor(int count)
			: this()
		{
			this.MinorTickCount = count;
		}

		/// <summary>
		/// Creates a new class instance
		/// </summary>
		/// <param name="visible">Visibility value</param>
		// Token: 0x0600EE89 RID: 61065 RVA: 0x00365192 File Offset: 0x00363392
		[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
		public StyleTickMinor(bool visible)
			: this()
		{
			this.Visible = visible;
		}

		/// <summary>
		/// Creates a new class instance
		/// </summary>
		/// <param name="visible">Minor tick visibility</param>
		/// <param name="length">Minor tick length</param>
		/// <param name="count">Minor ticks count between two major ticks</param>
		// Token: 0x0600EE8A RID: 61066 RVA: 0x003651A1 File Offset: 0x003633A1
		public StyleTickMinor(bool visible, int length, int count)
			: this(visible)
		{
			base.Length = length;
			this.MinorTickCount = count;
		}

		/// <summary>
		/// Sets the default values for a properties
		/// </summary>
		// Token: 0x0600EE8B RID: 61067 RVA: 0x003651B8 File Offset: 0x003633B8
		internal override void Reset()
		{
			base.Reset();
			base.Length = 2;
			base.Visible = true;
			this.MinorTickCount = DefaultValues.DEFAULT_MINOR_TICK_COUNT;
		}
	}
}
