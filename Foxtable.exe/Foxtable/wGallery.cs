using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200020C RID: 524
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("A0087")]
	public class wGallery : wElement, O__O__OoO_
	{
		// Token: 0x060019BB RID: 6587 RVA: 0x000B7FE4 File Offset: 0x000B61E4
		internal wGallery(string A_0, string A_1, bool A_2, bool A_3) : base(A_0, A_1)
		{
			this.OO_o._OoO0. = new List<string>();
			this.OO_o._OoO0. = A_2;
			this.o_0_o0_O.O. = A_3;
		}

		/// <summary>
		/// 向Gallery添加图片
		/// </summary>
		/// <param name="Images">要增加的图片</param>
		// Token: 0x060019BC RID: 6588 RVA: 0x000B8008 File Offset: 0x000B6208
		public void AddImage(params string[] Images)
		{
			this.OO_o._OoO0..AddRange(Images);
		}

		/// <summary>
		/// 向Gallery添加图片
		/// </summary>
		/// <param name="Images">一个集合，包括所有要增加的图片</param>
		// Token: 0x060019BD RID: 6589 RVA: 0x000B8016 File Offset: 0x000B6216
		public void AddImage(List<string> Images)
		{
			this.OO_o._OoO0..AddRange(Images);
		}

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x060019BE RID: 6590 RVA: 0x000B8024 File Offset: 0x000B6224
		// (set) Token: 0x060019BF RID: 6591 RVA: 0x000B802C File Offset: 0x000B622C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool Delete
		{
			get
			{
				return this.o.0o0oOo0__o_.;
			}
			set
			{
				this.o.0o0oOo0__o_. = value;
			}
		}

		// Token: 0x060019C0 RID: 6592 RVA: 0x000B8038 File Offset: 0x000B6238
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			A_0.Append(string.Concat(new string[]
			{
				"<div id='",
				base.ID,
				"' name='",
				base.ID,
				"' class='weui-gallery"
			}));
			if (Operators.CompareString(base.Class, "", true) > 0)
			{
				A_0.Append(" " + base.Class);
			}
			A_0.Append("'");
			if (!this.OO_o._OoO0.)
			{
				A_0.Append(" style='display:none'");
			}
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				A_0.Append(" " + base.Attribute);
			}
			if (this.o_0_o0_O.O.)
			{
				A_0.Append(" data-autohide");
			}
			string text = " data-images='";
			try
			{
				foreach (string str in this.OO_o._OoO0.)
				{
					text = text + str + "|";
				}
			}
			finally
			{
				List<string>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			A_0.Append(text.Trim(new char[]
			{
				'|'
			}) + "'");
			A_0.AppendLine(">");
			string str2 = "";
			if (this.OO_o._OoO0..Count > 0)
			{
				str2 = this.OO_o._OoO0.[0];
			}
			if (this.o.0o0oOo0__o_.)
			{
				A_0.AppendLine("<span class='weui-gallery__img delete' style='background-image: url(" + str2 + ");'></span>");
			}
			else
			{
				A_0.AppendLine("<span class='weui-gallery__img' style='background-image: url(" + str2 + ");'></span>");
			}
			if (this.o.0o0oOo0__o_.)
			{
				A_0.AppendLine("<div class='weui-gallery__opr'>");
				A_0.AppendLine("<a class='weui-gallery__del' href='javascript:; ' data-uid='" + this.OO_o._OoO0. + "'>");
				A_0.AppendLine("<i class='weui_icon_delete weui-icon_gallery-delete'></i>");
				A_0.AppendLine("</a>");
				A_0.AppendLine("</div>");
			}
			A_0.AppendLine("</div>");
		}

		// Token: 0x04000AC5 RID: 2757
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000AC6 RID: 2758
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000AC7 RID: 2759
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x04000AC8 RID: 2760
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000AC9 RID: 2761
		internal string <<EMPTY_NAME>>;
	}
}
