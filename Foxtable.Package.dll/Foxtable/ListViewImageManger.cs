using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001A8 RID: 424
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class ListViewImageManger
	{
		// Token: 0x06001401 RID: 5121 RVA: 0x0008046A File Offset: 0x0007E66A
		public ListViewImageManger(ListView A_0)
		{
			this.OOO0o0o0__O.o. = A_0;
			this.OOO0o0o0__O.o. = A_0.LargeImageList;
			this.o.O0OO_. = A_0.SmallImageList;
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06001402 RID: 5122 RVA: 0x00080491 File Offset: 0x0007E691
		// (set) Token: 0x06001403 RID: 5123 RVA: 0x0008049E File Offset: 0x0007E69E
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

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06001404 RID: 5124 RVA: 0x000804AC File Offset: 0x0007E6AC
		// (set) Token: 0x06001405 RID: 5125 RVA: 0x000804B9 File Offset: 0x0007E6B9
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

		// Token: 0x06001406 RID: 5126 RVA: 0x000804C7 File Offset: 0x0007E6C7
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

		// Token: 0x06001407 RID: 5127 RVA: 0x000804F8 File Offset: 0x0007E6F8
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

		// Token: 0x06001408 RID: 5128 RVA: 0x00080568 File Offset: 0x0007E768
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

		// Token: 0x06001409 RID: 5129 RVA: 0x000805D7 File Offset: 0x0007E7D7
		public void RemoveImage(string Key)
		{
			this.RemoveLargeImage(Key);
			this.RemoveSmallImage(Key);
		}

		// Token: 0x0600140A RID: 5130 RVA: 0x000805E7 File Offset: 0x0007E7E7
		public void RemoveLargeImage(string Key)
		{
			if (this.OOO0o0o0__O.o..Images.ContainsKey(Key))
			{
				this.OOO0o0o0__O.o..Images.RemoveByKey(Key);
			}
		}

		// Token: 0x0600140B RID: 5131 RVA: 0x0008060D File Offset: 0x0007E80D
		public void RemoveSmallImage(string Key)
		{
			if (this.o.O0OO_..Images.ContainsKey(Key))
			{
				this.OOO0o0o0__O.o..Images.RemoveByKey(Key);
			}
		}

		// Token: 0x0600140C RID: 5132 RVA: 0x00080633 File Offset: 0x0007E833
		public void Clear()
		{
			this.LargeImages.Clear();
			this.SmallImages.Clear();
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x0600140D RID: 5133 RVA: 0x0008064B File Offset: 0x0007E84B
		public ImageList.ImageCollection LargeImages
		{
			get
			{
				return this.OOO0o0o0__O.o..Images;
			}
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x0600140E RID: 5134 RVA: 0x00080658 File Offset: 0x0007E858
		public ImageList.ImageCollection SmallImages
		{
			get
			{
				return this.o.O0OO_..Images;
			}
		}

		// Token: 0x040007D0 RID: 2000
		private ImageList <<EMPTY_NAME>>;

		// Token: 0x040007D1 RID: 2001
		private ImageList <<EMPTY_NAME>>;

		// Token: 0x040007D2 RID: 2002
		private ListView <<EMPTY_NAME>>;
	}
}
