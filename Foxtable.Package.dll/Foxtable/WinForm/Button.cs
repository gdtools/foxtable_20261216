using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Input;

namespace Foxtable.WinForm
{
	// Token: 0x02000506 RID: 1286
	[ComVisible(true)]
	public class Button : Control
	{
		// Token: 0x060053AC RID: 21420 RVA: 0x0021E7B2 File Offset: 0x0021C9B2
		public Button(C1Button A_0) : base(A_0, ControlTypeEnum.Button)
		{
			this.ooo0OOo_O_.O. = A_0;
		}

		// Token: 0x170013A7 RID: 5031
		// (get) Token: 0x060053AD RID: 21421 RVA: 0x0021E7C3 File Offset: 0x0021C9C3
		// (set) Token: 0x060053AE RID: 21422 RVA: 0x0021E7D0 File Offset: 0x0021C9D0
		public string Text
		{
			get
			{
				return this.ooo0OOo_O_.O..Text;
			}
			set
			{
				this.ooo0OOo_O_.O..Text = value;
			}
		}

		// Token: 0x170013A8 RID: 5032
		// (get) Token: 0x060053AF RID: 21423 RVA: 0x0021E7DE File Offset: 0x0021C9DE
		// (set) Token: 0x060053B0 RID: 21424 RVA: 0x0021E7EB File Offset: 0x0021C9EB
		[o_00__("1855")]
		public ContentAlignment TextAlign
		{
			get
			{
				return this.ooo0OOo_O_.O..TextAlign;
			}
			set
			{
				this.ooo0OOo_O_.O..TextAlign = value;
			}
		}

		// Token: 0x170013A9 RID: 5033
		// (get) Token: 0x060053B1 RID: 21425 RVA: 0x0021E7F9 File Offset: 0x0021C9F9
		// (set) Token: 0x060053B2 RID: 21426 RVA: 0x0021E7FC File Offset: 0x0021C9FC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string ImageFile
		{
			get
			{
				return null;
			}
			set
			{
				this.ooo0OOo_O_.O..Image = OO_00oOO.GetImage(value);
			}
		}

		// Token: 0x170013AA RID: 5034
		// (get) Token: 0x060053B3 RID: 21427 RVA: 0x0021E80F File Offset: 0x0021CA0F
		// (set) Token: 0x060053B4 RID: 21428 RVA: 0x0021E81C File Offset: 0x0021CA1C
		[o_00__("1856")]
		public ContentAlignment ImageAlign
		{
			get
			{
				return this.ooo0OOo_O_.O..ImageAlign;
			}
			set
			{
				this.ooo0OOo_O_.O..ImageAlign = value;
			}
		}

		// Token: 0x170013AB RID: 5035
		// (get) Token: 0x060053B5 RID: 21429 RVA: 0x0021E82A File Offset: 0x0021CA2A
		// (set) Token: 0x060053B6 RID: 21430 RVA: 0x0021E837 File Offset: 0x0021CA37
		[o_00__("1857")]
		public TextImageRelation TextImageRelation
		{
			get
			{
				return this.ooo0OOo_O_.O..TextImageRelation;
			}
			set
			{
				this.ooo0OOo_O_.O..TextImageRelation = value;
			}
		}

		// Token: 0x170013AC RID: 5036
		// (get) Token: 0x060053B7 RID: 21431 RVA: 0x0021E845 File Offset: 0x0021CA45
		// (set) Token: 0x060053B8 RID: 21432 RVA: 0x0021E852 File Offset: 0x0021CA52
		[o_00__("0772")]
		public Image Image
		{
			get
			{
				return this.ooo0OOo_O_.O..Image;
			}
			set
			{
				this.ooo0OOo_O_.O..Image = value;
			}
		}

		// Token: 0x170013AD RID: 5037
		// (get) Token: 0x060053B9 RID: 21433 RVA: 0x0021E860 File Offset: 0x0021CA60
		// (set) Token: 0x060053BA RID: 21434 RVA: 0x0021E86E File Offset: 0x0021CA6E
		[o_00__("1858")]
		public FlatStyle FlatStyle
		{
			get
			{
				FlatStyle result;
				return result;
			}
			set
			{
			}
		}

		// Token: 0x170013AE RID: 5038
		// (get) Token: 0x060053BB RID: 21435 RVA: 0x0021E870 File Offset: 0x0021CA70
		// (set) Token: 0x060053BC RID: 21436 RVA: 0x0021E87E File Offset: 0x0021CA7E
		[o_00__("3093")]
		public VisualStyle VisualStyle
		{
			get
			{
				VisualStyle result;
				return result;
			}
			set
			{
			}
		}

		// Token: 0x170013AF RID: 5039
		// (get) Token: 0x060053BD RID: 21437 RVA: 0x0021E880 File Offset: 0x0021CA80
		// (set) Token: 0x060053BE RID: 21438 RVA: 0x0021E892 File Offset: 0x0021CA92
		public int BorderSize
		{
			get
			{
				return this.ooo0OOo_O_.O..FlatAppearance.BorderSize;
			}
			set
			{
				this.ooo0OOo_O_.O..FlatAppearance.BorderSize = value;
			}
		}

		// Token: 0x170013B0 RID: 5040
		// (get) Token: 0x060053BF RID: 21439 RVA: 0x0021E8A5 File Offset: 0x0021CAA5
		// (set) Token: 0x060053C0 RID: 21440 RVA: 0x0021E8B7 File Offset: 0x0021CAB7
		public Color BorderColor
		{
			get
			{
				return this.ooo0OOo_O_.O..FlatAppearance.BorderColor;
			}
			set
			{
				this.ooo0OOo_O_.O..FlatAppearance.BorderColor = value;
			}
		}

		// Token: 0x170013B1 RID: 5041
		// (get) Token: 0x060053C1 RID: 21441 RVA: 0x0021E8CA File Offset: 0x0021CACA
		// (set) Token: 0x060053C2 RID: 21442 RVA: 0x0021E8DC File Offset: 0x0021CADC
		public Color MouseDownBackColor
		{
			get
			{
				return this.ooo0OOo_O_.O..FlatAppearance.MouseDownBackColor;
			}
			set
			{
				this.ooo0OOo_O_.O..FlatAppearance.MouseDownBackColor = value;
			}
		}

		// Token: 0x170013B2 RID: 5042
		// (get) Token: 0x060053C3 RID: 21443 RVA: 0x0021E8EF File Offset: 0x0021CAEF
		// (set) Token: 0x060053C4 RID: 21444 RVA: 0x0021E901 File Offset: 0x0021CB01
		[o_00__("2309")]
		public Color MouseOverBackColor
		{
			get
			{
				return this.ooo0OOo_O_.O..FlatAppearance.MouseOverBackColor;
			}
			set
			{
				this.ooo0OOo_O_.O..FlatAppearance.MouseOverBackColor = value;
			}
		}

		// Token: 0x060053C5 RID: 21445 RVA: 0x0021E914 File Offset: 0x0021CB14
		[o_00__("2309")]
		public void PerformClick()
		{
			this.O0_.__0o..O0o_0oo.OoO.(this.ooo0OOo_O_.O., new EventArgs());
		}

		// Token: 0x170013B3 RID: 5043
		// (get) Token: 0x060053C6 RID: 21446 RVA: 0x0021E92C File Offset: 0x0021CB2C
		// (set) Token: 0x060053C7 RID: 21447 RVA: 0x0021E939 File Offset: 0x0021CB39
		public override Color ForeColor
		{
			get
			{
				return this.ooo0OOo_O_.O..ForeColor;
			}
			set
			{
				this.ooo0OOo_O_.O..ForeColor = value;
			}
		}

		// Token: 0x170013B4 RID: 5044
		// (get) Token: 0x060053C8 RID: 21448 RVA: 0x0021E947 File Offset: 0x0021CB47
		// (set) Token: 0x060053C9 RID: 21449 RVA: 0x0021E954 File Offset: 0x0021CB54
		public override Color BackColor
		{
			get
			{
				return this.ooo0OOo_O_.O..BackColor;
			}
			set
			{
				this.ooo0OOo_O_.O..BackColor = value;
			}
		}

		// Token: 0x040021DD RID: 8669
		private C1Button <<EMPTY_NAME>>;
	}
}
