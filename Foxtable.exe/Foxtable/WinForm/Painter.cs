using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Foxtable.My;

namespace Foxtable.WinForm
{
	/// <summary>
	/// 绘图板
	/// </summary>
	// Token: 0x02000530 RID: 1328
	[ComVisible(true)]
	[o_00__("1481")]
	public class Painter : Control
	{
		// Token: 0x060058A0 RID: 22688 RVA: 0x0025F381 File Offset: 0x0025D581
		internal Painter(Oo0oO A_0) : base(A_0, ControlTypeEnum.Painter)
		{
			this.O0__o00_0_.0_. = A_0;
		}

		/// <summary>
		/// 边框样式
		/// </summary>
		// Token: 0x17001498 RID: 5272
		// (get) Token: 0x060058A1 RID: 22689 RVA: 0x0025F393 File Offset: 0x0025D593
		// (set) Token: 0x060058A2 RID: 22690 RVA: 0x0025F3A0 File Offset: 0x0025D5A0
		public BorderStyle BorderStyle
		{
			get
			{
				return this.O0__o00_0_.0_..BorderStyle;
			}
			set
			{
				this.O0__o00_0_.0_..BorderStyle = value;
			}
		}

		/// <summary>
		/// 是否自动出现滚动条
		/// </summary>
		// Token: 0x17001499 RID: 5273
		// (get) Token: 0x060058A3 RID: 22691 RVA: 0x0025F3AE File Offset: 0x0025D5AE
		// (set) Token: 0x060058A4 RID: 22692 RVA: 0x0025F3BB File Offset: 0x0025D5BB
		public bool AutoScroll
		{
			get
			{
				return this.O0__o00_0_.0_..AutoScroll;
			}
			set
			{
				this.O0__o00_0_.0_..AutoScroll = value;
			}
		}

		/// <summary>
		/// 扩展尺寸
		/// </summary>
		// Token: 0x1700149A RID: 5274
		// (get) Token: 0x060058A5 RID: 22693 RVA: 0x0025F3C9 File Offset: 0x0025D5C9
		// (set) Token: 0x060058A6 RID: 22694 RVA: 0x0025F3D6 File Offset: 0x0025D5D6
		public Size ExtendSize
		{
			get
			{
				return this.O0__o00_0_.0_..AutoScrollMinSize;
			}
			set
			{
				this.O0__o00_0_.0_..AutoScrollMinSize = value;
			}
		}

		/// <summary>
		/// 获取绘图板的Graphics对象
		/// </summary>
		// Token: 0x1700149B RID: 5275
		// (get) Token: 0x060058A7 RID: 22695 RVA: 0x0025F3E4 File Offset: 0x0025D5E4
		[o_00__("1482")]
		public Graphics Graphics
		{
			get
			{
				Graphics o0__o00_0_.0_.;
				if (this.O0__o00_0_.0_. != null)
				{
					o0__o00_0_.0_. = this.O0__o00_0_.0_.;
				}
				else
				{
					if (this.O0__o00_0_.0_..o0O__.0__0.() == null)
					{
						if (this.O0__o00_0_.0_..AutoScrollMinSize.IsEmpty)
						{
							this.O0__o00_0_.0_..OO_ooo.O__O0.(new Bitmap(this.O0__o00_0_.0_..ClientSize.Width, this.O0__o00_0_.0_..ClientSize.Height));
						}
						else
						{
							this.O0__o00_0_.0_..OO_ooo.O__O0.(new Bitmap(this.O0__o00_0_.0_..AutoScrollMinSize.Width, this.O0__o00_0_.0_..AutoScrollMinSize.Height));
						}
					}
					this.O0__o00_0_.0_. = Graphics.FromImage(this.O0__o00_0_.0_..o0O__.0__0.());
					this.O0__o00_0_.0_..SmoothingMode = SmoothingMode.AntiAlias;
					this.O0__o00_0_.0_..TextRenderingHint = TextRenderingHint.AntiAlias;
					o0__o00_0_.0_. = this.O0__o00_0_.0_.;
				}
				return o0__o00_0_.0_.;
			}
		}

		/// <summary>
		/// 显示绘制好的图形
		/// </summary>
		// Token: 0x060058A8 RID: 22696 RVA: 0x0025F4CE File Offset: 0x0025D6CE
		public void Repaint()
		{
			this.O0__o00_0_.0_..BackgroundImage = null;
			if (this.O0__o00_0_.0_..o0O__.0__0.() != null)
			{
				this.O0__o00_0_.0_..BackgroundImage = this.O0__o00_0_.0_..o0O__.0__0.();
			}
		}

		/// <summary>
		/// 保存绘制好的图形
		/// </summary>
		/// <param name="FileName">文件名，含路径</param>
		// Token: 0x060058A9 RID: 22697 RVA: 0x0025F4FF File Offset: 0x0025D6FF
		public void Save(string FileName)
		{
			if (this.O0__o00_0_.0_..o0O__.0__0.() != null)
			{
				this.O0__o00_0_.0_..o0O__.0__0.().Save(FileName, O00O0_oo_.O_._0o_Oo0.(FileName));
			}
		}

		/// <summary>
		/// 获取绘图板中的图片
		/// </summary>
		// Token: 0x1700149C RID: 5276
		// (get) Token: 0x060058AA RID: 22698 RVA: 0x0025F528 File Offset: 0x0025D728
		public Image Image
		{
			get
			{
				Image result;
				if (this.O0__o00_0_.0_..o0O__.0__0.() != null)
				{
					result = this.O0__o00_0_.0_..o0O__.0__0.();
				}
				else
				{
					result = null;
				}
				return result;
			}
		}

		/// <summary>
		/// 将绘制好的图形复制到剪贴板
		/// </summary>
		// Token: 0x060058AB RID: 22699 RVA: 0x0025F553 File Offset: 0x0025D753
		public void Copy()
		{
			c.oo0o__o00O._.().Clipboard.SetImage(this.Image);
		}

		// Token: 0x04002310 RID: 8976
		private Oo0oO <<EMPTY_NAME>>;

		// Token: 0x04002311 RID: 8977
		private Graphics <<EMPTY_NAME>>;
	}
}
