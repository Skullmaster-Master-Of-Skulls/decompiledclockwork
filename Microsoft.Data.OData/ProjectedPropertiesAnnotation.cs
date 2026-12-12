using System;
using System.Collections.Generic;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Annotation which stores a list of projected properties for an entry.
	/// </summary>
	// Token: 0x02000242 RID: 578
	public sealed class ProjectedPropertiesAnnotation
	{
		/// <summary>Initializes a new instance of the <see cref="T:Microsoft.Data.OData.ProjectedPropertiesAnnotation" /> class.</summary>
		/// <param name="projectedPropertyNames">The enumeration of projected property names.</param>
		// Token: 0x06001278 RID: 4728 RVA: 0x00045983 File Offset: 0x00043B83
		public ProjectedPropertiesAnnotation(IEnumerable<string> projectedPropertyNames)
		{
			ExceptionUtils.CheckArgumentNotNull<IEnumerable<string>>(projectedPropertyNames, "projectedPropertyNames");
			this.projectedProperties = new HashSet<string>(projectedPropertyNames, StringComparer.Ordinal);
		}

		/// <summary>
		/// Constructor.
		/// </summary>
		// Token: 0x06001279 RID: 4729 RVA: 0x000459A7 File Offset: 0x00043BA7
		internal ProjectedPropertiesAnnotation()
		{
			this.projectedProperties = new HashSet<string>(StringComparer.Ordinal);
		}

		/// <summary>
		/// Projected properties annotation with no properties projected.
		/// </summary>
		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x0600127A RID: 4730 RVA: 0x000459BF File Offset: 0x00043BBF
		internal static ProjectedPropertiesAnnotation EmptyProjectedPropertiesInstance
		{
			get
			{
				return ProjectedPropertiesAnnotation.emptyProjectedPropertiesMarker;
			}
		}

		/// <summary>
		/// Projected properties annotation with all properties projected.
		/// </summary>
		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x0600127B RID: 4731 RVA: 0x000459C6 File Offset: 0x00043BC6
		internal static ProjectedPropertiesAnnotation AllProjectedPropertiesInstance
		{
			get
			{
				return ProjectedPropertiesAnnotation.allProjectedPropertiesMarker;
			}
		}

		/// <summary>
		/// The set of projected property names.
		/// </summary>
		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x0600127C RID: 4732 RVA: 0x000459CD File Offset: 0x00043BCD
		internal IEnumerable<string> ProjectedProperties
		{
			get
			{
				return this.projectedProperties;
			}
		}

		/// <summary>
		/// Determines if a property is in a list of projected properties.
		/// </summary>
		/// <param name="propertyName">The name of the property to lookup.</param>
		/// <returns>true if the property is projected; false otherwise.</returns>
		/// <remarks>Note that we allow null and empty property names here for the lookup just so that
		/// we don't have to validate before we skip them. If we would not skip them, the writing would fail later on anyway.</remarks>
		// Token: 0x0600127D RID: 4733 RVA: 0x000459D5 File Offset: 0x00043BD5
		internal bool IsPropertyProjected(string propertyName)
		{
			return this.projectedProperties.Contains(propertyName);
		}

		/// <summary>
		/// Adds the specified property name to the set of projected properties (if it is not already included).
		/// </summary>
		/// <param name="propertyName">The name of the property to include in the set of projected properties.</param>
		// Token: 0x0600127E RID: 4734 RVA: 0x000459E3 File Offset: 0x00043BE3
		internal void Add(string propertyName)
		{
			if (object.ReferenceEquals(ProjectedPropertiesAnnotation.AllProjectedPropertiesInstance, this))
			{
				return;
			}
			if (!this.projectedProperties.Contains(propertyName))
			{
				this.projectedProperties.Add(propertyName);
			}
		}

		/// <summary>
		/// Removes the specified property name from the set of projected properties.
		/// </summary>
		/// <param name="propertyName">The name of the property to remove from the set of projected properties.</param>
		// Token: 0x0600127F RID: 4735 RVA: 0x00045A0E File Offset: 0x00043C0E
		internal void Remove(string propertyName)
		{
			this.projectedProperties.Remove(propertyName);
		}

		/// <summary>The special '*' segment indicating that all properties are selected.</summary>
		// Token: 0x040006AE RID: 1710
		internal const string StarSegment = "*";

		/// <summary>
		/// Cached projected properties annotation with no properties projected.
		/// </summary>
		// Token: 0x040006AF RID: 1711
		private static readonly ProjectedPropertiesAnnotation emptyProjectedPropertiesMarker = new ProjectedPropertiesAnnotation(new string[0]);

		/// <summary>
		/// Cached projected properties annotation with all properties projected.
		/// </summary>
		// Token: 0x040006B0 RID: 1712
		private static readonly ProjectedPropertiesAnnotation allProjectedPropertiesMarker = new ProjectedPropertiesAnnotation(new string[] { "*" });

		/// <summary>
		/// A hash set with the projected property names.
		/// </summary>
		// Token: 0x040006B1 RID: 1713
		private readonly HashSet<string> projectedProperties;
	}
}
