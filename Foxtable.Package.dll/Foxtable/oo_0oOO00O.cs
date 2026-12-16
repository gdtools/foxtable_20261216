using System;
using C1.FlexMap;
using C1.Win.Interop;

namespace Foxtable
{
	// Token: 0x02000132 RID: 306
	internal abstract class oo_0oOO00O : IMapProjection
	{
		// Token: 0x06000EAC RID: 3756 RVA: 0x0006326C File Offset: 0x0006146C
		public virtual bool <<EMPTY_NAME>>()
		{
			return false;
		}

		// Token: 0x06000EAD RID: 3757 RVA: 0x0006326F File Offset: 0x0006146F
		public virtual bool <<EMPTY_NAME>>()
		{
			return false;
		}

		// Token: 0x06000EAE RID: 3758 RVA: 0x00063274 File Offset: 0x00061474
		public virtual Point <<EMPTY_NAME>>(Point A_0)
		{
			double x = A_0.X;
			double y = A_0.Y;
			double a_ = x * 0.017453292519943295;
			double a_2 = y * 0.017453292519943295;
			Point point = this.oo0O_.0OO_O_.(a_, a_2);
			double x2 = point.X / 6.2831853071795862 + 0.5;
			double y2 = -point.Y / 6.2831853071795862 + 0.5;
			return new Point(x2, y2);
		}

		// Token: 0x06000EAF RID: 3759 RVA: 0x000632F4 File Offset: 0x000614F4
		public virtual Point <<EMPTY_NAME>>(Point A_0)
		{
			double a_ = (A_0.X - 0.5) * 6.2831853071795862;
			double a_2 = -(A_0.Y - 0.5) * 6.2831853071795862;
			Point point = this.ooO.O00oo.(a_, a_2);
			double x = point.X;
			double y = point.Y;
			return new Point(x * 57.295779513082323, y * 57.295779513082323);
		}

		// Token: 0x06000EB0 RID: 3760
		protected abstract Point <<EMPTY_NAME>>(double A_0, double A_1);

		// Token: 0x06000EB1 RID: 3761
		protected abstract Point <<EMPTY_NAME>>(double A_0, double A_1);

		// Token: 0x040005C9 RID: 1481
		public const double <<EMPTY_NAME>> = 0.017453292519943295;

		// Token: 0x040005CA RID: 1482
		public const double <<EMPTY_NAME>> = 57.295779513082323;

		// Token: 0x040005CB RID: 1483
		public const double <<EMPTY_NAME>> = 6.2831853071795862;

		// Token: 0x040005CC RID: 1484
		public const double <<EMPTY_NAME>> = 6.2831853071795862;
	}
}
