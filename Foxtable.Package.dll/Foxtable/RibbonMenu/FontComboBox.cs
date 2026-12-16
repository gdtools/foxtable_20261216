using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using C1.Win.C1Ribbon;

namespace Foxtable.RibbonMenu
{
	// Token: 0x02000019 RID: 25
	[ComVisible(true)]
	public class FontComboBox : RibbonItem
	{
		// Token: 0x060000BA RID: 186 RVA: 0x0000314C File Offset: 0x0000134C
		internal FontComboBox(RibbonFontComboBox A_0) : base(A_0)
		{
			this.O0OOOOOO.o_. = A_0;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x0000315C File Offset: 0x0000135C
		public FontComboBox(string A_0)
		{
			this.O0OOOOOO.o_. = new RibbonFontComboBox();
			this.o_0O.O_ooo_O0. = this.O0OOOOOO.o_.;
			this.O0OOOOOO.o_..ID = A_0;
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000BC RID: 188 RVA: 0x00003187 File Offset: 0x00001387
		// (set) Token: 0x060000BD RID: 189 RVA: 0x00003194 File Offset: 0x00001394
		public string Text
		{
			get
			{
				return this.O0OOOOOO.o_..Text;
			}
			set
			{
				this.O0OOOOOO.o_..Text = value;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000BE RID: 190 RVA: 0x000031A2 File Offset: 0x000013A2
		// (set) Token: 0x060000BF RID: 191 RVA: 0x000031AF File Offset: 0x000013AF
		public string Label
		{
			get
			{
				return this.O0OOOOOO.o_..Label;
			}
			set
			{
				this.O0OOOOOO.o_..Label = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x000031BD File Offset: 0x000013BD
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x000031CA File Offset: 0x000013CA
		public int TextAreaWidth
		{
			get
			{
				return this.O0OOOOOO.o_..TextAreaWidth;
			}
			set
			{
				this.O0OOOOOO.o_..TextAreaWidth = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x000031D8 File Offset: 0x000013D8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public RibbonItemCollection MenuItems
		{
			get
			{
				if (this.OO._0. == null)
				{
					this.OO._0. = new RibbonItemCollection(this.O0OOOOOO.o_..MenuItems);
				}
				return this.OO._0.;
			}
		}

		// Token: 0x04000022 RID: 34
		internal RibbonFontComboBox <<EMPTY_NAME>>;

		// Token: 0x04000023 RID: 35
		private RibbonItemCollection <<EMPTY_NAME>>;
	}
}
