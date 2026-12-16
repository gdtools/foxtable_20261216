using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001B5 RID: 437
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ListViewImageManger
	{
		// Token: 0x06001550 RID: 5456 RVA: 0x00098892 File Offset: 0x00096A92
		public ListViewImageManger(ListView A_0)
		{
			this.OOO0o0o0__O.o. = A_0;
			this.OOO0o0o0__O.o. = A_0.LargeImageList;
			this.o.O0OO_. = A_0.SmallImageList;
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06001551 RID: 5457 RVA: 0x000988B9 File Offset: 0x00096AB9
		// (set) Token: 0x06001552 RID: 5458 RVA: 0x000988C6 File Offset: 0x00096AC6
		public Size LargeSize
		{
			get
			{
				return this.OOO0o0o0__O.o..ImageSize;
			}
			set
			{
				this.OOO0o0o0__O.o..ImageSize = value;
			}
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06001553 RID: 5459 RVA: 0x000988D4 File Offset: 0x00096AD4
		// (set) Token: 0x06001554 RID: 5460 RVA: 0x000988E1 File Offset: 0x00096AE1
		public Size SmallSize
		{
			get
			{
				return this.o.O0OO_..ImageSize;
			}
			set
			{
				this.o.O0OO_..ImageSize = value;
			}
		}

		// Token: 0x06001555 RID: 5461 RVA: 0x000988EF File Offset: 0x00096AEF
		public void AddImage(string Key, string SmallImageFile, string LargeImageFile)
		{
			if (Operators.CompareString(LargeImageFile, "", true) > 0)
			{
				this.AddLargeImage(Key, LargeImageFile);
			}
			if (Operators.CompareString(SmallImageFile, "", true) > 0)
			{
				this.AddSmallImage(Key, SmallImageFile);
			}
		}

		// Token: 0x06001556 RID: 5462 RVA: 0x00098920 File Offset: 0x00096B20
		public void AddLargeImage(string Key, string ImageFile)
		{
			if (!this.OOO0o0o0__O.o..Images.ContainsKey(Key))
			{
				Image image = OO_00oOO.GetImage(ImageFile);
				if (image != null)
				{
					this.OOO0o0o0__O.o..Images.Add(Key, image);
					return;
				}
				this.OOO0o0o0__O.o..Images.Add(Key, new Bitmap(this.LargeSize.Width, this.LargeSize.Height));
			}
		}

		// Token: 0x06001557 RID: 5463 RVA: 0x00098990 File Offset: 0x00096B90
		public void AddSmallImage(string Key, string ImageFile)
		{
			if (!this.o.O0OO_..Images.ContainsKey(Key))
			{
				Image image = OO_00oOO.GetImage(ImageFile);
				if (image != null)
				{
					this.o.O0OO_..Images.Add(Key, image);
					return;
				}
				this.o.O0OO_..Images.Add(Key, new Bitmap(this.SmallSize.Width, this.SmallSize.Height));
			}
		}

		// Token: 0x06001558 RID: 5464 RVA: 0x000989FF File Offset: 0x00096BFF
		public void RemoveImage(string Key)
		{
			this.RemoveLargeImage(Key);
			this.RemoveSmallImage(Key);
		}

		// Token: 0x06001559 RID: 5465 RVA: 0x00098A0F File Offset: 0x00096C0F
		public void RemoveLargeImage(string Key)
		{
			if (this.OOO0o0o0__O.o..Images.ContainsKey(Key))
			{
				this.OOO0o0o0__O.o..Images.RemoveByKey(Key);
			}
		}

		// Token: 0x0600155A RID: 5466 RVA: 0x00098A35 File Offset: 0x00096C35
		public void RemoveSmallImage(string Key)
		{
			if (this.o.O0OO_..Images.ContainsKey(Key))
			{
				this.OOO0o0o0__O.o..Images.RemoveByKey(Key);
			}
		}

		// Token: 0x0600155B RID: 5467 RVA: 0x00098A5B File Offset: 0x00096C5B
		public void Clear()
		{
			this.LargeImages.Clear();
			this.SmallImages.Clear();
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x0600155C RID: 5468 RVA: 0x00098A73 File Offset: 0x00096C73
		public ImageList.ImageCollection LargeImages
		{
			get
			{
				return this.OOO0o0o0__O.o..Images;
			}
		}

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x0600155D RID: 5469 RVA: 0x00098A80 File Offset: 0x00096C80
		public ImageList.ImageCollection SmallImages
		{
			get
			{
				return this.o.O0OO_..Images;
			}
		}

		// Token: 0x0400085D RID: 2141
		private ImageList <<EMPTY_NAME>>;

		// Token: 0x0400085E RID: 2142
		private ImageList <<EMPTY_NAME>>;

		// Token: 0x0400085F RID: 2143
		private ListView <<EMPTY_NAME>>;
	}
}
