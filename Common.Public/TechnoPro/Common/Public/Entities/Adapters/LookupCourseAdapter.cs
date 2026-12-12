using System;
using TechnoPro.Common.Public.Entities.LookupCourses;

namespace TechnoPro.Common.Public.Entities.Adapters
{
	// Token: 0x020005DB RID: 1499
	public static class LookupCourseAdapter
	{
		// Token: 0x06003042 RID: 12354 RVA: 0x0003E238 File Offset: 0x0003C438
		public static LookupInstructor GetPrimaryInstructor(this LookupCourse Course)
		{
			bool flag = Course == null || Course.Instructors == null;
			LookupInstructor lookupInstructor;
			if (flag)
			{
				lookupInstructor = null;
			}
			else
			{
				LookupInstructor lookupInstructor2 = Course.Instructors.Find((LookupInstructor i) => i.IsPrimary);
				bool flag2 = lookupInstructor2 == null && Course.Instructors.Count > 0;
				if (flag2)
				{
					lookupInstructor2 = Course.Instructors[0];
				}
				lookupInstructor = lookupInstructor2;
			}
			return lookupInstructor;
		}

		// Token: 0x06003043 RID: 12355 RVA: 0x0003E2B4 File Offset: 0x0003C4B4
		public static string GetCourseDescription(this LookupCourse Course)
		{
			bool flag = Course == null;
			string text;
			if (flag)
			{
				text = "NULL";
			}
			else
			{
				LookupInstructor primaryInstructor = Course.GetPrimaryInstructor();
				string text2 = ((primaryInstructor != null && primaryInstructor.InstructorId > 0) ? primaryInstructor.Name : "");
				text = string.Format("{0} {1} section {2} {3} ({4}){5}{6}", new object[]
				{
					Course.Subject.SubjectDescription,
					Course.Course,
					Course.Section,
					Course.TimeOfDay,
					Course.Term,
					(text2.Length > 0) ? ": " : "",
					text2
				});
			}
			return text;
		}

		// Token: 0x06003044 RID: 12356 RVA: 0x0003E358 File Offset: 0x0003C558
		public static string GetCourseDescription(this LookupCourseBase Course)
		{
			bool flag = Course == null;
			string text;
			if (flag)
			{
				text = "NULL";
			}
			else
			{
				string text2 = "";
				text = string.Format("{0} {1} section {2} {3} ({4}){5}{6}", new object[]
				{
					Course.Subject.SubjectDescription,
					Course.Course,
					Course.Section,
					Course.TimeOfDay,
					Course.Term,
					(text2.Length > 0) ? ": " : "",
					text2
				});
			}
			return text;
		}
	}
}
