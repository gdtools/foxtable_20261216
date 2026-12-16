using System;
using System.Drawing;
using C1.C1Excel;

namespace Foxtable.XLS
{
	// Token: 0x020004E2 RID: 1250
	public class Picture
	{
		// Token: 0x06005038 RID: 20536 RVA: 0x00218FC8 File Offset: 0x002171C8
		public Picture(Image A_0, int A_1, int A_2, int A_3, int A_4)
		{
			A_1 = C1XLBook.PixelsToTwips((double)A_1);
			A_2 = C1XLBook.PixelsToTwips((double)A_2);
			A_3 = C1XLBook.PixelsToTwips((double)A_3);
			A_4 = C1XLBook.PixelsToTwips((double)A_4);
			this.OoO._0_O. = new XLPictureShape(A_0, A_1, A_2, A_3, A_4);
		}

		// Token: 0x06005039 RID: 20537 RVA: 0x00219008 File Offset: 0x00217208
		public Picture(Image A_0)
		{
			this.OoO._0_O. = new XLPictureShape(A_0);
		}

		// Token: 0x0600503A RID: 20538 RVA: 0x0021901C File Offset: 0x0021721C
		public Picture(Image A_0, int A_1, int A_2)
		{
			A_1 = C1XLBook.PixelsToTwips((double)A_1);
			A_2 = C1XLBook.PixelsToTwips((double)A_2);
			this.OoO._0_O. = new XLPictureShape(A_0, A_1, A_2);
		}

		// Token: 0x040021A3 RID: 8611
		internal XLPictureShape <<EMPTY_NAME>>;
	}
}
