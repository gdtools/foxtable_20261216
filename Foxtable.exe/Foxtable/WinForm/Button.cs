using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Input;

namespace Foxtable.WinForm
{
	/// <summary>
	/// 按钮
	/// </summary>
	// Token: 0x02000519 RID: 1305
	[ComVisible(true)]
	public class Button : Control
	{
		// Token: 0x06005696 RID: 22166 RVA: 0x0025B66A File Offset: 0x0025986A
		public Button(C1Button A_0) : base(A_0, ControlTypeEnum.Button)
		{
			this.ooo0OOo_O_.O. = A_0;
		}

		/// <summary>
		/// 按钮标题
		/// </summary>
		// Token: 0x170013AC RID: 5036
		// (get) Token: 0x06005697 RID: 22167 RVA: 0x0025B67B File Offset: 0x0025987B
		// (set) Token: 0x06005698 RID: 22168 RVA: 0x0025B688 File Offset: 0x00259888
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

		/// <summary>
		/// 按钮标题的对齐方式
		/// </summary>
		// Token: 0x170013AD RID: 5037
		// (get) Token: 0x06005699 RID: 22169 RVA: 0x0025B696 File Offset: 0x00259896
		// (set) Token: 0x0600569A RID: 22170 RVA: 0x0025B6A3 File Offset: 0x002598A3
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

		// Token: 0x170013AE RID: 5038
		// (get) Token: 0x0600569B RID: 22171 RVA: 0x0025B6B1 File Offset: 0x002598B1
		// (set) Token: 0x0600569C RID: 22172 RVA: 0x0025B6B4 File Offset: 0x002598B4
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

		/// <summary>
		/// 按钮图片对齐方式
		/// </summary>
		// Token: 0x170013AF RID: 5039
		// (get) Token: 0x0600569D RID: 22173 RVA: 0x0025B6C7 File Offset: 0x002598C7
		// (set) Token: 0x0600569E RID: 22174 RVA: 0x0025B6D4 File Offset: 0x002598D4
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

		/// <summary>
		/// 标题和图片的相对位置
		/// </summary>
		// Token: 0x170013B0 RID: 5040
		// (get) Token: 0x0600569F RID: 22175 RVA: 0x0025B6E2 File Offset: 0x002598E2
		// (set) Token: 0x060056A0 RID: 22176 RVA: 0x0025B6EF File Offset: 0x002598EF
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

		/// <summary>
		/// 按钮图片
		/// </summary>
		// Token: 0x170013B1 RID: 5041
		// (get) Token: 0x060056A1 RID: 22177 RVA: 0x0025B6FD File Offset: 0x002598FD
		// (set) Token: 0x060056A2 RID: 22178 RVA: 0x0025B70A File Offset: 0x0025990A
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

		/// <summary>
		/// 按钮外观
		/// </summary>
		// Token: 0x170013B2 RID: 5042
		// (get) Token: 0x060056A3 RID: 22179 RVA: 0x0025B718 File Offset: 0x00259918
		// (set) Token: 0x060056A4 RID: 22180 RVA: 0x0025B726 File Offset: 0x00259926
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

		/// <summary>
		/// 按钮样式
		/// </summary>
		// Token: 0x170013B3 RID: 5043
		// (get) Token: 0x060056A5 RID: 22181 RVA: 0x0025B728 File Offset: 0x00259928
		// (set) Token: 0x060056A6 RID: 22182 RVA: 0x0025B736 File Offset: 0x00259936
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

		/// <summary>
		/// 边框宽度
		/// </summary>
		// Token: 0x170013B4 RID: 5044
		// (get) Token: 0x060056A7 RID: 22183 RVA: 0x0025B738 File Offset: 0x00259938
		// (set) Token: 0x060056A8 RID: 22184 RVA: 0x0025B74A File Offset: 0x0025994A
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

		/// <summary>
		/// 边框颜色
		/// </summary>
		// Token: 0x170013B5 RID: 5045
		// (get) Token: 0x060056A9 RID: 22185 RVA: 0x0025B75D File Offset: 0x0025995D
		// (set) Token: 0x060056AA RID: 22186 RVA: 0x0025B76F File Offset: 0x0025996F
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

		/// <summary>
		/// 鼠标按下时的背景颜色
		/// </summary>
		// Token: 0x170013B6 RID: 5046
		// (get) Token: 0x060056AB RID: 22187 RVA: 0x0025B782 File Offset: 0x00259982
		// (set) Token: 0x060056AC RID: 22188 RVA: 0x0025B794 File Offset: 0x00259994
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

		/// <summary>
		/// 鼠标经过时的背景颜色
		/// </summary>
		// Token: 0x170013B7 RID: 5047
		// (get) Token: 0x060056AD RID: 22189 RVA: 0x0025B7A7 File Offset: 0x002599A7
		// (set) Token: 0x060056AE RID: 22190 RVA: 0x0025B7B9 File Offset: 0x002599B9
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

		/// <summary>
		/// 模拟单击此按钮
		/// </summary>
		// Token: 0x060056AF RID: 22191 RVA: 0x0025B7CC File Offset: 0x002599CC
		[o_00__("2309")]
		public void PerformClick()
		{
			this.O0_.__0o..O0o_0oo.OoO.(this.ooo0OOo_O_.O., new EventArgs());
		}

		/// <summary>
		/// 字体颜色
		/// </summary>
		// Token: 0x170013B8 RID: 5048
		// (get) Token: 0x060056B0 RID: 22192 RVA: 0x0025B7E4 File Offset: 0x002599E4
		// (set) Token: 0x060056B1 RID: 22193 RVA: 0x0025B7F1 File Offset: 0x002599F1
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

		/// <summary>
		/// 背景颜色
		/// </summary>
		// Token: 0x170013B9 RID: 5049
		// (get) Token: 0x060056B2 RID: 22194 RVA: 0x0025B7FF File Offset: 0x002599FF
		// (set) Token: 0x060056B3 RID: 22195 RVA: 0x0025B80C File Offset: 0x00259A0C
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

		// Token: 0x040022CF RID: 8911
		private C1Button <<EMPTY_NAME>>;
	}
}
