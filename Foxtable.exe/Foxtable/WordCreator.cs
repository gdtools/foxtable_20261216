using System;
using System.Drawing;
using C1.C1Word;
using C1.C1Word.Objects;

namespace Foxtable
{
	// Token: 0x02000477 RID: 1143
	public class WordCreator : C1WordDocument
	{
		// Token: 0x06004E17 RID: 19991 RVA: 0x0023327C File Offset: 0x0023147C
		public new void Save(string Filename)
		{
			string parentPath = OO_00oOO.FileSys.GetParentPath(Filename);
			if (!OO_00oOO.FileSys.DirectoryExists(parentPath))
			{
				OO_00oOO.FileSys.CreateDirectory(parentPath);
			}
			base.Save(Filename);
		}

		// Token: 0x06004E18 RID: 19992 RVA: 0x002332B4 File Offset: 0x002314B4
		public new void DrawLine(Pen pen, PointF pt1, PointF pt2)
		{
			if ((pt1.X < pt2.X && pt1.Y > pt2.Y) || (pt2.X < pt1.X && pt2.Y > pt1.Y))
			{
				PointF[] points = new PointF[]
				{
					pt1,
					pt2,
					pt1,
					pt2
				};
				base.DrawPolyline(pen, points);
				return;
			}
			base.DrawLine(pen, pt1, pt2);
		}

		// Token: 0x06004E19 RID: 19993 RVA: 0x0023333C File Offset: 0x0023153C
		public new void DrawLine(Pen pen, float x1, float y1, float x2, float y2)
		{
			if ((x1 < x2 && y1 > y2) || (x2 < x1 && y2 > y1))
			{
				PointF pt = new PointF(x1, y1);
				PointF pt2 = new PointF(x2, y2);
				this.DrawLine(pen, pt, pt2);
				return;
			}
			base.DrawLine(pen, x1, y1, x2, y2);
		}

		// Token: 0x06004E1A RID: 19994 RVA: 0x00233388 File Offset: 0x00231588
		public void NewPage()
		{
			base.Add(new RtfSection
			{
				AutoNewPage = true
			});
		}

		// Token: 0x170010A8 RID: 4264
		// (get) Token: 0x06004E1B RID: 19995 RVA: 0x002333A9 File Offset: 0x002315A9
		public RtfColumnCollection Columns
		{
			get
			{
				return base.MainSection.Columns;
			}
		}

		// Token: 0x170010A9 RID: 4265
		// (get) Token: 0x06004E1C RID: 19996 RVA: 0x002333B6 File Offset: 0x002315B6
		public RtfHeader Header
		{
			get
			{
				return base.MainSection.Header;
			}
		}

		// Token: 0x170010AA RID: 4266
		// (get) Token: 0x06004E1D RID: 19997 RVA: 0x002333C3 File Offset: 0x002315C3
		public RtfFooter Footer
		{
			get
			{
				return base.MainSection.Footer;
			}
		}

		// Token: 0x170010AB RID: 4267
		// (get) Token: 0x06004E1E RID: 19998 RVA: 0x002333D0 File Offset: 0x002315D0
		// (set) Token: 0x06004E1F RID: 19999 RVA: 0x002333DD File Offset: 0x002315DD
		public new SizeF PageSize
		{
			get
			{
				return base.MainSection.PageSize;
			}
			set
			{
				base.MainSection.PageSize = value;
			}
		}
	}
}
