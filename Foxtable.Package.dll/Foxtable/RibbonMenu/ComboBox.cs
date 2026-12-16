using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using C1.Win.C1Ribbon;

namespace Foxtable.RibbonMenu
{
	// Token: 0x02000016 RID: 22
	[ComVisible(true)]
	public class ComboBox : RibbonItem
	{
		// Token: 0x0600009F RID: 159 RVA: 0x00002F34 File Offset: 0x00001134
		internal ComboBox(RibbonComboBox A_0) : base(A_0)
		{
			this.o_Oo0.Oo_00. = A_0;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00002F44 File Offset: 0x00001144
		public ComboBox(string A_0)
		{
			this.o_Oo0.Oo_00. = new RibbonComboBox();
			this.o_0O.O_ooo_O0. = this.o_Oo0.Oo_00.;
			this.o_Oo0.Oo_00..ID = A_0;
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x00002F6F File Offset: 0x0000116F
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x00002F7C File Offset: 0x0000117C
		public string Text
		{
			get
			{
				return this.o_Oo0.Oo_00..Text;
			}
			set
			{
				this.o_Oo0.Oo_00..Text = value;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x00002F8A File Offset: 0x0000118A
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x00002F97 File Offset: 0x00001197
		public string Label
		{
			get
			{
				return this.o_Oo0.Oo_00..Label;
			}
			set
			{
				this.o_Oo0.Oo_00..Label = value;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00002FA5 File Offset: 0x000011A5
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x00002FB2 File Offset: 0x000011B2
		public int TextAreaWidth
		{
			get
			{
				return this.o_Oo0.Oo_00..TextAreaWidth;
			}
			set
			{
				this.o_Oo0.Oo_00..TextAreaWidth = value;
			}
		}

		// Token: 0x17000047 RID: 71
		[EditorBrowsable(EditorBrowsableState.Never)]
		public object this[string Name]
		{
			get
			{
				return this.Items[Name];
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x00002FCE File Offset: 0x000011CE
		public RibbonItemCollection Items
		{
			get
			{
				if (this.o_Oo0.Oo_00. == null)
				{
					this.o_Oo0.Oo_00. = new RibbonItemCollection(this.o_Oo0.Oo_00..Items);
				}
				return this.o_Oo0.Oo_00.;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00002FF4 File Offset: 0x000011F4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public RibbonItemCollection MenuItems
		{
			get
			{
				if (this.o.__0o0__. == null)
				{
					this.o.__0o0__. = new RibbonItemCollection(this.o_Oo0.Oo_00..MenuItems);
				}
				return this.o.__0o0__.;
			}
		}

		// Token: 0x0400001D RID: 29
		internal RibbonComboBox <<EMPTY_NAME>>;

		// Token: 0x0400001E RID: 30
		private RibbonItemCollection <<EMPTY_NAME>>;

		// Token: 0x0400001F RID: 31
		private RibbonItemCollection <<EMPTY_NAME>>;
	}
}
